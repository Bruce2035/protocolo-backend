namespace Protocolo.Api.Modules.Catalog.Domain;

public sealed class Subject
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public bool IsActive { get; set; } = true;
}
