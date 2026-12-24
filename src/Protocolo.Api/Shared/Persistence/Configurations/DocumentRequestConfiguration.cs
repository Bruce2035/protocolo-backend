using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Access.Domain;
using Protocolo.Api.Modules.Catalog.Domain;
using Protocolo.Api.Modules.Requests.Domain;
using Protocolo.Api.Shared.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class DocumentRequestConfiguration : IEntityTypeConfiguration<DocumentRequest>
{
    public void Configure(EntityTypeBuilder<DocumentRequest> builder)
    {
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Shift).HasMaxLength(30);
        builder.Property(x => x.ClassGroup).HasMaxLength(60);
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.Property(x => x.Mode).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .HasDefaultValue(RequestStatus.Pending);
        builder.HasIndex(x => x.LegacyId).IsUnique();
        builder.HasIndex(x => new { x.Status, x.UnitId });
        builder.HasIndex(x => x.RequesterId);
        builder.HasIndex(x => x.ReviewerId);
        builder.HasIndex(x => x.SupervisorId);
        builder.HasIndex(x => x.ApplicationDate);
        builder.HasIndex(x => x.RequestedAt);

        builder.HasOne<DocumentType>().WithMany().HasForeignKey(x => x.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Unit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Segment>().WithMany().HasForeignKey(x => x.SegmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Grade>().WithMany().HasForeignKey(x => x.GradeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Subject>().WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.RequesterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.SupervisorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.AssistantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.FormatterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<DocumentRequest>().WithMany().HasForeignKey(x => x.SourceRequestId).OnDelete(DeleteBehavior.Restrict);

        builder.HasEnumCheck<SubmissionMode>("document_requests", "mode");
        builder.HasEnumCheck<RequestStatus>("document_requests", "status");
        builder.HasCheck("ck_document_requests_copy_count", "copy_count > 0");
    }
}
