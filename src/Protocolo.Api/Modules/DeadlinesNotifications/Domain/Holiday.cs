namespace Protocolo.Api.Modules.DeadlinesNotifications.Domain;

public sealed class Holiday
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public required string Name { get; set; }

    public int? UnitId { get; set; }
}
