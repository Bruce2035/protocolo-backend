using Protocolo.Api.Modules.Requests.Application;
using Protocolo.Api.Modules.Requests.Endpoints;

namespace Protocolo.Api.Modules.Requests;

public static class RequestsModule
{
    public static IServiceCollection AddRequestsModule(this IServiceCollection services) =>
        services.AddRequestsApplication();

    public static IEndpointRouteBuilder MapRequestsModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/requests")
            .WithTags("Requests")
            .RequireAuthorization()
            .MapRequestsEndpoints();

        return endpoints;
    }
}
