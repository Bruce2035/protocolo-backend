using Microsoft.AspNetCore.Diagnostics;

namespace Protocolo.Api.Shared;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Unhandled exception on {Method} {Path}",
            httpContext.Request.Method,
            httpContext.Request.Path);

        await Results.Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Erro interno",
                detail: "Ocorreu um erro inesperado. Tente novamente mais tarde.")
            .ExecuteAsync(httpContext);

        return true;
    }
}
