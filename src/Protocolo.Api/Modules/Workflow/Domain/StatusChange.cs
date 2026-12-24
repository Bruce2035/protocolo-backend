using Protocolo.Api.Shared.Domain;

namespace Protocolo.Api.Modules.Workflow.Domain;

public sealed class StatusChange
{
    public long Id { get; set; }

    public long DocumentRequestId { get; set; }

    public RequestStatus? PreviousStatus { get; set; }

    public RequestStatus NewStatus { get; set; }

    public int UserId { get; set; }

    public DateTimeOffset OccurredAt { get; set; }

    public string? Reason { get; set; }
}
