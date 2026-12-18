using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Protocolo.Api.Compartilhado.Autenticacao;

public static class AutenticacaoExtensions
{
    private const string ChaveSimuladaAtiva = "Autenticacao:Simulada:Ativo";

    /// <summary>
    /// Registra JWT Bearer (Authority/Audience da configuração). Em Development, e somente
    /// nele, o handler simulado substitui o JWT quando ativado por configuração.
    /// </summary>
    public static IServiceCollection AddAutenticacaoApi(
        this IServiceCollection services,
        IConfiguration configuracao,
        IHostEnvironment ambiente)
    {
        var simuladaAtiva = ambiente.IsDevelopment() && configuracao.GetValue<bool>(ChaveSimuladaAtiva);

        if (simuladaAtiva)
        {
            services.AddAuthentication(UsuarioSimuladoHandler.Esquema)
                .AddScheme<UsuarioSimuladoOptions, UsuarioSimuladoHandler>(
                    UsuarioSimuladoHandler.Esquema,
                    opcoes => configuracao.GetSection("Autenticacao:Simulada:Usuario").Bind(opcoes));
        }
        else
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opcoes =>
                {
                    opcoes.Authority = configuracao["Autenticacao:Authority"];
                    opcoes.Audience = configuracao["Autenticacao:Audience"];
                    opcoes.MapInboundClaims = false;
                    opcoes.TokenValidationParameters.NameClaimType = ClaimsUsuario.Nome;
                    opcoes.TokenValidationParameters.RoleClaimType = ClaimsUsuario.Perfil;
                });
        }

        services.AddAuthorization();
        return services;
    }
}
