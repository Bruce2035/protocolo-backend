namespace Protocolo.Api.Tests;

public sealed class CorsTests
{
    private const string AllowOriginHeader = "Access-Control-Allow-Origin";

    [Fact]
    public async Task Preflight_FromConfiguredOrigin_IsAllowed()
    {
        using var response = await SendPreflightAsync(ApiFactory.FrontendOrigin);

        Assert.True(response.Headers.TryGetValues(AllowOriginHeader, out var values));
        Assert.Equal(ApiFactory.FrontendOrigin, Assert.Single(values));
    }

    [Fact]
    public async Task Preflight_FromAnotherOrigin_IsRejected()
    {
        using var response = await SendPreflightAsync("https://other.protocolo.invalid");

        Assert.False(response.Headers.Contains(AllowOriginHeader));
    }

    private static async Task<HttpResponseMessage> SendPreflightAsync(string origin)
    {
        await using var factory = new ApiFactory("Production", mockEnabled: false);
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/access/me");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");

        return await client.SendAsync(request);
    }
}
