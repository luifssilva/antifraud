using AntiFraud.Domain.Fraud.Rules;
using FluentAssertions;

namespace AntiFraud.UnitTests.Fraud.Rules;

public class NewDeviceRuleTests
{
    private readonly NewDeviceRule _rule = new();

    [Fact]
    public void Known_device_does_not_add_risk()
    {
        var result = _rule.Evaluate(TestData.Transaction(), TestData.Context(isKnownDevice: true));

        result.IsRisk.Should().BeFalse();
    }

    [Fact]
    public void Unknown_device_adds_15_points()
    {
        var result = _rule.Evaluate(TestData.Transaction(), TestData.Context(isKnownDevice: false));

        result.IsRisk.Should().BeTrue();
        result.Score.Should().Be(15);
        result.Reason.Should().Be("New device");
    }
}
