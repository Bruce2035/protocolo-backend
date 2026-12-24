using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Catalog.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
{
    public void Configure(EntityTypeBuilder<DocumentType> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.DayCountMode).HasConversion<string>().HasMaxLength(30);
        builder.HasIndex(x => x.Name).IsUnique();

        builder.HasEnumCheck<DayCountMode>("document_types", "day_count_mode");
        builder.HasCheck("ck_document_types_lead_time_days", "lead_time_days >= 0");
    }
}
