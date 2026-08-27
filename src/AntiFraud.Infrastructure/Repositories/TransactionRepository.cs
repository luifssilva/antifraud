using AntiFraud.Application.Abstractions;
using AntiFraud.Domain.Entities;
using AntiFraud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AntiFraud.Infrastructure.Repositories;

internal sealed class TransactionRepository : ITransactionRepository
{
    private readonly AntiFraudDbContext _db;

    public TransactionRepository(AntiFraudDbContext db) => _db = db;

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken) =>
        await _db.Transactions.AddAsync(transaction, cancellationToken);

    public Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _db.Transactions.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<Transaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) =>
        _db.Transactions.FirstOrDefaultAsync(t => t.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task<IReadOnlyList<Transaction>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        await _db.Transactions
            .Where(t => t.CustomerId == customerId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<int> CountByCustomerSinceAsync(Guid customerId, DateTime since, CancellationToken cancellationToken) =>
        _db.Transactions.CountAsync(t => t.CustomerId == customerId && t.CreatedAt >= since, cancellationToken);

    public Task<bool> HasUsedDeviceAsync(Guid customerId, string deviceId, CancellationToken cancellationToken) =>
        _db.Transactions.AnyAsync(t => t.CustomerId == customerId && t.DeviceId == deviceId, cancellationToken);

    public async Task<decimal> AverageAmountByCustomerAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var query = _db.Transactions.Where(t => t.CustomerId == customerId);

        if (!await query.AnyAsync(cancellationToken))
        {
            return 0m;
        }

        return await query.AverageAsync(t => t.Amount, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => _db.SaveChangesAsync(cancellationToken);
}
