using AntiFraud.Domain.Enums;
using AntiFraud.Domain.Exceptions;

namespace AntiFraud.Domain.Entities;

/// <summary>Transação financeira analisada pelo sistema antifraude.</summary>
public class Transaction
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public string IpAddress { get; private set; } = null!;
    public string DeviceId { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public TransactionStatus Status { get; private set; }
    public int RiskScore { get; private set; }

    /// <summary>Chave de idempotência da requisição que criou a transação (opcional).</summary>
    public string? IdempotencyKey { get; private set; }

    private Transaction() { }

    /// <summary>Cria uma transação <see cref="TransactionStatus.Pending"/>, validando as invariantes.</summary>
    public static Transaction Create(
        Guid customerId,
        decimal amount,
        string currency,
        string ipAddress,
        string deviceId,
        DateTime createdAt,
        string? idempotencyKey = null)
    {
        if (customerId == Guid.Empty)
        {
            throw new InvalidTransactionException("CustomerId é obrigatório.");
        }

        if (amount <= 0)
        {
            throw new InvalidTransactionException("O valor da transação deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new InvalidTransactionException("A moeda é obrigatória.");
        }

        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new InvalidTransactionException("O endereço IP é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(deviceId))
        {
            throw new InvalidTransactionException("O DeviceId é obrigatório.");
        }

        return new Transaction
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Amount = amount,
            Currency = currency.Trim().ToUpperInvariant(),
            IpAddress = ipAddress.Trim(),
            DeviceId = deviceId.Trim(),
            CreatedAt = createdAt,
            Status = TransactionStatus.Pending,
            RiskScore = 0,
            IdempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim()
        };
    }

    /// <summary>Aplica o resultado da análise antifraude à transação.</summary>
    public void ApplyAnalysis(int riskScore, TransactionStatus status)
    {
        RiskScore = riskScore;
        Status = status;
    }
}
