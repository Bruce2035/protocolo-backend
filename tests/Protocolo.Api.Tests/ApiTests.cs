using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Protocolo.Api.Compartilhado;
using Protocolo.Api.Modulos.Acesso.Aplicacao;

namespace Protocolo.Api.Tests;

public class ApiTests
{
    private sealed record UsuarioResposta(string Nome, string Email, string Perfil);

    private sealed class ObterUsuarioAtualQuebrado : IObterUsuarioAtual
    {
        public Result<UsuarioAtualDto> Executar(ClaimsPrincipal principal) =>
            throw new InvalidOperationException("falha simulada");
    }

    [Fact]
    public async Task Health_Responde200_SemAutenticacao()
    {
        await using var fabrica = new ProtocoloApiFactory();
        using var cliente = fabrica.CreateClient();

        var resposta = await cliente.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task AcessoEu_Responde401_SemAutenticacao()
    {
        await using var fabrica = new ProtocoloApiFactory(simuladaAtiva: false);
        using var cliente = fabrica.CreateClient();

        var resposta = await cliente.GetAsync("/api/acesso/eu");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task AcessoEu_Responde200ComUsuarioSimulado()
    {
        await using var fabrica = new ProtocoloApiFactory(simuladaAtiva: true);
        using var cliente = fabrica.CreateClient();

        var resposta = await cliente.GetAsync("/api/acesso/eu");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var usuario = await resposta.Content.ReadFromJsonAsync<UsuarioResposta>(
            new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        Assert.Equal(new UsuarioResposta("Fulano de Teste", "fulano@exemplo.invalid", "Revisor"), usuario);
    }

    [Fact]
    public async Task UsuarioSimulado_NuncaFicaAtivoForaDeDevelopment()
    {
        await using var fabrica = new ProtocoloApiFactory(ambiente: "Production", simuladaAtiva: true);
        using var cliente = fabrica.CreateClient();

        var resposta = await cliente.GetAsync("/api/acesso/eu");

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    [Fact]
    public async Task ExcecaoNaoTratada_RetornaProblemDetails500()
    {
        await using var fabrica = new ProtocoloApiFactory(
            simuladaAtiva: true,
            configurarServicos: servicos =>
                servicos.Replace(ServiceDescriptor.Singleton<IObterUsuarioAtual, ObterUsuarioAtualQuebrado>()));
        using var cliente = fabrica.CreateClient();

        var resposta = await cliente.GetAsync("/api/acesso/eu");

        Assert.Equal(HttpStatusCode.InternalServerError, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.DoesNotContain("falha simulada", corpo);
    }

    [Fact]
    public async Task Cors_PermiteApenasAOrigemDoFront()
    {
        await using var fabrica = new ProtocoloApiFactory();
        using var cliente = fabrica.CreateClient();

        var permitida = new HttpRequestMessage(HttpMethod.Get, "/health");
        permitida.Headers.Add("Origin", ProtocoloApiFactory.OrigemFront);
        var respostaPermitida = await cliente.SendAsync(permitida);

        var negada = new HttpRequestMessage(HttpMethod.Get, "/health");
        negada.Headers.Add("Origin", "http://outra-origem.exemplo.invalid");
        var respostaNegada = await cliente.SendAsync(negada);

        Assert.Equal(
            ProtocoloApiFactory.OrigemFront,
            respostaPermitida.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.False(respostaNegada.Headers.Contains("Access-Control-Allow-Origin"));
    }
}
