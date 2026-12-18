using Protocolo.Api.Modulos.Acesso.Aplicacao;
using Protocolo.Api.Modulos.Acesso.Endpoints;

namespace Protocolo.Api.Modulos.Acesso;

public static class ModuloAcessoExtensions
{
    private const string RotaBase = "/api/acesso";

    public static IServiceCollection AddModuloAcesso(this IServiceCollection services)
    {
        services.AddSingleton<IObterUsuarioAtual, ObterUsuarioAtual>();
        return services;
    }

    public static IEndpointRouteBuilder MapModuloAcesso(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("Acesso").MapAcessoEndpoints();
        return endpoints;
    }
}
