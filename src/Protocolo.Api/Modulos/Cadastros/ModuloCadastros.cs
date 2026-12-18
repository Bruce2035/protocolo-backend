namespace Protocolo.Api.Modulos.Cadastros;

public static class ModuloCadastrosExtensions
{
    private const string RotaBase = "/api/cadastros";

    public static IServiceCollection AddModuloCadastros(this IServiceCollection services)
    {
        return services;
    }

    public static IEndpointRouteBuilder MapModuloCadastros(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup(RotaBase).WithTags("Cadastros");
        return endpoints;
    }
}
