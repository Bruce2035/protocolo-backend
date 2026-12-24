using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Catalog.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class SegmentConfiguration : IEntityTypeConfiguration<Segment>
{
    public void Configure(EntityTypeBuilder<Segment> builder)
    {
        builder.Property(x => x.Id).HasIdentityOptions(startValue: 100);
        builder.Property(x => x.Name).HasMaxLength(60);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasIndex(x => x.LegacyCode).IsUnique();

        builder.HasData(
            new Segment { Id = 1, Name = "Infantil", RequiresSupervision = true, SortOrder = 1, LegacyCode = 1 },
            new Segment { Id = 2, Name = "Fundamental 1", RequiresSupervision = true, SortOrder = 2, LegacyCode = 2 },
            new Segment { Id = 3, Name = "Fundamental 2", RequiresSupervision = false, SortOrder = 3, LegacyCode = 3 },
            new Segment { Id = 4, Name = "Médio", RequiresSupervision = false, SortOrder = 4, LegacyCode = 4 },
            new Segment { Id = 5, Name = "Integral", RequiresSupervision = false, SortOrder = 5, LegacyCode = 5 },
            new Segment { Id = 6, Name = "Administrativo", RequiresSupervision = false, SortOrder = 6, LegacyCode = 0 });
    }
}
