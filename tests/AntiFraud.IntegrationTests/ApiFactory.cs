using AntiFraud.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AntiFraud.IntegrationTests;

/// <summary>Sobe a API real trocando o SQL Server pelo provider InMemory do EF Core.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"anti-fraud-tests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                // Só para AddInfrastructure não falhar na validação; a connection não é usada.
                ["ConnectionStrings:SqlServer"] = "Server=(inmemory);Database=AntiFraud"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AntiFraudDbContext>>();
            services.RemoveAll<AntiFraudDbContext>();

            services.AddDbContext<AntiFraudDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }
}
