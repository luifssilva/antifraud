using AntiFraud.Application.Abstractions;
using AntiFraud.Application.Transactions.Contracts;

namespace AntiFraud.Application.Transactions;

/// <summary>Lista o histórico de transações de um cliente.</summary>
public sealed class GetCustomerTransactionsHandler
{
    private readonly ITransactionRepository _transactions;

    public GetCustomerTransactionsHandler(ITransactionRepository transactions) => _transactions = transactions;

    public async Task<IReadOnlyList<TransactionResponse>> HandleAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var transactions = await _transactions.GetByCustomerAsync(customerId, cancellationToken);

        return transactions.Select(t => TransactionResponse.From(t)).ToArray();
    }
}
