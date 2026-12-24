using System.Security.Claims;
using Protocolo.Api.Shared;
using Protocolo.Api.Shared.Authentication;

namespace Protocolo.Api.Modules.Access.Application;

public sealed class CurrentUserReader : ICurrentUserReader
{
    public static readonly Error MissingClaim = new(
        "access.current_user.missing_claim",
        "A autenticação não informou todos os dados obrigatórios do usuário.");

    public Result<CurrentUser> Read(ClaimsPrincipal principal)
    {
        var name = principal.FindFirstValue(ClaimNames.Name);
        var email = principal.FindFirstValue(ClaimNames.Email);
        var role = principal.FindFirstValue(ClaimNames.Role);

        if (string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(role))
        {
            return Result<CurrentUser>.Failure(MissingClaim);
        }

        return Result<CurrentUser>.Success(new CurrentUser(name, email, role));
    }
}
