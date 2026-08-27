namespace AntiFraud.Infrastructure.Persistence;

/// <summary>
/// Linha da tabela <c>FraudRules</c>. Hoje é apenas documental / semente — as regras
/// executadas vivem no código (<c>AntiFraud.Domain.Fraud.Rules</c>). A tabela existe
/// para permitir a evolução futura para regras configuráveis.
/// </summary>
public class FraudRuleRecord
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Points { get; set; }
    public bool Enabled { get; set; }
}
