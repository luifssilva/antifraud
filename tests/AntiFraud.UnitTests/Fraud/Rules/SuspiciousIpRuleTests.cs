using AntiFraud.Domain.Fraud.Rules;
using FluentAssertions;

namespace AntiFraud.UnitTests.Fraud.Rules;

public class SuspiciousIpRuleTests
{
    private readonly SuspiciousIpRule _rule = new();

    [Fact]
    public void Clean_ip_does_not_add_risk()
    {
        var result = _rule.Evaluate(TestData.Transaction(), TestData.Context(isBlockedIp: false));

        result.IsRisk.Should().BeFalse();
    }

    [Fact]
    public void Blocked_ip_adds_50_points()
    {
        var result = _rule.Evaluate(TestData.Transaction(), TestData.Context(isBlockedIp: true));

        result.IsRisk.Should().BeTrue();
        result.Score.Should().Be(50);
        result.Reason.Should().Be("Suspicious IP address");
    }
}
