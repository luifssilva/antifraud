using AntiFraud.Domain.Fraud.Rules;
using FluentAssertions;

namespace AntiFraud.UnitTests.Fraud.Rules;

public class VelocityRuleTests
{
    private readonly VelocityRule _rule = new();

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void Within_allowed_frequency_does_not_add_risk(int recentCount)
    {
        var result = _rule.Evaluate(TestData.Transaction(), TestData.Context(recentTransactionCount: recentCount));

        result.IsRisk.Should().BeFalse();
    }

    [Fact]
    public void More_than_five_recent_transactions_adds_25_points()
    {
        var result = _rule.Evaluate(TestData.Transaction(), TestData.Context(recentTransactionCount: 6));

        result.IsRisk.Should().BeTrue();
        result.Score.Should().Be(25);
        result.Reason.Should().Be("Too many recent transactions");
    }
}
