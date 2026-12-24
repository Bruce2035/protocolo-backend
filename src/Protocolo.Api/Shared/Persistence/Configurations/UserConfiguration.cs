using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Access.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(150);
        builder.Property(x => x.Email).HasMaxLength(254);
        builder.Property(x => x.SsoIdentifier).HasMaxLength(100);
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasIndex(x => x.SsoIdentifier).IsUnique();
        builder.HasIndex(x => x.LegacyId).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint("ck_users_email_lowercase", "email = lower(email)"));
    }
}
