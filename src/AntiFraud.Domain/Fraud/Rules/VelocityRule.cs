using AntiFraud.Domain.Entities;

namespace AntiFraud.Domain.Fraud.Rules;

/// <summary>Regra 2 — muitas transações recentes: mais de 5 em 10 minutos soma 25 pontos.</summary>
public sealed class VelocityRule : IFraudRule
{
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(10);
    public const int MaxTransactionsInWindow = 5;
    public const int Points = 25;

    public string Code => "velocity";

    public FraudRuleResult Evaluate(Transaction transaction, FraudEvaluationContext context)
    {
        return context.RecentTransactionCount > MaxTransactionsInWindow
            ? FraudRuleResult.Risk(Points, "Too many recent transactions")
            : FraudRuleResult.NoRisk();
    }
}
