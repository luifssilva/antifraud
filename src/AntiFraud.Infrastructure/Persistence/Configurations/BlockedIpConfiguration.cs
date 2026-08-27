using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AntiFraud.Infrastructure.Persistence.Configurations;

internal sealed class BlockedIpConfiguration : IEntityTypeConfiguration<BlockedIp>
{
    public void Configure(EntityTypeBuilder<BlockedIp> builder)
    {
        builder.ToTable("BlockedIps");
        builder.HasKey(b => b.IpAddress);
        builder.Property(b => b.IpAddress).HasMaxLength(45);
        builder.Property(b => b.Reason).HasMaxLength(200);
    }
}
