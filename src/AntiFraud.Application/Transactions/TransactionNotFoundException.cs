namespace AntiFraud.Application.Transactions;

/// <summary>Transação inexistente. Traduzido para HTTP 404 pelo middleware da API.</summary>
public sealed class TransactionNotFoundException : Exception
{
    public TransactionNotFoundException(Guid transactionId)
        : base($"Transaction '{transactionId}' was not found.")
    {
    }
}
