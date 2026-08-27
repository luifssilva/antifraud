# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

---

## Estado atual do repositório

A primeira versão está implementada e os testes passam. Estrutura entregue:

| Projeto | Papel |
| --- | --- |
| `src/AntiFraud.Domain` | Entidades (`Transaction`, `Customer`), `TransactionStatus`, `FraudRuleResult`, `FraudEvaluationContext`, `RiskScorePolicy`, `IFraudRule` + as 5 regras. Sem dependências. |
| `src/AntiFraud.Application` | Casos de uso (`*Handler`), `FraudAnalysisService`, contratos (DTOs), portas de repositório (`Abstractions/`), `AddApplication()`. |
| `src/AntiFraud.Infrastructure` | `AntiFraudDbContext` + configurations, repositórios EF Core, migrations (`Persistence/Migrations`), `AddInfrastructure(config)`. |
| `src/AntiFraud.Api` | Controllers `v1`, `ExceptionHandlingMiddleware` (ProblemDetails), Swagger, `Program.cs`. |
| `tests/AntiFraud.UnitTests` | Regras, `FraudAnalysisService`, domínio (xUnit + FluentAssertions). |
| `tests/AntiFraud.IntegrationTests` | Endpoints via `WebApplicationFactory` + EF InMemory (`ApiFactory`). |

**Desvios deliberados da especificação abaixo** (o resto do documento é a intenção original):

- `IFraudRule` é **síncrono** e recebe um `FraudEvaluationContext` (`Evaluate(transaction, context)`),
  em vez de `Task<FraudRuleResult> EvaluateAsync(transaction, ct)`. Todo o I/O de histórico
  fica no `FraudAnalysisService`, que monta o contexto via repositórios; as regras ficam puras
  e testáveis sem mocks.
- Os `reasons` **não são persistidos**: aparecem na resposta logo após uma análise
  (`POST` de criação e `POST .../analyze`); em `GET` a lista vem vazia.
- Ambiente com apenas o runtime .NET mais novo: `Directory.Build.props` fixa `TargetFramework net8.0`
  e liga `RollForward=Major` para executar sobre o runtime instalado. `global.json` fixa o SDK.
- A tabela `FraudRules` é populada por `HasData` mas é só documental — as regras executadas vivem no código.

`.slnx` é o formato novo de solução do Visual Studio; edite-o com `dotnet sln`, não à mão.

---

## Comandos

```powershell
# Build
dotnet build AntiFraud.slnx

# Execução (em Development aplica as migrations no startup; precisa de SQL Server acessível)
dotnet run --project src/AntiFraud.Api          # Swagger em /swagger

# Testes
dotnet test AntiFraud.slnx                      # todos
dotnet test tests/AntiFraud.UnitTests           # só unitários (rápido, sem I/O)
dotnet test --filter "FullyQualifiedName~VelocityRuleTests"                       # uma classe
dotnet test --filter "FullyQualifiedName~FraudAnalysisServiceTests.Score_is_capped_at_100"   # um caso

# Entity Framework Core — migrations no projeto Infrastructure, startup na API
dotnet ef migrations add <Nome> --project src/AntiFraud.Infrastructure --startup-project src/AntiFraud.Api --output-dir Persistence/Migrations
dotnet ef database update       --project src/AntiFraud.Infrastructure --startup-project src/AntiFraud.Api

# Docker — sobe API + SQL Server (compose usa ASPNETCORE_ENVIRONMENT=Development => migra sozinho)
docker compose up --build
```

Endpoints: `POST /api/v1/transactions` (header opcional `Idempotency-Key`),
`GET /api/v1/transactions/{id}`, `POST /api/v1/transactions/{id}/analyze`,
`GET /api/v1/customers/{customerId}/transactions`.

---

## Visão geral

Este projeto é um sistema de **antifraude financeiro** desenvolvido em .NET 8.

O objetivo é analisar transações financeiras e determinar se uma operação deve ser:

- `Approved` — aprovada
- `Rejected` — rejeitada por suspeita de fraude
- `Review` — encaminhada para análise manual

O projeto tem finalidade educacional e de portfólio, buscando demonstrar conceitos comuns encontrados em sistemas financeiros e antifraude reais, mantendo a implementação simples e fácil de entender.

---

