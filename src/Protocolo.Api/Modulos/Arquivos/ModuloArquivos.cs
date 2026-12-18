namespace Protocolo.Api.Modulos.Arquivos;

public static class ModuloArquivosExtensions
{
    private const string RotaBase = "/api/arquivos";

    public static IServiceCollection AddModuloArquivos(this IServiceCollection services)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapModuloArquivos(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("Arquivos");
        return endpoints;
    }
}
