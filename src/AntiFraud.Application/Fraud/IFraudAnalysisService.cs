using AntiFraud.Domain.Entities;

namespace AntiFraud.Application.Fraud;

/// <summary>Orquestra a execução das regras antifraude sobre uma transação.</summary>
public interface IFraudAnalysisService
{
    Task<FraudAnalysisResult> AnalyzeAsync(Transaction transaction, CancellationToken cancellationToken);
}
