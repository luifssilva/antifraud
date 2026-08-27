using AntiFraud.Application.Fraud;
using AntiFraud.Domain.Enums;
using AntiFraud.Domain.Fraud;
using AntiFraud.Domain.Fraud.Rules;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace AntiFraud.UnitTests.Fraud;

public class FraudAnalysisServiceTests
{
    private readonly FakeTransactionRepository _transactions = new();
    private readonly FakeBlockedIpRepository _blockedIps = new();

    private FraudAnalysisService CreateService()
    {
        IFraudRule[] rules =
        {
            new HighAmountRule(),
            new VelocityRule(),
            new NewDeviceRule(),
            new SuspiciousIpRule(),
            new UnusualAmountRule()
        };

        return new FraudAnalysisService(rules, _transactions, _blockedIps, NullLogger<FraudAnalysisService>.Instance);
    }

    [Fact]
    public async Task Transaction_without_risk_signals_is_approved_with_zero_score()
    {
        _transactions.KnownDevice = true;

        var result = await CreateService().AnalyzeAsync(TestData.Transaction(amount: 100m), CancellationToken.None);

        result.RiskScore.Should().Be(0);
        result.Status.Should().Be(TransactionStatus.Approved);
        result.Reasons.Should().BeEmpty();
    }

    [Fact]
    public async Task Score_between_30_and_69_is_sent_to_review()
    {
        // Valor elevado (+30) + novo dispositivo (+15) = 45
        _transactions.KnownDevice = false;

        var result = await CreateService().AnalyzeAsync(TestData.Transaction(amount: 6_000m), CancellationToken.None);

        result.RiskScore.Should().Be(45);
        result.Status.Should().Be(TransactionStatus.Review);
        result.Reasons.Should().BeEquivalentTo("High transaction amount", "New device");
    }

    [Fact]
    public async Task High_score_is_rejected()
    {
        // Valor elevado (+30) + novo dispositivo (+15) + IP bloqueado (+50) = 95
        _transactions.KnownDevice = false;
        _blockedIps.Blocked = true;

        var result = await CreateService().AnalyzeAsync(TestData.Transaction(amount: 6_000m), CancellationToken.None);

        result.RiskScore.Should().Be(95);
        result.Status.Should().Be(TransactionStatus.Rejected);
    }

    [Fact]
    public async Task Score_is_capped_at_100()
    {
        // 30 + 25 + 15 + 50 + 20 = 140 -> limitado a 100
        _transactions.KnownDevice = false;
        _transactions.RecentCount = 6;
        _transactions.Average = 100m;
        _blockedIps.Blocked = true;

        var result = await CreateService().AnalyzeAsync(TestData.Transaction(amount: 6_000m), CancellationToken.None);

        result.RiskScore.Should().Be(100);
        result.Status.Should().Be(TransactionStatus.Rejected);
        result.Reasons.Should().HaveCount(5);
    }
}
