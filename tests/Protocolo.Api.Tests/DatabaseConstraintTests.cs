using Microsoft.EntityFrameworkCore;
using Npgsql;
using Protocolo.Api.Modules.Access.Domain;
using Protocolo.Api.Modules.Catalog.Domain;
using Protocolo.Api.Modules.DeadlinesNotifications.Domain;
using Protocolo.Api.Modules.Files.Domain;
using Protocolo.Api.Modules.Requests.Domain;
using Protocolo.Api.Modules.Workflow.Domain;
using Protocolo.Api.Shared.Domain;
using Protocolo.Api.Shared.Persistence;

namespace Protocolo.Api.Tests;

public sealed class DatabaseConstraintTests(DatabaseFixture database) : IClassFixture<DatabaseFixture>
{
    [DatabaseFact]
    public async Task Migration_InsertsTheSeedData()
    {
        await using var context = database.CreateContext();

        Assert.Equal(
            ["BH", "CT", "NL", "GZ"],
            await context.Units.Where(x => x.Id < 100).OrderBy(x => x.Id).Select(x => x.Abbreviation).ToListAsync());
        Assert.Equal(6, await context.Segments.CountAsync(x => x.Id < 100));
        Assert.Equal(8, await context.Roles.CountAsync());
    }

    [DatabaseFact]
    public async Task UnitsAndSegments_GenerateIdsFromOneHundred()
    {
        await using var context = database.CreateContext();
        await using var transaction = await context.Database.BeginTransactionAsync();
        var unit = new Unit { Abbreviation = "ZZ", Name = "Test unit" };
        var segment = new Segment { Name = "Test segment" };

        context.AddRange(unit, segment);
        await context.SaveChangesAsync();

        Assert.True(unit.Id >= 100);
        Assert.True(segment.Id >= 100);
    }

    [DatabaseFact]
    public Task Holidays_RejectTheSameDateForAllUnitsTwice() =>
        AssertViolationAsync(PostgresErrorCodes.UniqueViolation, "ix_holidays_date_unit_id", (context, _) =>
        {
            context.AddRange(
                new Holiday { Date = new DateOnly(2027, 1, 1), Name = "First" },
                new Holiday { Date = new DateOnly(2027, 1, 1), Name = "Second" });
        });

    [DatabaseFact]
    public Task UserRoles_RejectTheSameUnscopedRoleTwice() =>
        AssertViolationAsync(
            PostgresErrorCodes.UniqueViolation,
            "ix_user_roles_user_id_role_id_unit_id_segment_id_subject_id",
            (context, rows) => context.AddRange(
                new UserRole { UserId = rows.UserId, RoleId = RoleType.Requester },
                new UserRole { UserId = rows.UserId, RoleId = RoleType.Requester }));

    [DatabaseFact]
    public Task Users_RejectAnEmailWithUpperCaseLetters() =>
        AssertCheckAsync("ck_users_email_lowercase", (context, _) =>
            context.Add(new User { Name = "Test", Email = "Upper@protocolo.invalid" }));

    [DatabaseFact]
    public Task DocumentTypes_RejectAnUnsetDayCountMode() =>
        AssertCheckAsync("ck_document_types_day_count_mode", (context, _) =>
            context.Add(new DocumentType { Name = "Invalid" }));

    [DatabaseFact]
    public Task DocumentTypes_RejectANegativeLeadTime() =>
        AssertCheckAsync("ck_document_types_lead_time_days", (context, _) =>
            context.Add(new DocumentType
            {
                Name = "Invalid",
                DayCountMode = DayCountMode.CalendarDays,
                LeadTimeDays = -1,
            }));

    [DatabaseFact]
    public Task DocumentRequests_RejectAnUnsetMode() =>
        AssertCheckAsync("ck_document_requests_mode", (context, rows) =>
            context.Add(NewRequest(rows, mode: default)));

    [DatabaseFact]
    public Task DocumentRequests_RejectAnUnknownStatus() =>
        AssertCheckAsync("ck_document_requests_status", (context, rows) =>
        {
            var request = NewRequest(rows);
            request.Status = (RequestStatus)99;
            context.Add(request);
        });

