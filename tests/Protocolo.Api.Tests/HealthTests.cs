using System.Net;

namespace Protocolo.Api.Tests;

public sealed class HealthTests
{
    [Fact]
    public async Task Health_WithoutAuthentication_ReturnsOk()
    {
        await using var factory = new ApiFactory("Production", mockEnabled: false);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task Swagger_IsOnlyAvailableInDevelopment(string environment, HttpStatusCode expected)
    {
        await using var factory = new ApiFactory(environment, mockEnabled: false);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(expected, response.StatusCode);
    }
}
