using System.Reflection;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

using CloudAccounting.Api.Extensions;
using CloudAccounting.Api.Middleware;
using CloudAccounting.Common.Application;
using CloudAccounting.Common.Infrastructure;
using CloudAccounting.Common.Infrastructure.Configuration;
using CloudAccounting.Common.Presentation.Endpoints;
using CloudAccounting.Api.OpenTelemetry;
using CloudAccounting.Modules.GL.Infrastructure;
using CloudAccounting.Modules.Users.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();

Assembly[] moduleApplicationAssemblies =
[
    CloudAccounting.Modules.Users.Application.AssemblyReference.Assembly,
    CloudAccounting.Modules.GL.Application.AssemblyReference.Assembly
];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");
string redisConnectionString = builder.Configuration.GetConnectionStringOrThrow("Cache");

// Call to CloudAccounting.Common.Infrastructure.InfrastructureConfiguration.AddInfrastructure
builder.Services.AddInfrastructure(
    DiagnosticsConfig.ServiceName,
    [
        GlModule.ConfigureConsumers
    ],
    databaseConnectionString,
    redisConnectionString);

// Call to CloudAccounting.Api.Extensions.ConfigurationExtensions.AddModuleConfiguration
builder.Configuration.AddModuleConfiguration(["users", "gl"]);

Uri keyCloakHealthUrl = builder.Configuration.GetKeyCloakHealthUrl();

builder.Services.AddHealthChecks()
    .AddNpgSql(databaseConnectionString)
    .AddRedis(redisConnectionString)
    .AddKeyCloak(keyCloakHealthUrl);

builder.Services.AddGlModule(builder.Configuration);
builder.Services.AddUsersModule(builder.Configuration);

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.ApplyMigrations();
}

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseHttpsRedirection();

app.UseLogContextTraceLogging();

app.UseSerilogRequestLogging();

app.UseExceptionHandler();

app.UseAuthentication();

app.UseAuthorization();

app.MapEndpoints();

app.MapGet("/", () => Results.LocalRedirect("~/swagger"))
    .AllowAnonymous();

await app.RunAsync();

public partial class Program;


