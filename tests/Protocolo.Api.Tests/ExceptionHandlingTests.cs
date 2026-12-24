using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Protocolo.Api.Modules.Access.Application;
using Protocolo.Api.Shared;

namespace Protocolo.Api.Tests;

public sealed class ExceptionHandlingTests
{
    private const string InternalMessage = "secret internal detail";

    [Theory]
    [InlineData("Development")]
    [InlineData("Production")]
    public async Task UnhandledException_ReturnsProblemWithoutInternalDetails(string environment)
    {
        // Outside Development there is no mock user, so authorization is bypassed there
        // to reach the endpoint.
        await using var factory = new ApiFactory(environment, mockEnabled: true);
        using var client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<ICurrentUserReader, ThrowingCurrentUserReader>();
                if (environment != "Development")
                {
                    services.AllowAnonymousRequests();
                }
            }))
            .CreateClient();

        var response = await client.GetAsync("/api/access/me");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Erro interno", body);
        Assert.DoesNotContain(InternalMessage, body);
        Assert.DoesNotContain(nameof(InvalidOperationException), body);
    }

    private sealed class ThrowingCurrentUserReader : ICurrentUserReader
    {
        public Result<CurrentUser> Read(ClaimsPrincipal principal) =>
            throw new InvalidOperationException(InternalMessage);
    }
}
