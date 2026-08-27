using AntiFraud.Domain.Fraud.Rules;
using FluentAssertions;

namespace AntiFraud.UnitTests.Fraud.Rules;

public class HighAmountRuleTests
{
    private readonly HighAmountRule _rule = new();

    [Fact]
    public void Normal_amount_does_not_add_risk()
    {
        var result = _rule.Evaluate(TestData.Transaction(amount: 100m), TestData.Context());

        result.IsRisk.Should().BeFalse();
        result.Score.Should().Be(0);
    }

    [Fact]
    public void Amount_above_threshold_adds_30_points()
    {
        var result = _rule.Evaluate(TestData.Transaction(amount: 6_000m), TestData.Context());

        result.IsRisk.Should().BeTrue();
        result.Score.Should().Be(30);
        result.Reason.Should().Be("High transaction amount");
    }

    [Fact]
    public void Amount_exactly_at_threshold_does_not_add_risk()
    {
        var result = _rule.Evaluate(TestData.Transaction(amount: HighAmountRule.AmountThreshold), TestData.Context());

        result.IsRisk.Should().BeFalse();
    }
}
