namespace Protocolo.Api.Modulos.PrazosNotificacoes;

public static class ModuloPrazosNotificacoesExtensions
{
    private const string RotaBase = "/api/prazosnotificacoes";

    public static IServiceCollection AddModuloPrazosNotificacoes(this IServiceCollection services)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapModuloPrazosNotificacoes(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("PrazosNotificacoes");
        return endpoints;
    }
}
