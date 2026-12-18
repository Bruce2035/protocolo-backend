namespace Protocolo.Api.Modulos.Revisao;

public static class ModuloRevisaoExtensions
{
    private const string RotaBase = "/api/revisao";

    public static IServiceCollection AddModuloRevisao(this IServiceCollection services)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapModuloRevisao(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("Revisao");
        return endpoints;
    }
}
