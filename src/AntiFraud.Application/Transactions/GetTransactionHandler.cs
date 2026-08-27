using AntiFraud.Application.Abstractions;
using AntiFraud.Application.Transactions.Contracts;

namespace AntiFraud.Application.Transactions;

/// <summary>Consulta uma transação pelo identificador.</summary>
public sealed class GetTransactionHandler
{
    private readonly ITransactionRepository _transactions;

    public GetTransactionHandler(ITransactionRepository transactions) => _transactions = transactions;

    public async Task<TransactionResponse> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var transaction = await _transactions.GetByIdAsync(id, cancellationToken)
                          ?? throw new TransactionNotFoundException(id);

        return TransactionResponse.From(transaction);
    }
}
