using System.Security.Claims;
using Protocolo.Api.Compartilhado;

namespace Protocolo.Api.Modulos.Acesso.Aplicacao;

public interface IObterUsuarioAtual
{
    Result<UsuarioAtualDto> Executar(ClaimsPrincipal principal);
}
