using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Protocolo.Api.Tests;

public sealed class ApiFactory(string environment, bool mockEnabled) : WebApplicationFactory<Program>
{
    public const string Authority = "https://sso.protocolo.invalid";
    public const string Audience = "protocolo-api";
    public const string FrontendOrigin = "https://frontend.protocolo.invalid";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Every setting the tests depend on is fixed here, so local user-secrets
        // and environment variables do not change the outcome.
        builder.UseEnvironment(environment);
        builder.UseSetting("Authentication:Authority", Authority);
        builder.UseSetting("Authentication:Audience", Audience);
        builder.UseSetting("Authentication:Mock:Enabled", mockEnabled.ToString());
        builder.UseSetting("Authentication:Mock:User:Name", "Test User");
        builder.UseSetting("Authentication:Mock:User:Email", "test.user@protocolo.invalid");
        builder.UseSetting("Authentication:Mock:User:Role", "Reviewer");
        builder.UseSetting("Cors:FrontendOrigin", FrontendOrigin);
    }
}
