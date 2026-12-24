using Protocolo.Api.Shared.Domain;

namespace Protocolo.Api.Modules.Requests.Domain;

public sealed class DocumentRequest
{
    public long Id { get; set; }

    public required string Title { get; set; }

    public int DocumentTypeId { get; set; }

    public int UnitId { get; set; }

    public int SegmentId { get; set; }

    public int? GradeId { get; set; }

    public int? SubjectId { get; set; }

    public int RequesterId { get; set; }

    public int? SupervisorId { get; set; }

    public int? AssistantId { get; set; }

    public int? ReviewerId { get; set; }

    public int? FormatterId { get; set; }

    public SubmissionMode Mode { get; set; }

    public long? SourceRequestId { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public bool ShouldPrint { get; set; }

    public int? CopyCount { get; set; }

    public string? Shift { get; set; }

    public string? ClassGroup { get; set; }

    public string? Notes { get; set; }

    public DateTimeOffset RequestedAt { get; set; }

    public DateOnly ApplicationDate { get; set; }

    public DateOnly MinimumApplicationDate { get; set; }

    public DateTimeOffset? DeliveredAt { get; set; }

    public bool? ReviewAlreadyFormatted { get; set; }

    public bool? ReviewIncludedCopydesk { get; set; }

    public int? LegacyId { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }
}
