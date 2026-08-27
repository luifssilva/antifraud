using AntiFraud.Domain.Entities;
using AntiFraud.Domain.Fraud;

namespace AntiFraud.UnitTests;

internal static class TestData
{
    public static Transaction Transaction(
        decimal amount = 100m,
        string deviceId = "device-1",
        string ipAddress = "10.0.0.1") =>
        global::AntiFraud.Domain.Entities.Transaction.Create(
            Guid.NewGuid(), amount, "BRL", ipAddress, deviceId, DateTime.UtcNow);

    public static FraudEvaluationContext Context(
        int recentTransactionCount = 0,
        bool isKnownDevice = true,
        bool isBlockedIp = false,
        decimal customerAverageAmount = 0m) =>
        new()
        {
            RecentTransactionCount = recentTransactionCount,
            IsKnownDevice = isKnownDevice,
            IsBlockedIp = isBlockedIp,
            CustomerAverageAmount = customerAverageAmount
        };
}
