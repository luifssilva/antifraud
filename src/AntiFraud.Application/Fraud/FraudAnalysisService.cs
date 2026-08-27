using AntiFraud.Application.Abstractions;
using AntiFraud.Domain.Entities;
using AntiFraud.Domain.Fraud;
using AntiFraud.Domain.Fraud.Rules;
using Microsoft.Extensions.Logging;

namespace AntiFraud.Application.Fraud;

/// <summary>
/// Monta o <see cref="FraudEvaluationContext"/> a partir do histórico do cliente,
/// executa todas as regras registradas, soma o risco (limitado a 100) e resolve o status.
/// </summary>
public sealed class FraudAnalysisService : IFraudAnalysisService
{
    private readonly IReadOnlyList<IFraudRule> _rules;
    private readonly ITransactionRepository _transactions;
    private readonly IBlockedIpRepository _blockedIps;
    private readonly ILogger<FraudAnalysisService> _logger;

    public FraudAnalysisService(
        IEnumerable<IFraudRule> rules,
        ITransactionRepository transactions,
        IBlockedIpRepository blockedIps,
        ILogger<FraudAnalysisService> logger)
    {
        _rules = rules.ToArray();
        _transactions = transactions;
        _blockedIps = blockedIps;
        _logger = logger;
    }

    public async Task<FraudAnalysisResult> AnalyzeAsync(Transaction transaction, CancellationToken cancellationToken)
    {
        var context = await BuildContextAsync(transaction, cancellationToken);

        var reasons = new List<string>();
        var rawScore = 0;

        foreach (var rule in _rules)
        {
            var result = rule.Evaluate(transaction, context);
            if (!result.IsRisk)
            {
                continue;
            }

            rawScore += result.Score;
            if (result.Reason is not null)
            {
                reasons.Add(result.Reason);
            }
        }

        var riskScore = RiskScorePolicy.Clamp(rawScore);
        var status = RiskScorePolicy.Resolve(riskScore);

        _logger.LogInformation(
            "Fraud analysis completed. TransactionId={TransactionId} CustomerId={CustomerId} RiskScore={RiskScore} Status={Status} Rules={Rules}",
            transaction.Id, transaction.CustomerId, riskScore, status, reasons);

        return new FraudAnalysisResult(transaction.Id, riskScore, status, reasons);
    }

    private async Task<FraudEvaluationContext> BuildContextAsync(Transaction transaction, CancellationToken cancellationToken)
    {
        var windowStart = transaction.CreatedAt - VelocityRule.Window;

        var recentCount = await _transactions.CountByCustomerSinceAsync(transaction.CustomerId, windowStart, cancellationToken);
        var isKnownDevice = await _transactions.HasUsedDeviceAsync(transaction.CustomerId, transaction.DeviceId, cancellationToken);
        var averageAmount = await _transactions.AverageAmountByCustomerAsync(transaction.CustomerId, cancellationToken);
        var isBlockedIp = await _blockedIps.IsBlockedAsync(transaction.IpAddress, cancellationToken);

        return new FraudEvaluationContext
        {
            RecentTransactionCount = recentCount,
            IsKnownDevice = isKnownDevice,
            IsBlockedIp = isBlockedIp,
            CustomerAverageAmount = averageAmount
        };
    }
}
