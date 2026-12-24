using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Protocolo.Api.Shared.Authentication;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddProtocoloAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        // The environment check comes first: the mock must never exist outside Development.
        var useMock = environment.IsDevelopment()
            && configuration.GetValue<bool>("Authentication:Mock:Enabled");

        var authentication = services.AddAuthentication(
            useMock ? MockAuthenticationHandler.SchemeName : JwtBearerDefaults.AuthenticationScheme);

        authentication.AddJwtBearer(options =>
        {
            options.Authority = configuration["Authentication:Authority"];
            options.Audience = configuration["Authentication:Audience"];
            options.MapInboundClaims = false;
            options.TokenValidationParameters.NameClaimType = ClaimNames.Name;
            options.TokenValidationParameters.RoleClaimType = ClaimNames.Role;
        });

        if (useMock)
        {
            authentication.AddScheme<MockAuthenticationOptions, MockAuthenticationHandler>(
                MockAuthenticationHandler.SchemeName,
                options => configuration.GetSection("Authentication:Mock:User").Bind(options));
        }

        services.AddAuthorization();

        return services;
    }
}
