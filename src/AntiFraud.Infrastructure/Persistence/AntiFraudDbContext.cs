using AntiFraud.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AntiFraud.Infrastructure.Persistence;

public sealed class AntiFraudDbContext : DbContext
{
    public AntiFraudDbContext(DbContextOptions<AntiFraudDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<BlockedIp> BlockedIps => Set<BlockedIp>();
    public DbSet<FraudRuleRecord> FraudRules => Set<FraudRuleRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AntiFraudDbContext).Assembly);
    }
}
