using AntiFraud.Domain.Enums;
using AntiFraud.Domain.Fraud;
using FluentAssertions;

namespace AntiFraud.UnitTests.Domain;

public class RiskScorePolicyTests
{
    [Theory]
    [InlineData(0, TransactionStatus.Approved)]
    [InlineData(29, TransactionStatus.Approved)]
    [InlineData(30, TransactionStatus.Review)]
    [InlineData(69, TransactionStatus.Review)]
    [InlineData(70, TransactionStatus.Rejected)]
    [InlineData(100, TransactionStatus.Rejected)]
    public void Resolve_maps_score_to_status(int score, TransactionStatus expected)
    {
        RiskScorePolicy.Resolve(score).Should().Be(expected);
    }

    [Theory]
    [InlineData(-10, 0)]
    [InlineData(140, 100)]
    [InlineData(55, 55)]
    public void Clamp_keeps_score_within_bounds(int raw, int expected)
    {
        RiskScorePolicy.Clamp(raw).Should().Be(expected);
    }
}
