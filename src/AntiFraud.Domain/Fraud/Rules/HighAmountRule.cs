using AntiFraud.Domain.Entities;

namespace AntiFraud.Domain.Fraud.Rules;

/// <summary>Regra 1 — valor elevado: acima de <see cref="AmountThreshold"/> soma 30 pontos.</summary>
public sealed class HighAmountRule : IFraudRule
{
    public const decimal AmountThreshold = 5_000m;
    public const int Points = 30;

    public string Code => "high-amount";

    public FraudRuleResult Evaluate(Transaction transaction, FraudEvaluationContext context)
    {
        return transaction.Amount > AmountThreshold
            ? FraudRuleResult.Risk(Points, "High transaction amount")
            : FraudRuleResult.NoRisk();
    }
}
