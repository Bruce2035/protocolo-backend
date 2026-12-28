namespace Protocolo.Api.Modulos.Fluxo;

public static class ModuloFluxoExtensions
{
    private const string RotaBase = "/api/fluxo";

    public static IServiceCollection AddModuloFluxo(this IServiceCollection services)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapModuloFluxo(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("Fluxo");
        return endpoints;
    }
}
