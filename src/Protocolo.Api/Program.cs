using Protocolo.Api.Compartilhado;
using Protocolo.Api.Compartilhado.Autenticacao;
using Protocolo.Api.Modulos.Acesso;
using Protocolo.Api.Modulos.Arquivos;
using Protocolo.Api.Modulos.Cadastros;
using Protocolo.Api.Modulos.Fluxo;
using Protocolo.Api.Modulos.PrazosNotificacoes;
using Protocolo.Api.Modulos.Relatorios;
using Protocolo.Api.Modulos.Revisao;
using Protocolo.Api.Modulos.Solicitacoes;

const string PoliticaCorsFront = "Front";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorExcecoesGlobal>();
builder.Services.AddHealthChecks();
builder.Services.AddAutenticacaoApi(builder.Configuration, builder.Environment);

var origemFront = builder.Configuration["Cors:OrigemFront"];
builder.Services.AddCors(opcoes => opcoes.AddPolicy(PoliticaCorsFront, politica =>
{
    if (!string.IsNullOrWhiteSpace(origemFront))
    {
        politica.WithOrigins(origemFront).AllowAnyHeader().AllowAnyMethod();
    }
}));

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
}

builder.Services
    .AddModuloAcesso()
    .AddModuloCadastros()
    .AddModuloSolicitacoes()
    .AddModuloArquivos()
    .AddModuloFluxo()
    .AddModuloPrazosNotificacoes()
    .AddModuloRelatorios()
    .AddModuloRevisao();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(PoliticaCorsFront);
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();

app.MapModuloAcesso()
    .MapModuloCadastros()
    .MapModuloSolicitacoes()
    .MapModuloArquivos()
    .MapModuloFluxo()
    .MapModuloPrazosNotificacoes()
    .MapModuloRelatorios()
    .MapModuloRevisao();

app.Run();

public partial class Program;
