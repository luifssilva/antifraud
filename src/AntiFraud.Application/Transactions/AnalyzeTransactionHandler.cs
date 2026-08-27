using AntiFraud.Application.Abstractions;
using AntiFraud.Application.Fraud;
using AntiFraud.Application.Transactions.Contracts;

namespace AntiFraud.Application.Transactions;

/// <summary>Reexecuta a análise antifraude de uma transação já existente e persiste o novo resultado.</summary>
public sealed class AnalyzeTransactionHandler
{
    private readonly ITransactionRepository _transactions;
    private readonly IFraudAnalysisService _analysis;

    public AnalyzeTransactionHandler(ITransactionRepository transactions, IFraudAnalysisService analysis)
    {
        _transactions = transactions;
        _analysis = analysis;
    }

    public async Task<TransactionResponse> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var transaction = await _transactions.GetByIdAsync(id, cancellationToken)
                          ?? throw new TransactionNotFoundException(id);

        var result = await _analysis.AnalyzeAsync(transaction, cancellationToken);
        transaction.ApplyAnalysis(result.RiskScore, result.Status);

        await _transactions.SaveChangesAsync(cancellationToken);

        return TransactionResponse.From(transaction, result.Reasons);
    }
}
