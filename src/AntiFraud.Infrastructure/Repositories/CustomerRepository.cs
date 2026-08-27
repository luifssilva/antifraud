using AntiFraud.Application.Abstractions;
using AntiFraud.Domain.Entities;
using AntiFraud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AntiFraud.Infrastructure.Repositories;

internal sealed class CustomerRepository : ICustomerRepository
{
    private readonly AntiFraudDbContext _db;

    public CustomerRepository(AntiFraudDbContext db) => _db = db;

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        _db.Customers.AnyAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken) =>
        await _db.Customers.AddAsync(customer, cancellationToken);
}
