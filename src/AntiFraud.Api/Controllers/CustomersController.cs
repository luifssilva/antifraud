using AntiFraud.Application.Transactions;
using AntiFraud.Application.Transactions.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AntiFraud.Api.Controllers;

[ApiController]
[Route("api/v1/customers")]
[Produces("application/json")]
public sealed class CustomersController : ControllerBase
{
    private readonly GetCustomerTransactionsHandler _getCustomerTransactions;

    public CustomersController(GetCustomerTransactionsHandler getCustomerTransactions)
    {
        _getCustomerTransactions = getCustomerTransactions;
    }

    /// <summary>Lista o histórico de transações de um cliente (mais recentes primeiro).</summary>
    /// <response code="200">Histórico do cliente (lista possivelmente vazia).</response>
    [HttpGet("{customerId:guid}/transactions")]
    [ProducesResponseType(typeof(IReadOnlyList<TransactionResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> GetTransactions(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        return Ok(await _getCustomerTransactions.HandleAsync(customerId, cancellationToken));
    }
}
