using Protocolo.Api.Modules.Files.Application;
using Protocolo.Api.Modules.Files.Endpoints;

namespace Protocolo.Api.Modules.Files;

public static class FilesModule
{
    public static IServiceCollection AddFilesModule(this IServiceCollection services) =>
        services.AddFilesApplication();

    public static IEndpointRouteBuilder MapFilesModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/files")
            .WithTags("Files")
            .RequireAuthorization()
            .MapFilesEndpoints();

        return endpoints;
    }
}
