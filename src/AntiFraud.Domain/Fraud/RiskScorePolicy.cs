using AntiFraud.Domain.Enums;

namespace AntiFraud.Domain.Fraud;

/// <summary>
/// Converte um <c>RiskScore</c> em <see cref="TransactionStatus"/>.
/// Faixas atuais (fixas no código; previstas para virarem configuração):
/// <code>
/// 0  - 29  -> Approved
/// 30 - 69  -> Review
/// 70 - 100 -> Rejected
/// </code>
/// </summary>
public static class RiskScorePolicy
{
    public const int MinScore = 0;
    public const int MaxScore = 100;
    public const int ApprovedUpperBound = 29;
    public const int ReviewUpperBound = 69;

    /// <summary>Garante que a soma das regras permaneça no intervalo válido.</summary>
    public static int Clamp(int score) => Math.Clamp(score, MinScore, MaxScore);

    public static TransactionStatus Resolve(int riskScore)
    {
        var score = Clamp(riskScore);

        return score switch
        {
            <= ApprovedUpperBound => TransactionStatus.Approved,
            <= ReviewUpperBound => TransactionStatus.Review,
            _ => TransactionStatus.Rejected
        };
    }
}
