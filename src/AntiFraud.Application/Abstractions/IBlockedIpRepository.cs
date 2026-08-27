namespace AntiFraud.Application.Abstractions;

/// <summary>Lista de IPs bloqueados consultada pela regra de IP suspeito.</summary>
public interface IBlockedIpRepository
{
    Task<bool> IsBlockedAsync(string ipAddress, CancellationToken cancellationToken);
}
