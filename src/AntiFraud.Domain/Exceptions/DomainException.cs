namespace AntiFraud.Domain.Exceptions;

/// <summary>Erro de regra de domínio. Traduzido para HTTP 400 pelo middleware da API.</summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}
