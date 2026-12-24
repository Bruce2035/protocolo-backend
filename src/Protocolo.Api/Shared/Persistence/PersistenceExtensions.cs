using Microsoft.EntityFrameworkCore;

namespace Protocolo.Api.Shared.Persistence;

public static class PersistenceExtensions
{
    public const string ConnectionStringName = "Protocolo";

    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services.AddDbContext<ProtocoloDbContext>(options =>
            options.UseProtocoloPostgres(configuration.GetConnectionString(ConnectionStringName)));

    /// <summary>Provider settings shared by the API and the design-time factory.</summary>
    public static DbContextOptionsBuilder UseProtocoloPostgres(
        this DbContextOptionsBuilder options,
        string? connectionString) =>
        options
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history"))
            .UseSnakeCaseNamingConvention();
}
