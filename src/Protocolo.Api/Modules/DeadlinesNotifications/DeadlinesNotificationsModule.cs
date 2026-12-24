using Protocolo.Api.Modules.DeadlinesNotifications.Application;
using Protocolo.Api.Modules.DeadlinesNotifications.Endpoints;

namespace Protocolo.Api.Modules.DeadlinesNotifications;

public static class DeadlinesNotificationsModule
{
    public static IServiceCollection AddDeadlinesNotificationsModule(this IServiceCollection services) =>
        services.AddDeadlinesNotificationsApplication();

    public static IEndpointRouteBuilder MapDeadlinesNotificationsModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/deadlines-notifications")
            .WithTags("DeadlinesNotifications")
            .RequireAuthorization()
            .MapDeadlinesNotificationsEndpoints();

        return endpoints;
    }
}