    [DatabaseFact]
    public Task DocumentRequests_RejectZeroCopies() =>
        AssertCheckAsync("ck_document_requests_copy_count", (context, rows) =>
        {
            var request = NewRequest(rows);
            request.CopyCount = 0;
            context.Add(request);
        });

    [DatabaseFact]
    public Task FileVersions_RejectAnUnsetType() =>
        AssertCheckAsync("ck_file_versions_type", (context, rows) =>
            context.Add(NewFileVersion(rows, type: default)));

    [DatabaseFact]
    public Task FileVersions_RejectNumberZero() =>
        AssertCheckAsync("ck_file_versions_number", (context, rows) =>
            context.Add(NewFileVersion(rows, number: 0)));

    [DatabaseFact]
    public Task FileVersions_RejectANegativeSize() =>
        AssertCheckAsync("ck_file_versions_size_in_bytes", (context, rows) =>
            context.Add(NewFileVersion(rows, sizeInBytes: -1)));

    [DatabaseFact]
    public Task StatusChanges_RejectAnUnsetNewStatus() =>
        AssertCheckAsync("ck_status_changes_new_status", (context, rows) =>
            context.Add(new StatusChange { DocumentRequestId = rows.RequestId, UserId = rows.UserId }));

    [DatabaseFact]
    public Task StatusChanges_RejectAnUnknownPreviousStatus() =>
        AssertCheckAsync("ck_status_changes_previous_status", (context, rows) =>
            context.Add(new StatusChange
            {
                DocumentRequestId = rows.RequestId,
                UserId = rows.UserId,
                PreviousStatus = (RequestStatus)99,
                NewStatus = RequestStatus.InReview,
            }));

    private Task AssertCheckAsync(string constraint, Action<ProtocoloDbContext, ParentRows> arrange) =>
        AssertViolationAsync(PostgresErrorCodes.CheckViolation, constraint, arrange);

    // Everything runs in a transaction that is never committed, so tests stay independent.
    private async Task AssertViolationAsync(
        string sqlState,
        string constraint,
        Action<ProtocoloDbContext, ParentRows> arrange)
    {
        await using var context = database.CreateContext();
        await using var transaction = await context.Database.BeginTransactionAsync();
        var rows = await AddParentRowsAsync(context);
        arrange(context, rows);

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());

        var postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(sqlState, postgresException.SqlState);
        Assert.Equal(constraint, postgresException.ConstraintName);
    }

    private static async Task<ParentRows> AddParentRowsAsync(ProtocoloDbContext context)
    {
        var user = new User { Name = "Test", Email = "test@protocolo.invalid" };
        var documentType = new DocumentType { Name = "Test type", DayCountMode = DayCountMode.BusinessDays };
        context.AddRange(user, documentType);
        await context.SaveChangesAsync();

        var request = NewRequest(new ParentRows(user.Id, documentType.Id, 0));
        context.Add(request);
        await context.SaveChangesAsync();

        return new ParentRows(user.Id, documentType.Id, request.Id);
    }

    private static DocumentRequest NewRequest(ParentRows rows, SubmissionMode mode = SubmissionMode.Full) =>
        new()
        {
            Title = "Test",
            DocumentTypeId = rows.DocumentTypeId,
            UnitId = 1,
            SegmentId = 1,
            RequesterId = rows.UserId,
            Mode = mode,
        };

    private static FileVersion NewFileVersion(
        ParentRows rows,
        FileVersionType type = FileVersionType.Original,
        int number = 1,
        long sizeInBytes = 1) =>
        new()
        {
            DocumentRequestId = rows.RequestId,
            Number = number,
            Type = type,
            StorageKey = "test/file",
            OriginalName = "file.pdf",
            SizeInBytes = sizeInBytes,
            UploadedById = rows.UserId,
        };

    private sealed record ParentRows(int UserId, int DocumentTypeId, long RequestId);
}
