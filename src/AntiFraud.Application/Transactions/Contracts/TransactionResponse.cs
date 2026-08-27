using AntiFraud.Domain.Entities;

namespace AntiFraud.Application.Transactions.Contracts;

/// <summary>Representação de saída de uma transação e do resultado da sua análise.</summary>
public sealed record TransactionResponse(
    Guid TransactionId,
    string Status,
    int RiskScore,
    IReadOnlyList<string> Reasons)
{
    /// <summary>
    /// <paramref name="reasons"/> só é conhecido logo após uma análise; em consultas
    /// posteriores a lista vem vazia (os motivos não são persistidos nesta versão).
    /// </summary>
    public static TransactionResponse From(Transaction transaction, IReadOnlyList<string>? reasons = null) =>
        new(transaction.Id, transaction.Status.ToString(), transaction.RiskScore, reasons ?? Array.Empty<string>());
}
