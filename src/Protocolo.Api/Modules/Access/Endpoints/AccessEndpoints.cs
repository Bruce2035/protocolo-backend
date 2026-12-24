using System.Security.Claims;
using Protocolo.Api.Modules.Access.Application;

namespace Protocolo.Api.Modules.Access.Endpoints;

public static class AccessEndpoints
{
    public static RouteGroupBuilder MapAccessEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/me", GetCurrentUser)
            .Produces<CurrentUser>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return group;
    }

    private static IResult GetCurrentUser(ClaimsPrincipal principal, ICurrentUserReader reader)
    {
        var result = reader.Read(principal);

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Usuário não identificado",
                detail: result.Error!.Message);
    }
}
