using System.Security.Claims;
using Protocolo.Api.Shared;

namespace Protocolo.Api.Modules.Access.Application;

public interface ICurrentUserReader
{
    Result<CurrentUser> Read(ClaimsPrincipal principal);
}
