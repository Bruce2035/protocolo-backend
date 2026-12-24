namespace Protocolo.Api.Modules.Catalog.Domain;

public sealed class DocumentType
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public int LeadTimeDays { get; set; }

    public DayCountMode DayCountMode { get; set; }

    public bool IsActive { get; set; } = true;
}
