using AntiFraud.Domain.Entities;

namespace AntiFraud.Domain.Fraud.Rules;

/// <summary>Regra 3 — novo dispositivo: dispositivo nunca usado pelo cliente soma 15 pontos.</summary>
public sealed class NewDeviceRule : IFraudRule
{
    public const int Points = 15;

    public string Code => "new-device";

    public FraudRuleResult Evaluate(Transaction transaction, FraudEvaluationContext context)
    {
        return context.IsKnownDevice
            ? FraudRuleResult.NoRisk()
            : FraudRuleResult.Risk(Points, "New device");
    }
}
