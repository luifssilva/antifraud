using AntiFraud.Domain.Entities;

namespace AntiFraud.Domain.Fraud.Rules;

/// <summary>
/// Regra 5 — fora do comportamento esperado: valor muito acima da média histórica
/// do cliente soma 20 pontos. Usa média simples; sem modelos estatísticos.
/// </summary>
public sealed class UnusualAmountRule : IFraudRule
{
    /// <summary>Quantas vezes acima da média já é considerado anômalo.</summary>
    public const decimal DeviationFactor = 3m;
    public const int Points = 20;

    public string Code => "unusual-amount";

    public FraudRuleResult Evaluate(Transaction transaction, FraudEvaluationContext context)
    {
        if (context.CustomerAverageAmount <= 0)
        {
            return FraudRuleResult.NoRisk();
        }

        return transaction.Amount > context.CustomerAverageAmount * DeviationFactor
            ? FraudRuleResult.Risk(Points, "Transaction amount far above customer average")
            : FraudRuleResult.NoRisk();
    }
}
