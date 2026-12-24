namespace Protocolo.Api.Modules.Catalog.Domain;

public sealed class Grade
{
    public int Id { get; set; }

    public int SegmentId { get; set; }

    public required string Name { get; set; }

    public bool? RequiresSupervision { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
