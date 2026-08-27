using AntiFraud.Domain.Entities;

namespace AntiFraud.Application.Abstractions;

/// <summary>Acesso à persistência de clientes. Implementado na camada de Infrastructure.</summary>
public interface ICustomerRepository
{
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    Task AddAsync(Customer customer, CancellationToken cancellationToken);
}
