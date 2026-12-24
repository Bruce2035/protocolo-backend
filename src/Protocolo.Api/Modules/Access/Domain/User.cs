namespace Protocolo.Api.Modules.Access.Domain;

public sealed class User
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public string? SsoIdentifier { get; set; }

    public int? LegacyId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }
}
