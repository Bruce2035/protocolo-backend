namespace Protocolo.Api.Modulos.Solicitacoes;

public static class ModuloSolicitacoesExtensions
{
    private const string RotaBase = "/api/solicitacoes";

    public static IServiceCollection AddModuloSolicitacoes(this IServiceCollection services)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapModuloSolicitacoes(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("Solicitacoes");
        return endpoints;
    }
}
