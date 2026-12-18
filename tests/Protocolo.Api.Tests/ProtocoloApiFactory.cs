using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Protocolo.Api.Tests;

public sealed class ProtocoloApiFactory(
    string ambiente = "Development",
    bool simuladaAtiva = false,
    Action<IServiceCollection>? configurarServicos = null) : WebApplicationFactory<Program>
{
    public const string OrigemFront = "http://front.exemplo.invalid";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(ambiente);
        builder.UseSetting("Autenticacao:Simulada:Ativo", simuladaAtiva.ToString());
        builder.UseSetting("Autenticacao:Simulada:Usuario:Nome", "Fulano de Teste");
        builder.UseSetting("Autenticacao:Simulada:Usuario:Email", "fulano@exemplo.invalid");
        builder.UseSetting("Autenticacao:Simulada:Usuario:Perfil", "Revisor");
        builder.UseSetting("Cors:OrigemFront", OrigemFront);

        if (configurarServicos is not null)
        {
            builder.ConfigureServices(configurarServicos);
        }
    }
}
