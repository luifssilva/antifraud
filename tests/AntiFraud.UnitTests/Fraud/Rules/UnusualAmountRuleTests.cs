using AntiFraud.Domain.Fraud.Rules;
using FluentAssertions;

namespace AntiFraud.UnitTests.Fraud.Rules;

public class UnusualAmountRuleTests
{
    private readonly UnusualAmountRule _rule = new();

    [Fact]
    public void No_history_does_not_add_risk()
    {
        var result = _rule.Evaluate(TestData.Transaction(amount: 10_000m), TestData.Context(customerAverageAmount: 0m));

        result.IsRisk.Should().BeFalse();
    }

    [Fact]
    public void Amount_near_customer_average_does_not_add_risk()
    {
        var result = _rule.Evaluate(TestData.Transaction(amount: 250m), TestData.Context(customerAverageAmount: 200m));

        result.IsRisk.Should().BeFalse();
    }

    [Fact]
    public void Amount_far_above_customer_average_adds_20_points()
    {
        var result = _rule.Evaluate(TestData.Transaction(amount: 900m), TestData.Context(customerAverageAmount: 200m));

        result.IsRisk.Should().BeTrue();
        result.Score.Should().Be(20);
        result.Reason.Should().Be("Transaction amount far above customer average");
    }
}
