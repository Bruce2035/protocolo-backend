using System.Security.Claims;
using Protocolo.Api.Compartilhado;
using Protocolo.Api.Compartilhado.Autenticacao;

namespace Protocolo.Api.Modulos.Acesso.Aplicacao;

public sealed class ObterUsuarioAtual : IObterUsuarioAtual
{
    public Result<UsuarioAtualDto> Executar(ClaimsPrincipal principal)
    {
        var nome = principal.FindFirstValue(ClaimsUsuario.Nome);
        var email = principal.FindFirstValue(ClaimsUsuario.Email);
        var perfil = principal.FindFirstValue(ClaimsUsuario.Perfil);

        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(perfil))
        {
            return Result<UsuarioAtualDto>.Fail(
                "acesso.usuario_incompleto",
                "O token não contém nome, e-mail e perfil do usuário.");
        }

        return Result<UsuarioAtualDto>.Ok(new UsuarioAtualDto(nome, email, perfil));
    }
}
