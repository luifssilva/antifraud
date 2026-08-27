using AntiFraud.Domain.Entities;

namespace AntiFraud.Domain.Fraud.Rules;

/// <summary>Regra 4 — IP suspeito: IP presente na lista de bloqueados soma 50 pontos.</summary>
public sealed class SuspiciousIpRule : IFraudRule
{
    public const int Points = 50;

    public string Code => "suspicious-ip";

    public FraudRuleResult Evaluate(Transaction transaction, FraudEvaluationContext context)
    {
        return context.IsBlockedIp
            ? FraudRuleResult.Risk(Points, "Suspicious IP address")
            : FraudRuleResult.NoRisk();
    }
}
