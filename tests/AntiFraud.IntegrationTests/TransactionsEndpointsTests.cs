using System.Net;
using System.Net.Http.Json;
using AntiFraud.Application.Transactions.Contracts;
using FluentAssertions;

namespace AntiFraud.IntegrationTests;

public class TransactionsEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public TransactionsEndpointsTests(ApiFactory factory) => _client = factory.CreateClient();

    private static object NewTransactionPayload(Guid? customerId = null, decimal amount = 1_500m) => new
    {
        customerId = customerId ?? Guid.NewGuid(),
        amount,
        currency = "BRL",
        ipAddress = "192.168.0.10",
        deviceId = "device-123"
    };

    [Fact]
    public async Task Create_analyzes_and_returns_201_with_result()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/transactions", NewTransactionPayload());

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await response.Content.ReadFromJsonAsync<TransactionResponse>();
        body.Should().NotBeNull();
        body!.TransactionId.Should().NotBeEmpty();
        body.Status.Should().Be("Approved");   // 1500 -> apenas "novo dispositivo" (+15)
        body.RiskScore.Should().Be(15);
        body.Reasons.Should().Contain("New device");
    }

    [Fact]
    public async Task Create_then_get_returns_same_transaction()
    {
        var created = await (await _client.PostAsJsonAsync("/api/v1/transactions", NewTransactionPayload()))
            .Content.ReadFromJsonAsync<TransactionResponse>();

        var fetched = await _client.GetFromJsonAsync<TransactionResponse>($"/api/v1/transactions/{created!.TransactionId}");

        fetched!.TransactionId.Should().Be(created.TransactionId);
    }

    [Fact]
    public async Task Get_unknown_transaction_returns_404_problem_details()
    {
        var response = await _client.GetAsync($"/api/v1/transactions/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Create_with_invalid_amount_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/transactions", NewTransactionPayload(amount: 0m));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Same_idempotency_key_does_not_create_a_second_transaction()
    {
        var payload = NewTransactionPayload();

        var first = new HttpRequestMessage(HttpMethod.Post, "/api/v1/transactions")
        {
            Content = JsonContent.Create(payload)
        };
        first.Headers.Add("Idempotency-Key", "abc-123");

        var second = new HttpRequestMessage(HttpMethod.Post, "/api/v1/transactions")
        {
            Content = JsonContent.Create(payload)
        };
        second.Headers.Add("Idempotency-Key", "abc-123");

        var firstBody = await (await _client.SendAsync(first)).Content.ReadFromJsonAsync<TransactionResponse>();
        var secondBody = await (await _client.SendAsync(second)).Content.ReadFromJsonAsync<TransactionResponse>();

        secondBody!.TransactionId.Should().Be(firstBody!.TransactionId);
    }
}
