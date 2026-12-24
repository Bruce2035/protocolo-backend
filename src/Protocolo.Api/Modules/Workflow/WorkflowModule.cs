using Protocolo.Api.Modules.Workflow.Application;
using Protocolo.Api.Modules.Workflow.Endpoints;

namespace Protocolo.Api.Modules.Workflow;

public static class WorkflowModule
{
    public static IServiceCollection AddWorkflowModule(this IServiceCollection services) =>
        services.AddWorkflowApplication();

    public static IEndpointRouteBuilder MapWorkflowModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/workflow")
            .WithTags("Workflow")
            .RequireAuthorization()
            .MapWorkflowEndpoints();

        return endpoints;
    }
}
