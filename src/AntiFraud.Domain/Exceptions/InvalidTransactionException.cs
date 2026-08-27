namespace AntiFraud.Domain.Exceptions;

/// <summary>A transação viola uma invariante de domínio (valor, moeda, identificadores).</summary>
public sealed class InvalidTransactionException : DomainException
{
    public InvalidTransactionException(string message) : base(message) { }
}
