using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Protocolo.Api.Modules.Access.Domain;

namespace Protocolo.Api.Shared.Persistence.Configurations;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(40);
        builder.HasIndex(x => x.Name).IsUnique();

        builder.HasData(
            new Role { Id = RoleType.Administrator, Name = "Administrador" },
            new Role { Id = RoleType.Requester, Name = "Solicitante" },
            new Role { Id = RoleType.Supervisor, Name = "Supervisor" },
            new Role { Id = RoleType.Assistant, Name = "Assistente" },
            new Role { Id = RoleType.Reviewer, Name = "Revisor" },
            new Role { Id = RoleType.Formatter, Name = "Formatador" },
            new Role { Id = RoleType.PrintOperator, Name = "Impressão" },
            new Role { Id = RoleType.Analyst, Name = "Analista" });
    }
}