## Objetivos do projeto

O sistema deve demonstrar:

- Desenvolvimento de APIs REST com .NET 8
- Separação de responsabilidades
- Clean Architecture
- Domain-Driven Design em nível simplificado
- Aplicação de regras de negócio
- Persistência de dados
- Testes unitários
- Tratamento de erros
- Logging
- Idempotência de transações
- Avaliação de risco através de score
- Arquitetura preparada para evolução

Não implementar funcionalidades complexas de Machine Learning neste momento.

---

## Stack tecnológica

- .NET 8
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- xUnit
- FluentAssertions
- Docker
- Swagger / OpenAPI

Dependências devem ser adicionadas somente quando realmente necessárias.

---

## Arquitetura

Utilizar uma arquitetura baseada em Clean Architecture:

```text
src/
├── AntiFraud.Api/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Extensions/
│   └── Program.cs
│
├── AntiFraud.Application/
│   ├── Services/
│   ├── DTOs/
│   ├── Interfaces/
│   └── UseCases/
│
├── AntiFraud.Domain/
│   ├── Entities/
│   ├── Enums/
│   ├── ValueObjects/
│   ├── Rules/
│   └── Exceptions/
│
└── AntiFraud.Infrastructure/
    ├── Persistence/
    ├── Repositories/
    └── Services/

tests/
├── AntiFraud.UnitTests/
└── AntiFraud.IntegrationTests/
```

### Dependências

As dependências devem seguir esta direção:

```text
Api
 ↓
Application
 ↓
Domain

Infrastructure
 ↓
Application
 ↓
Domain
```

O domínio não deve depender de Infrastructure ou API.

---

# Domínio

## Transaction

Representa uma transação financeira que será analisada pelo sistema.

Exemplo:

```csharp
public class Transaction
{
    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public decimal Amount { get; private set; }

    public string Currency { get; private set; }

    public string IpAddress { get; private set; }

    public string DeviceId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public TransactionStatus Status { get; private set; }

    public int RiskScore { get; private set; }
}
```

---

## TransactionStatus

```csharp
public enum TransactionStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Review = 3
}
```

---

# Fraud Analysis

Cada transação deve passar por uma análise de risco.

O sistema deve calcular um `RiskScore` entre `0` e `100`.

Quanto maior o score, maior o risco.

Sugestão inicial:

```text
0 - 29   → Approved
30 - 69  → Review
70 - 100 → Rejected
```

Esses valores devem ser configuráveis futuramente.

---

# Regras antifraude

Implementar inicialmente regras simples e determinísticas.

## Regra 1 — Valor elevado

Se a transação possuir valor superior a R$ 5.000:

```text
+30 pontos
```

---

## Regra 2 — Muitas transações recentes

Se o cliente realizar mais de 5 transações em 10 minutos:

```text
+25 pontos
```

---

## Regra 3 — Novo dispositivo

Se o dispositivo nunca tiver sido utilizado pelo cliente:

```text
+15 pontos
```

---

## Regra 4 — IP suspeito

Se o IP estiver presente em uma lista de IPs bloqueados:

```text
+50 pontos
```

---

## Regra 5 — Transação fora do comportamento esperado

Se o valor da transação estiver muito acima da média histórica do cliente:

```text
+20 pontos
```

Essa regra pode inicialmente utilizar uma média simples.

Não implementar modelos estatísticos complexos neste momento.

---

# Fraud Rules

As regras devem ser desacopladas.

Preferir uma abstração semelhante a:

```csharp
public interface IFraudRule
{
    Task<FraudRuleResult> EvaluateAsync(
        Transaction transaction,
        CancellationToken cancellationToken);
}
```

Exemplo:

```csharp
public class HighAmountRule : IFraudRule
{
    public Task<FraudRuleResult> EvaluateAsync(
        Transaction transaction,
        CancellationToken cancellationToken)
    {
        if (transaction.Amount > 5000)
        {
            return Task.FromResult(
                FraudRuleResult.Risk(
                    30,
                    "High transaction amount"));
        }

        return Task.FromResult(
            FraudRuleResult.NoRisk());
    }
}
```

O mecanismo de análise deve executar todas as regras aplicáveis e somar os pontos.

---

# Fraud Analysis Service

