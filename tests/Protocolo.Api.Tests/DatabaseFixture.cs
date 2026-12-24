using Microsoft.EntityFrameworkCore;
using Npgsql;
using Protocolo.Api.Shared.Persistence;

namespace Protocolo.Api.Tests;

/// <summary>Applies the migrations to a temporary database, dropped at the end.</summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private string? _connectionString;

    public ProtocoloDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ProtocoloDbContext>();
        options.UseProtocoloPostgres(
            _connectionString ?? throw new InvalidOperationException(
                $"{DatabaseFactAttribute.ConnectionStringVariable} is not set."));

        return new ProtocoloDbContext(options.Options);
    }

    public async Task InitializeAsync()
    {
        var server = Environment.GetEnvironmentVariable(DatabaseFactAttribute.ConnectionStringVariable);
        if (string.IsNullOrWhiteSpace(server))
        {
            return;
        }

        // A new database each run, so the developer's data is never touched.
        _connectionString = new NpgsqlConnectionStringBuilder(server)
        {
            Database = $"protocolo_test_{Guid.NewGuid():N}",
            Pooling = false,
        }.ConnectionString;

        await using var context = CreateContext();
        await context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (_connectionString is not null)
        {
            await using var context = CreateContext();
            await context.Database.EnsureDeletedAsync();
        }
    }
}
