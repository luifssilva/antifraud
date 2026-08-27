using AntiFraud.Application.Fraud;
using AntiFraud.Application.Transactions;
using AntiFraud.Domain.Fraud;
using AntiFraud.Domain.Fraud.Rules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AntiFraud.Application;

public static class DependencyInjection
{
    /// <summary>Registra os casos de uso, o serviço de análise e as regras antifraude.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IFraudAnalysisService, FraudAnalysisService>();

        // A ordem de registro define a ordem de avaliação e dos motivos retornados.
        services.AddScoped<IFraudRule, HighAmountRule>();
        services.AddScoped<IFraudRule, VelocityRule>();
        services.AddScoped<IFraudRule, NewDeviceRule>();
        services.AddScoped<IFraudRule, SuspiciousIpRule>();
        services.AddScoped<IFraudRule, UnusualAmountRule>();

        services.AddScoped<CreateTransactionHandler>();
        services.AddScoped<GetTransactionHandler>();
        services.AddScoped<AnalyzeTransactionHandler>();
        services.AddScoped<GetCustomerTransactionsHandler>();

        return services;
    }
}
