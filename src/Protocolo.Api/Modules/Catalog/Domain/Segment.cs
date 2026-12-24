namespace Protocolo.Api.Modules.Catalog.Domain;

public sealed class Segment
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public bool RequiresSupervision { get; set; }

    public int SortOrder { get; set; }

    public int? LegacyCode { get; set; }

    public bool IsActive { get; set; } = true;
}
