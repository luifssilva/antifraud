using AntiFraud.Application.Abstractions;
using AntiFraud.Infrastructure.Persistence;
using AntiFraud.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AntiFraud.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "SqlServer";

    /// <summary>Registra o <see cref="AntiFraudDbContext"/> (SQL Server) e os repositórios.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' was not configured.");

        services.AddDbContext<AntiFraudDbContext>(options => options.UseSqlServer(connectionString));

        return services.AddRepositories();
    }

    /// <summary>Registra apenas os repositórios (o <see cref="AntiFraudDbContext"/> é configurado à parte, ex.: nos testes).</summary>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IBlockedIpRepository, BlockedIpRepository>();

        return services;
    }
}
