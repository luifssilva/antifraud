namespace AntiFraud.Domain.Fraud;

/// <summary>
/// Dados sobre o histórico do cliente necessários para avaliar as regras.
/// É montado pela camada de Application (consultando repositórios) e passado
/// para regras <b>síncronas e puras</b>, o que as torna trivialmente testáveis.
/// </summary>
public sealed record FraudEvaluationContext
{
    /// <summary>Transações do mesmo cliente dentro da janela de velocidade (ver <see cref="Rules.VelocityRule"/>).</summary>
    public required int RecentTransactionCount { get; init; }

    /// <summary>O cliente já transacionou com este <c>DeviceId</c> antes.</summary>
    public required bool IsKnownDevice { get; init; }

    /// <summary>O <c>IpAddress</c> consta na lista de IPs bloqueados.</summary>
    public required bool IsBlockedIp { get; init; }

    /// <summary>Média histórica de valor das transações do cliente. <c>0</c> quando não há histórico.</summary>
    public required decimal CustomerAverageAmount { get; init; }
}
