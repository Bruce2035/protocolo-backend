namespace Protocolo.Api.Modulos.Relatorios;

public static class ModuloRelatoriosExtensions
{
    private const string RotaBase = "/api/relatorios";

    public static IServiceCollection AddModuloRelatorios(this IServiceCollection services)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapModuloRelatorios(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("Relatorios");
        return endpoints;
    }
}
