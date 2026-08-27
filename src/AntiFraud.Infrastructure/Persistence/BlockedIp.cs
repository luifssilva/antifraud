namespace AntiFraud.Infrastructure.Persistence;

/// <summary>Entrada da lista de IPs bloqueados (dado de referência).</summary>
public class BlockedIp
{
    public string IpAddress { get; private set; } = null!;
    public string? Reason { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private BlockedIp() { }

    public static BlockedIp Create(string ipAddress, string? reason, DateTime createdAt) => new()
    {
        IpAddress = ipAddress.Trim(),
        Reason = reason,
        CreatedAt = createdAt
    };
}
