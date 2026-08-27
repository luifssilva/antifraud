using AntiFraud.Domain.Entities;

namespace AntiFraud.Domain.Fraud;

/// <summary>
/// Uma regra antifraude determinística e desacoplada. O mecanismo de análise
/// executa todas as regras registradas e soma as pontuações.
/// </summary>
public interface IFraudRule
{
    /// <summary>Identificador estável da regra (usado em logs e diagnósticos).</summary>
    string Code { get; }

    /// <summary>Avalia a transação. Deve ser puro: sem I/O, sem estado mutável.</summary>
    FraudRuleResult Evaluate(Transaction transaction, FraudEvaluationContext context);
}
