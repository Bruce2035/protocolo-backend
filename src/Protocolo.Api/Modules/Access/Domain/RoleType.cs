namespace Protocolo.Api.Modules.Access.Domain;

/// <summary>Values 2 to 8 are the role ids of the legacy system.</summary>
public enum RoleType : short
{
    Administrator = 1,
    Requester = 2,
    Supervisor = 3,
    Assistant = 4,
    Reviewer = 5,
    Formatter = 6,
    PrintOperator = 7,
    Analyst = 8,
}