Criar um serviço responsável por orquestrar a análise:

```csharp
public interface IFraudAnalysisService
{
    Task<FraudAnalysisResult> AnalyzeAsync(
        Transaction transaction,
        CancellationToken cancellationToken);
}
```

Responsabilidades:

1. Executar as regras.
2. Somar o risco.
3. Limitar o score a 100.
4. Determinar o status.
5. Retornar as regras que contribuíram para o score.

Exemplo de resultado:

```json
{
  "transactionId": "9f2c...",
  "riskScore": 75,
  "status": "Rejected",
  "reasons": ["High transaction amount", "New device", "Suspicious IP"]
}
```

---

# API

A API deve expor inicialmente os seguintes endpoints.

## Criar transação

```http
POST /api/v1/transactions
```

Exemplo:

```json
{
  "customerId": "guid",
  "amount": 1500.0,
  "currency": "BRL",
  "ipAddress": "192.168.0.10",
  "deviceId": "device-123"
}
```

Resposta:

```json
{
  "transactionId": "guid",
  "status": "Approved",
  "riskScore": 10,
  "reasons": []
}
```

---

## Consultar transação

```http
GET /api/v1/transactions/{id}
```

---

## Analisar transação

```http
POST /api/v1/transactions/{id}/analyze
```

---

## Histórico de transações do cliente

```http
GET /api/v1/customers/{customerId}/transactions
```

---

# Idempotência

A criação de uma transação deve considerar idempotência.

Adicionar futuramente um header:

```http
Idempotency-Key: unique-request-id
```

O sistema não deve processar duas vezes a mesma requisição quando a mesma chave de idempotência for utilizada.

A implementação pode inicialmente utilizar uma coluna no banco de dados para armazenar a chave.

---

# Persistência

Utilizar Entity Framework Core.

Banco:

```text
SQL Server
```

Criar inicialmente as tabelas:

```text
Transactions
Customers
FraudRules
```

Não criar um modelo excessivamente complexo.

As regras antifraude podem inicialmente permanecer no código.

A tabela `FraudRules` existe para permitir uma futura evolução para regras configuráveis.

---

# Entity Framework Core

Utilizar:

```text
Code First
```

As migrations devem ficar no projeto de Infrastructure.

Exemplo:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Não executar migrations automaticamente em produção.

---

# Tratamento de erros

Utilizar middleware global para tratamento de exceções.

A API deve retornar ProblemDetails seguindo o padrão HTTP.

Exemplo:

```json
{
  "type": "https://httpstatuses.com/400",
  "title": "Invalid transaction",
  "status": 400,
  "detail": "Transaction amount must be greater than zero."
}
```

Evitar `try/catch` espalhados pelos controllers.

---

# Validação

Utilizar validação nos DTOs de entrada.

Regras mínimas:

- `CustomerId` obrigatório
- `Amount > 0`
- `Currency` obrigatória
- `IpAddress` obrigatória
- `DeviceId` obrigatória

A validação de entrada não deve conter regras de negócio complexas.

---

# Controllers

Controllers devem ser finos.

Não colocar regras antifraude diretamente nos controllers.

Evitar:

```csharp
if (transaction.Amount > 5000)
{
    ...
}
```

dentro do controller.

O controller deve apenas:

1. Receber a requisição.
2. Validar entrada.
3. Chamar o Application Service.
4. Retornar a resposta HTTP.

---

# Dependency Injection

Todas as dependências devem ser registradas utilizando o container nativo do ASP.NET Core.

Exemplo:

```csharp
services.AddScoped<IFraudAnalysisService, FraudAnalysisService>();

services.AddScoped<IFraudRule, HighAmountRule>();
services.AddScoped<IFraudRule, VelocityRule>();
services.AddScoped<IFraudRule, SuspiciousIpRule>();
```

---

# Testes

Testes unitários são obrigatórios para as regras antifraude.

Exemplos:

```text
HighAmountRuleTests
VelocityRuleTests
SuspiciousIpRuleTests
FraudAnalysisServiceTests
```

Casos importantes:

### Valor normal

```text
Amount = 100
RiskScore = 0
```

### Valor elevado

```text
Amount = 6000
RiskScore = 30
```

### Score intermediário

```text
RiskScore = 45
Status = Review
```

### Score elevado

