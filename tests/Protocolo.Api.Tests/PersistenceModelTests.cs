using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Protocolo.Api.Shared.Persistence;

namespace Protocolo.Api.Tests;

public sealed class PersistenceModelTests
{
    [Fact]
    public void Model_MapsTheExpectedTables()
    {
        string[] expected =
        [
            "document_requests", "document_types", "file_versions", "grades", "holidays", "roles",
            "segments", "status_changes", "subjects", "units", "user_roles", "users",
        ];

        var tables = GetModel().GetEntityTypes().Select(entity => entity.GetTableName()!);

        Assert.Equal(expected, tables.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ForeignKeys_AreRestrictExceptUserRolesToUsers()
    {
        var cascading = GetModel().GetEntityTypes()
            .SelectMany(entity => entity.GetForeignKeys())
            .Where(key => key.DeleteBehavior != DeleteBehavior.Restrict)
            .ToList();

        var key = Assert.Single(cascading);
        Assert.Equal(DeleteBehavior.Cascade, key.DeleteBehavior);
        Assert.Equal("user_roles", key.DeclaringEntityType.GetTableName());
        Assert.Equal("users", key.PrincipalEntityType.GetTableName());
    }

    private static IModel GetModel()
    {
        using var context = new ProtocoloDbContextFactory().CreateDbContext([]);

        return context.GetService<IDesignTimeModel>().Model;
    }
}
