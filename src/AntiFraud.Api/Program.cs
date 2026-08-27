using System.Reflection;
using AntiFraud.Api.Middleware;
using AntiFraud.Application;
using AntiFraud.Infrastructure;
using AntiFraud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AntiFraud API",
        Version = "v1",
        Description = "Análise de risco de transações financeiras (projeto educacional)."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Aplica migrations apenas em desenvolvimento. Em produção rode 'dotnet ef database update'
    // (ou o pipeline de deploy) explicitamente.
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AntiFraudDbContext>().Database.MigrateAsync();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

/// <summary>Exposto para permitir testes de integração via <c>WebApplicationFactory</c>.</summary>
public partial class Program;
