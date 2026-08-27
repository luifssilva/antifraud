using AntiFraud.Application.Abstractions;
using AntiFraud.Application.Fraud;
using AntiFraud.Application.Transactions.Contracts;
using AntiFraud.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AntiFraud.Application.Transactions;

/// <summary>
/// Cria uma transação, dispara a análise antifraude e persiste o resultado.
/// Respeita idempotência: a mesma <c>Idempotency-Key</c> nunca cria duas transações.
/// </summary>
public sealed class CreateTransactionHandler
{
    private readonly ITransactionRepository _transactions;
    private readonly ICustomerRepository _customers;
    private readonly IFraudAnalysisService _analysis;
    private readonly TimeProvider _clock;
    private readonly ILogger<CreateTransactionHandler> _logger;

    public CreateTransactionHandler(
        ITransactionRepository transactions,
        ICustomerRepository customers,
        IFraudAnalysisService analysis,
        TimeProvider clock,
        ILogger<CreateTransactionHandler> logger)
    {
        _transactions = transactions;
        _customers = customers;
        _analysis = analysis;
        _clock = clock;
        _logger = logger;
    }

    public async Task<TransactionResponse> HandleAsync(
        CreateTransactionRequest request,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var existing = await _transactions.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
            if (existing is not null)
            {
                _logger.LogInformation(
                    "Idempotent replay ignored. IdempotencyKey={IdempotencyKey} TransactionId={TransactionId}",
                    idempotencyKey, existing.Id);
                return TransactionResponse.From(existing);
            }
        }

        if (!await _customers.ExistsAsync(request.CustomerId, cancellationToken))
        {
            await _customers.AddAsync(Customer.Create(request.CustomerId, _clock.GetUtcNow().UtcDateTime), cancellationToken);
        }

        var transaction = Transaction.Create(
            request.CustomerId,
            request.Amount,
            request.Currency,
            request.IpAddress,
            request.DeviceId,
            _clock.GetUtcNow().UtcDateTime,
            idempotencyKey);

        // Analisa antes de persistir para que as consultas de histórico não
        // enxerguem a própria transação em análise.
        var result = await _analysis.AnalyzeAsync(transaction, cancellationToken);
        transaction.ApplyAnalysis(result.RiskScore, result.Status);

        await _transactions.AddAsync(transaction, cancellationToken);
        await _transactions.SaveChangesAsync(cancellationToken);

        return TransactionResponse.From(transaction, result.Reasons);
    }
}
