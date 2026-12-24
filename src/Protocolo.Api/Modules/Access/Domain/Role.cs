namespace Protocolo.Api.Modules.Access.Domain;

public sealed class Role
{
    public RoleType Id { get; set; }

    public required string Name { get; set; }
}
