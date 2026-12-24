using Protocolo.Api.Modules.Access.Application;
using Protocolo.Api.Modules.Access.Endpoints;

namespace Protocolo.Api.Modules.Access;

public static class AccessModule
{
    public static IServiceCollection AddAccessModule(this IServiceCollection services) =>
        services.AddAccessApplication();

    public static IEndpointRouteBuilder MapAccessModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/access")
            .WithTags("Access")
            .RequireAuthorization()
            .MapAccessEndpoints();

        return endpoints;
    }
}
