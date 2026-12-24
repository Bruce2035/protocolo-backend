using Protocolo.Api.Modules.Reports.Application;
using Protocolo.Api.Modules.Reports.Endpoints;

namespace Protocolo.Api.Modules.Reports;

public static class ReportsModule
{
    public static IServiceCollection AddReportsModule(this IServiceCollection services) =>
        services.AddReportsApplication();

    public static IEndpointRouteBuilder MapReportsModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/reports")
            .WithTags("Reports")
            .RequireAuthorization()
            .MapReportsEndpoints();

        return endpoints;
    }
}
