using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Protocolo.Api.Shared.Persistence;

/// <summary>Lets "dotnet ef" create the context without starting the API.</summary>
public sealed class ProtocoloDbContextFactory : IDesignTimeDbContextFactory<ProtocoloDbContext>
{
    public ProtocoloDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<ProtocoloDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        // Commands that do not connect (migrations add, has-pending-model-changes)
        // work without a connection string.
        var options = new DbContextOptionsBuilder<ProtocoloDbContext>();
        options.UseProtocoloPostgres(
            configuration.GetConnectionString(PersistenceExtensions.ConnectionStringName));

        return new ProtocoloDbContext(options.Options);
    }
}
