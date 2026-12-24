namespace Protocolo.Api.Modules.Access.Domain;

public sealed class UserRole
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public RoleType RoleId { get; set; }

    public int? UnitId { get; set; }

    public int? SegmentId { get; set; }

    public int? SubjectId { get; set; }

    public string? JobTitle { get; set; }
}
