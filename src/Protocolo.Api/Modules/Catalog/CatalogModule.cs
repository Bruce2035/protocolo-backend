using Protocolo.Api.Modules.Catalog.Application;
using Protocolo.Api.Modules.Catalog.Endpoints;

namespace Protocolo.Api.Modules.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services) =>
        services.AddCatalogApplication();

    public static IEndpointRouteBuilder MapCatalogModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/catalog")
            .WithTags("Catalog")
            .RequireAuthorization()
            .MapCatalogEndpoints();

        return endpoints;
    }
}
