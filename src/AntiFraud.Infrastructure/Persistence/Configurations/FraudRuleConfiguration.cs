using AntiFraud.Domain.Fraud.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AntiFraud.Infrastructure.Persistence.Configurations;

internal sealed class FraudRuleConfiguration : IEntityTypeConfiguration<FraudRuleRecord>
{
    public void Configure(EntityTypeBuilder<FraudRuleRecord> builder)
    {
        builder.ToTable("FraudRules");
        builder.HasKey(r => r.Code);
        builder.Property(r => r.Code).HasMaxLength(50);
        builder.Property(r => r.Name).HasMaxLength(200).IsRequired();

        builder.HasData(
            new FraudRuleRecord { Code = "high-amount", Name = "High transaction amount", Points = HighAmountRule.Points, Enabled = true },
            new FraudRuleRecord { Code = "velocity", Name = "Too many recent transactions", Points = VelocityRule.Points, Enabled = true },
            new FraudRuleRecord { Code = "new-device", Name = "New device", Points = NewDeviceRule.Points, Enabled = true },
            new FraudRuleRecord { Code = "suspicious-ip", Name = "Suspicious IP address", Points = SuspiciousIpRule.Points, Enabled = true },
            new FraudRuleRecord { Code = "unusual-amount", Name = "Transaction amount far above customer average", Points = UnusualAmountRule.Points, Enabled = true });
    }
}