```text
RiskScore = 80
Status = Rejected
```

### Score máximo

Se as regras resultarem em mais de 100 pontos:

```text
RiskScore = 100
```

---

# Observabilidade

Adicionar logging estruturado utilizando `ILogger`.

Registrar:

- TransactionId
- CustomerId
- RiskScore
- Status
- Regras acionadas
- Tempo de processamento

Não registrar:

- Senhas
- Tokens
- Dados completos de cartão
- Informações sensíveis desnecessárias

---

# Segurança

Este projeto é educacional, mas deve seguir boas práticas básicas.

Nunca armazenar:

```text
CVV
Senha
Número completo do cartão
Tokens de autenticação
Secrets
```

Secrets devem ser obtidos através de:

- Environment Variables
- User Secrets durante desenvolvimento
- Secret Manager em ambientes cloud

Nunca adicionar secrets ao Git.

---

# Docker

O projeto deve possuir Dockerfile.

Também pode possuir um `docker-compose.yml` para executar:

```text
AntiFraud API
SQL Server
```

Exemplo conceitual:

```text
                ┌──────────────────┐
                │    Client        │
                └────────┬─────────┘
                         │
                         ▼
                ┌──────────────────┐
                │   AntiFraud API  │
                └────────┬─────────┘
                         │
                ┌────────▼─────────┐
                │ Fraud Analysis   │
                │     Service      │
                └────────┬─────────┘
                         │
          ┌──────────────┼──────────────┐
          ▼              ▼              ▼
     High Amount      Velocity      Suspicious IP
          │              │              │
          └──────────────┼──────────────┘
                         ▼
                  Risk Calculation
                         │
                         ▼
                ┌──────────────────┐
                │     SQL Server   │
                └──────────────────┘
```

---

# API Documentation

Utilizar Swagger/OpenAPI.

Todos os endpoints devem possuir:

- Summary
- Description
- Request model
- Response model
- HTTP status codes

---

# Convenções de código

Utilizar C# moderno.

Preferir:

```csharp
var
async/await
CancellationToken
record
primary constructors quando fizer sentido
nullable reference types
```

Evitar:

```csharp
dynamic
Service Locator
Singleton desnecessário
Métodos gigantes
Controllers com regras de negócio
Classes com múltiplas responsabilidades
```

---

# Naming

Utilizar nomes em inglês no código.

Exemplos:

```text
Transaction
Customer
FraudRule
RiskScore
FraudAnalysisService
TransactionRepository
```

Comentários podem ser utilizados quando agregarem contexto.

Não comentar código óbvio.

---

# Commits

Utilizar Conventional Commits.

Exemplos:

```text
feat: add transaction analysis
feat: add high amount fraud rule
feat: add transaction repository
test: add fraud analysis tests
fix: prevent duplicated transaction processing
refactor: simplify fraud rule evaluation
docs: update API documentation
```

---

# Princípios importantes

Ao modificar o projeto:

1. Mantenha a solução simples.
2. Não introduza complexidade sem necessidade.
3. Preserve a separação entre Domain, Application, Infrastructure e API.
4. Regras antifraude devem ser facilmente testáveis.
5. Não coloque regras de negócio nos Controllers.
6. Prefira composição a herança quando apropriado.
7. Utilize interfaces somente quando houver uma necessidade arquitetural real.
8. Toda nova regra antifraude deve possuir testes.
9. Não adicionar dependências externas sem justificativa.
10. Código deve ser legível antes de ser sofisticado.

---

# Evolução futura

O projeto pode evoluir futuramente para:

- Redis para controle de velocidade das transações
- Kafka/RabbitMQ para processamento assíncrono
- Elasticsearch para investigação de eventos
- AWS ECS/EKS
- Amazon RDS
- Amazon ElastiCache
- Amazon MSK
- CloudWatch
- OpenTelemetry
- API Gateway
- Machine Learning para detecção de anomalias
- Dashboard de análise de fraude
- Sistema de regras configuráveis
- Blacklist/Whitelist
- Device fingerprint
- Geolocalização
- Detecção de comportamento anômalo

Essas funcionalidades **não devem ser implementadas inicialmente**.

O objetivo da primeira versão é construir um antifraude pequeno, funcional, testável e bem arquitetado.
