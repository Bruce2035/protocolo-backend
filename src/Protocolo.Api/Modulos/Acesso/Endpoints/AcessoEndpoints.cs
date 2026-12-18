using Protocolo.Api.Modulos.Acesso.Aplicacao;

namespace Protocolo.Api.Modulos.Acesso.Endpoints;

public static class AcessoEndpoints
{
    public static RouteGroupBuilder MapAcessoEndpoints(this RouteGroupBuilder grupo)
    {
        grupo.MapGet("/eu", (HttpContext contexto, IObterUsuarioAtual obterUsuarioAtual) =>
        {
            var resultado = obterUsuarioAtual.Executar(contexto.User);

            return resultado.Sucesso
                ? Results.Ok(resultado.Valor)
                : Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Usuário não identificado.",
                    detail: resultado.Erro.Mensagem);
        })
        .RequireAuthorization()
        .WithName("ObterUsuarioAtual");

        return grupo;
    }
}
