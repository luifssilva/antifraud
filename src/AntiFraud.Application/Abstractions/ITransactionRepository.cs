using AntiFraud.Domain.Entities;

namespace AntiFraud.Application.Abstractions;

/// <summary>Acesso à persistência de transações. Implementado na camada de Infrastructure.</summary>
public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken);

    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Retorna a transação já criada com esta chave de idempotência, se existir.</summary>
    Task<Transaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);

    Task<IReadOnlyList<Transaction>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    /// <summary>Quantidade de transações do cliente criadas a partir de <paramref name="since"/> (inclusive).</summary>
    Task<int> CountByCustomerSinceAsync(Guid customerId, DateTime since, CancellationToken cancellationToken);

    /// <summary>Indica se o cliente já possui alguma transação com o <paramref name="deviceId"/> informado.</summary>
    Task<bool> HasUsedDeviceAsync(Guid customerId, string deviceId, CancellationToken cancellationToken);

    /// <summary>Média simples do valor das transações anteriores do cliente. <c>0</c> quando não há histórico.</summary>
    Task<decimal> AverageAmountByCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
