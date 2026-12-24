using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Catalog.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.Property(x => x.Id).HasIdentityOptions(startValue: 100);
        builder.Property(x => x.Abbreviation).HasMaxLength(10);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.HasIndex(x => x.Abbreviation).IsUnique();
        builder.HasIndex(x => x.LegacyCode).IsUnique();

        // Ids 1 to 99 are reserved for seed data.
        builder.HasData(
            new Unit { Id = 1, Abbreviation = "BH", Name = "Belo Horizonte", LegacyCode = 2 },
            new Unit { Id = 2, Abbreviation = "CT", Name = "Contagem", LegacyCode = 3 },
            new Unit { Id = 3, Abbreviation = "NL", Name = "Nova Lima", LegacyCode = 13 },
            new Unit { Id = 4, Abbreviation = "GZ", Name = "GZ", LegacyCode = 15 });
    }
}
