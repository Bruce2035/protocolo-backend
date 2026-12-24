using Protocolo.Api.Modules.Access;
using Protocolo.Api.Modules.Catalog;
using Protocolo.Api.Modules.DeadlinesNotifications;
using Protocolo.Api.Modules.Files;
using Protocolo.Api.Modules.Reports;
using Protocolo.Api.Modules.Requests;
using Protocolo.Api.Modules.Review;
using Protocolo.Api.Modules.Workflow;
using Protocolo.Api.Shared;
using Protocolo.Api.Shared.Authentication;
using Protocolo.Api.Shared.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var frontendOrigin = builder.Configuration["Cors:FrontendOrigin"];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
{
    if (!string.IsNullOrWhiteSpace(frontendOrigin))
    {
        policy.WithOrigins(frontendOrigin).AllowAnyHeader().AllowAnyMethod();
    }
}));

builder.Services.AddProtocoloAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddPersistence(builder.Configuration);

builder.Services
    .AddAccessModule()
    .AddCatalogModule()
    .AddRequestsModule()
    .AddFilesModule()
    .AddWorkflowModule()
    .AddDeadlinesNotificationsModule()
    .AddReportsModule()
    .AddReviewModule();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health").AllowAnonymous();

app.MapAccessModule();
app.MapCatalogModule();
app.MapRequestsModule();
app.MapFilesModule();
app.MapWorkflowModule();
app.MapDeadlinesNotificationsModule();
app.MapReportsModule();
app.MapReviewModule();

await app.RunAsync();
