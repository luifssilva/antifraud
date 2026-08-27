using AntiFraud.Application.Abstractions;
using AntiFraud.Domain.Entities;

namespace AntiFraud.UnitTests.Fraud;

/// <summary>Repositório de transações controlável — só os métodos de consulta importam aqui.</summary>
internal sealed class FakeTransactionRepository : ITransactionRepository
{
    public int RecentCount { get; set; }
    public bool KnownDevice { get; set; } = true;
    public decimal Average { get; set; }

    public Task<int> CountByCustomerSinceAsync(Guid customerId, DateTime since, CancellationToken cancellationToken) =>
        Task.FromResult(RecentCount);

    public Task<bool> HasUsedDeviceAsync(Guid customerId, string deviceId, CancellationToken cancellationToken) =>
        Task.FromResult(KnownDevice);

    public Task<decimal> AverageAmountByCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        Task.FromResult(Average);

    public Task AddAsync(Transaction transaction, CancellationToken cancellationToken) => Task.CompletedTask;
    public Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<Transaction?>(null);
    public Task<Transaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) => Task.FromResult<Transaction?>(null);
    public Task<IReadOnlyList<Transaction>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Transaction>>(Array.Empty<Transaction>());
    public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

internal sealed class FakeBlockedIpRepository : IBlockedIpRepository
{
    public bool Blocked { get; set; }

    public Task<bool> IsBlockedAsync(string ipAddress, CancellationToken cancellationToken) => Task.FromResult(Blocked);
}
