namespace AntiFraud.Domain.Enums;

/// <summary>Resultado da análise antifraude de uma transação.</summary>
public enum TransactionStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Review = 3
}
