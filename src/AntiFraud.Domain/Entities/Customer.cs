namespace AntiFraud.Domain.Entities;

/// <summary>Cliente que origina transações. O histórico vive na tabela de transações.</summary>
public class Customer
{
    public Guid Id { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Customer() { }

    public static Customer Create(Guid id, DateTime createdAt)
    {
        return new Customer { Id = id, CreatedAt = createdAt };
    }
}
