using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Protocolo.Api.Shared.Authentication;

/// <summary>Authenticates every request as a fixed user. Development only.</summary>
public sealed class MockAuthenticationHandler(
    IOptionsMonitor<MockAuthenticationOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<MockAuthenticationOptions>(options, logger, encoder)
{
    public const string SchemeName = "Mock";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identity = new ClaimsIdentity(SchemeName, ClaimNames.Name, ClaimNames.Role);
        AddClaim(identity, ClaimNames.Name, Options.Name);
        AddClaim(identity, ClaimNames.Email, Options.Email);
        AddClaim(identity, ClaimNames.Role, Options.Role);

        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    private static void AddClaim(ClaimsIdentity identity, string type, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            identity.AddClaim(new Claim(type, value));
        }
    }
}
