using AntiFraud.Domain.Enums;

namespace AntiFraud.Application.Fraud;

/// <summary>Resultado consolidado da análise antifraude de uma transação.</summary>
public sealed record FraudAnalysisResult(
    Guid TransactionId,
    int RiskScore,
    TransactionStatus Status,
    IReadOnlyList<string> Reasons);
