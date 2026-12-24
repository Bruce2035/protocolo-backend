namespace Protocolo.Api.Tests;

/// <summary>
/// A test that needs PostgreSQL. It is skipped when no server is configured, except in
/// CI, where it runs and fails so that a configuration mistake cannot hide it.
/// </summary>
public sealed class DatabaseFactAttribute : FactAttribute
{
    public const string ConnectionStringVariable = "PROTOCOLO_TEST_DATABASE";

    public DatabaseFactAttribute()
    {
        var isConfigured = !string.IsNullOrWhiteSpace(
            Environment.GetEnvironmentVariable(ConnectionStringVariable));

        if (!isConfigured && Environment.GetEnvironmentVariable("CI") != "true")
        {
            Skip = $"Set {ConnectionStringVariable} to run the database tests.";
        }
    }
}
