namespace AntiFraud.Domain.Fraud;

/// <summary>Contribuição de uma única regra antifraude para o <c>RiskScore</c>.</summary>
public sealed record FraudRuleResult
{
    public bool IsRisk { get; }
    public int Score { get; }
    public string? Reason { get; }

    private FraudRuleResult(bool isRisk, int score, string? reason)
    {
        IsRisk = isRisk;
        Score = score;
        Reason = reason;
    }

    /// <summary>A regra identificou risco e soma <paramref name="score"/> pontos.</summary>
    public static FraudRuleResult Risk(int score, string reason)
    {
        if (score <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(score), "Uma regra de risco deve somar pontos positivos.");
        }

        return new FraudRuleResult(true, score, reason);
    }

    /// <summary>A regra não se aplica a esta transação.</summary>
    public static FraudRuleResult NoRisk() => new(false, 0, null);
}
