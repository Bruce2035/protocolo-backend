using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Protocolo.Api.Shared.Persistence;

public static class CheckConstraintExtensions
{
    public static void HasCheck<TEntity>(this EntityTypeBuilder<TEntity> builder, string name, string sql)
        where TEntity : class =>
        builder.ToTable(table => table.HasCheckConstraint(name, sql));

    /// <summary>
    /// Restricts a text column to the member names of an enum. A new member therefore
    /// changes the model and requires a migration.
    /// </summary>
    public static void HasEnumCheck<TEnum>(this EntityTypeBuilder builder, string table, string column)
        where TEnum : struct, Enum
    {
        var values = string.Join(", ", Enum.GetNames<TEnum>().Select(name => $"'{name}'"));

        builder.ToTable(t => t.HasCheckConstraint($"ck_{table}_{column}", $"{column} IN ({values})"));
    }
}
