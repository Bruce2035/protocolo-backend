namespace Protocolo.Api.Modules.Catalog.Domain;

public sealed class Unit
{
    public int Id { get; set; }

    public required string Abbreviation { get; set; }

    public required string Name { get; set; }

    public int? LegacyCode { get; set; }

    public bool IsActive { get; set; } = true;
}
