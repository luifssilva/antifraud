using AntiFraud.Application.Transactions;
using AntiFraud.Application.Transactions.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AntiFraud.Api.Controllers;

[ApiController]
[Route("api/v1/transactions")]
[Produces("application/json")]
public sealed class TransactionsController : ControllerBase
{
    private readonly CreateTransactionHandler _create;
    private readonly GetTransactionHandler _get;
    private readonly AnalyzeTransactionHandler _analyze;

    public TransactionsController(
        CreateTransactionHandler create,
        GetTransactionHandler get,
        AnalyzeTransactionHandler analyze)
    {
        _create = create;
        _get = get;
        _analyze = analyze;
    }

    /// <summary>Cria uma transação e executa a análise antifraude.</summary>
    /// <remarks>Envie o header <c>Idempotency-Key</c> para tornar a criação idempotente.</remarks>
    /// <response code="201">Transação criada e analisada.</response>
    /// <response code="400">Dados de entrada inválidos.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TransactionResponse>> Create(
        [FromBody] CreateTransactionRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var response = await _create.HandleAsync(request, idempotencyKey, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.TransactionId }, response);
    }

    /// <summary>Consulta uma transação pelo identificador.</summary>
    /// <response code="200">Transação encontrada.</response>
    /// <response code="404">Transação inexistente.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _get.HandleAsync(id, cancellationToken));
    }

    /// <summary>Reexecuta a análise antifraude de uma transação existente.</summary>
    /// <response code="200">Análise reexecutada.</response>
    /// <response code="404">Transação inexistente.</response>
    [HttpPost("{id:guid}/analyze")]
    [ProducesResponseType(typeof(TransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransactionResponse>> Analyze(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await _analyze.HandleAsync(id, cancellationToken));
    }
}
