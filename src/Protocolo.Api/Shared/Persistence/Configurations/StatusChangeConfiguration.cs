using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Access.Domain;
using Protocolo.Api.Modules.Requests.Domain;
using Protocolo.Api.Modules.Workflow.Domain;
using Protocolo.Api.Shared.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class StatusChangeConfiguration : IEntityTypeConfiguration<StatusChange>
{
    public void Configure(EntityTypeBuilder<StatusChange> builder)
    {
        builder.Property(x => x.PreviousStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.NewStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.Reason).HasMaxLength(2000);
        builder.HasIndex(x => new { x.DocumentRequestId, x.OccurredAt });
        builder.HasIndex(x => new { x.NewStatus, x.OccurredAt });
        builder.HasOne<DocumentRequest>().WithMany().HasForeignKey(x => x.DocumentRequestId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);

        builder.HasEnumCheck<RequestStatus>("status_changes", "previous_status");
        builder.HasEnumCheck<RequestStatus>("status_changes", "new_status");
    }
}
