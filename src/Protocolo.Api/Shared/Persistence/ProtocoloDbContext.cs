using Microsoft.EntityFrameworkCore;
using Protocolo.Api.Modules.Access.Domain;
using Protocolo.Api.Modules.Catalog.Domain;
using Protocolo.Api.Modules.DeadlinesNotifications.Domain;
using Protocolo.Api.Modules.Files.Domain;
using Protocolo.Api.Modules.Requests.Domain;
using Protocolo.Api.Modules.Workflow.Domain;

namespace Protocolo.Api.Shared.Persistence;

public sealed class ProtocoloDbContext(DbContextOptions<ProtocoloDbContext> options) : DbContext(options)
{
    public DbSet<Unit> Units => Set<Unit>();

    public DbSet<Segment> Segments => Set<Segment>();

    public DbSet<Grade> Grades => Set<Grade>();

    public DbSet<Subject> Subjects => Set<Subject>();

    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();

    public DbSet<Holiday> Holidays => Set<Holiday>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<User> Users => Set<User>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<DocumentRequest> DocumentRequests => Set<DocumentRequest>();

    public DbSet<FileVersion> FileVersions => Set<FileVersion>();

    public DbSet<StatusChange> StatusChanges => Set<StatusChange>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProtocoloDbContext).Assembly);
}
