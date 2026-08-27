using System.ComponentModel.DataAnnotations;

namespace AntiFraud.Application.Transactions.Contracts;

/// <summary>Dados de entrada para criar uma transação. Contém apenas validação de forma.</summary>
public sealed record CreateTransactionRequest
{
    [Required]
    public Guid CustomerId { get; init; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; init; }

    [Required]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Currency must be an ISO 4217 code.")]
    public string Currency { get; init; } = string.Empty;

    [Required]
    public string IpAddress { get; init; } = string.Empty;

    [Required]
    public string DeviceId { get; init; } = string.Empty;
}
