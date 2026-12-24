using Microsoft.AspNetCore.Authentication;

namespace Protocolo.Api.Shared.Authentication;

public sealed class MockAuthenticationOptions : AuthenticationSchemeOptions
{
    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Role { get; set; }
}
