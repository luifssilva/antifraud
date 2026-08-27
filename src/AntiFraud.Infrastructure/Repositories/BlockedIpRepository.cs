using AntiFraud.Application.Abstractions;
using AntiFraud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AntiFraud.Infrastructure.Repositories;

internal sealed class BlockedIpRepository : IBlockedIpRepository
{
    private readonly AntiFraudDbContext _db;

    public BlockedIpRepository(AntiFraudDbContext db) => _db = db;

    public Task<bool> IsBlockedAsync(string ipAddress, CancellationToken cancellationToken) =>
        _db.BlockedIps.AnyAsync(b => b.IpAddress == ipAddress, cancellationToken);
}
