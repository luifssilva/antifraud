using AntiFraud.Domain.Entities;
using AntiFraud.Domain.Enums;
using AntiFraud.Domain.Exceptions;
using FluentAssertions;

namespace AntiFraud.UnitTests.Domain;

public class TransactionTests
{
    [Fact]
    public void Create_starts_pending_with_zero_score_and_normalized_currency()
    {
        var transaction = Transaction.Create(Guid.NewGuid(), 100m, "brl", " 10.0.0.1 ", " device-1 ", DateTime.UtcNow);

        transaction.Status.Should().Be(TransactionStatus.Pending);
        transaction.RiskScore.Should().Be(0);
        transaction.Currency.Should().Be("BRL");
        transaction.IpAddress.Should().Be("10.0.0.1");
        transaction.DeviceId.Should().Be("device-1");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_rejects_non_positive_amount(decimal amount)
    {
        var act = () => Transaction.Create(Guid.NewGuid(), amount, "BRL", "10.0.0.1", "device-1", DateTime.UtcNow);

        act.Should().Throw<InvalidTransactionException>();
    }

    [Fact]
    public void Create_rejects_empty_customer()
    {
        var act = () => Transaction.Create(Guid.Empty, 100m, "BRL", "10.0.0.1", "device-1", DateTime.UtcNow);

        act.Should().Throw<InvalidTransactionException>();
    }

    [Fact]
    public void ApplyAnalysis_updates_score_and_status()
    {
        var transaction = Transaction.Create(Guid.NewGuid(), 100m, "BRL", "10.0.0.1", "device-1", DateTime.UtcNow);

        transaction.ApplyAnalysis(80, TransactionStatus.Rejected);

        transaction.RiskScore.Should().Be(80);
        transaction.Status.Should().Be(TransactionStatus.Rejected);
    }
}
