using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Protocolo.Api.Tests;

internal static class AuthorizationTestExtensions
{
    public static void AllowAnonymousRequests(this IServiceCollection services) =>
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, AlwaysContinue>();

    private sealed class AlwaysContinue : IAuthorizationMiddlewareResultHandler
    {
        public Task HandleAsync(
            RequestDelegate next,
            HttpContext context,
            AuthorizationPolicy policy,
            PolicyAuthorizationResult authorizeResult) => next(context);
    }
}
