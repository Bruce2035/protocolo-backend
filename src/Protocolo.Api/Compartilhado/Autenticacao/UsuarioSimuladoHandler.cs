using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Protocolo.Api.Compartilhado.Autenticacao;

public sealed class UsuarioSimuladoOptions : AuthenticationSchemeOptions
{
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string Perfil { get; set; } = "";
}

/// <summary>
/// Handler de autenticação apenas para desenvolvimento: autentica toda requisição
/// como um usuário fixo vindo da configuração. Só é registrado em Development.
/// </summary>
public sealed class UsuarioSimuladoHandler(
    IOptionsMonitor<UsuarioSimuladoOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<UsuarioSimuladoOptions>(options, logger, encoder)
{
    public const string Esquema = "UsuarioSimulado";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identidade = new ClaimsIdentity(
            [
                new Claim(ClaimsUsuario.Nome, Options.Nome),
                new Claim(ClaimsUsuario.Email, Options.Email),
                new Claim(ClaimsUsuario.Perfil, Options.Perfil)
            ],
            Esquema,
            ClaimsUsuario.Nome,
            ClaimsUsuario.Perfil);

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identidade), Esquema);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
