using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Protocolo.Api.Modules.Access.Application;

namespace Protocolo.Api.Tests;

public sealed class CurrentUserTests
{
    private const string Path = "/api/access/me";

    [Fact]
    public async Task Me_WithoutAuthentication_ReturnsUnauthorized()
    {
        await using var factory = new ApiFactory("Development", mockEnabled: false);
        using var client = factory.CreateClient();

        var response = await client.GetAsync(Path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithMockUser_ReturnsTheConfiguredUser()
    {
        await using var factory = new ApiFactory("Development", mockEnabled: true);
        using var client = factory.CreateClient();

        var user = await client.GetFromJsonAsync<CurrentUser>(Path);

        Assert.Equal(new CurrentUser("Test User", "test.user@protocolo.invalid", "Reviewer"), user);
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("Staging")]
    public async Task Me_WithMockEnabledOutsideDevelopment_ReturnsUnauthorized(string environment)
    {
        await using var factory = new ApiFactory(environment, mockEnabled: true);
        using var client = factory.CreateClient();

        var response = await client.GetAsync(Path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithValidToken_ReturnsTheUserFromTheClaims()
    {
        using var rsa = RSA.Create(2048);
        var key = new RsaSecurityKey(rsa);
        await using var factory = new ApiFactory("Production", mockEnabled: false);
        using var client = CreateTokenClient(factory, key, new Dictionary<string, object>
        {
            ["name"] = "Token User",
            ["email"] = "token.user@protocolo.invalid",
            ["role"] = "Analyst",
        });

        var user = await client.GetFromJsonAsync<CurrentUser>(Path);

        Assert.Equal(new CurrentUser("Token User", "token.user@protocolo.invalid", "Analyst"), user);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("email")]
    [InlineData("role")]
    public async Task Me_WithMissingClaim_ReturnsUnauthorizedProblem(string missingClaim)
    {
        using var rsa = RSA.Create(2048);
        var key = new RsaSecurityKey(rsa);
        var claims = new Dictionary<string, object>
        {
            ["name"] = "Token User",
            ["email"] = "token.user@protocolo.invalid",
            ["role"] = "Analyst",
        };
        claims.Remove(missingClaim);
        await using var factory = new ApiFactory("Production", mockEnabled: false);
        using var client = CreateTokenClient(factory, key, claims);

        var response = await client.GetAsync(Path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Usuário não identificado", problem?.Title);
    }

    [Theory]
    [InlineData(TokenDefect.WrongIssuer)]
    [InlineData(TokenDefect.WrongAudience)]
    [InlineData(TokenDefect.Expired)]
    [InlineData(TokenDefect.WrongSigningKey)]
    public async Task Me_WithInvalidToken_ReturnsUnauthorized(TokenDefect defect)
    {
        using var rsa = RSA.Create(2048);
        using var otherRsa = RSA.Create(2048);
        await using var factory = new ApiFactory("Production", mockEnabled: false);
        using var client = CreateTokenClient(
            factory,
            new RsaSecurityKey(rsa),
            new Dictionary<string, object>
            {
                ["name"] = "Token User",
                ["email"] = "token.user@protocolo.invalid",
                ["role"] = "Analyst",
            },
            defect,
            new RsaSecurityKey(otherRsa));

        var response = await client.GetAsync(Path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    public enum TokenDefect
    {
        None,
        WrongIssuer,
        WrongAudience,
        Expired,
        WrongSigningKey,
    }

    // Signs a token with a local key, replacing the discovery call to the SSO.
    private static HttpClient CreateTokenClient(
        WebApplicationFactory<Program> factory,
        SecurityKey key,
        Dictionary<string, object> claims,
        TokenDefect defect = TokenDefect.None,
        SecurityKey? otherKey = null)
    {
        var client = factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    var configuration = new OpenIdConnectConfiguration { Issuer = ApiFactory.Authority };
                    configuration.SigningKeys.Add(key);
                    options.Configuration = configuration;
                    options.ConfigurationManager =
                        new Microsoft.IdentityModel.Protocols.StaticConfigurationManager<OpenIdConnectConfiguration>(
                            configuration);
                })))
            .CreateClient();

        // Expired well beyond the default clock skew of five minutes.
        var expires = DateTime.UtcNow.AddMinutes(defect == TokenDefect.Expired ? -30 : 5);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = defect == TokenDefect.WrongIssuer ? "https://other.protocolo.invalid" : ApiFactory.Authority,
            Audience = defect == TokenDefect.WrongAudience ? "other-api" : ApiFactory.Audience,
            Claims = claims,
            IssuedAt = expires.AddMinutes(-10),
            NotBefore = expires.AddMinutes(-10),
            Expires = expires,
            SigningCredentials = new SigningCredentials(
                defect == TokenDefect.WrongSigningKey ? otherKey : key,
                SecurityAlgorithms.RsaSha256),
        });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return client;
    }
}
