using System.Net;
using System.Text.Json;
using Verdocs.Models;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>Webhook delivery history calls and the ID event webhook body.</summary>
public sealed class WebhookDeliveriesTests
{
    private const string TestBaseUrl = "https://api.test";

    private const string DeliveryJson = """
        {"id": "d-1", "webhook_id": "w-1", "event": "envelope_completed", "envelope_id": "env-1",
         "url": "https://hooks.example.com/verdocs", "created_at": "2026-11-12T15:00:00.000Z",
         "last_attempt_at": "2026-11-12T15:00:01.000Z", "delivered_at": null, "last_status": 500,
         "attempts": 3, "status": "failed"}
        """;

    private static (VerdocsEndpoint Endpoint, FakeHttpMessageHandler Handler) CreateEndpoint()
    {
        var handler = new FakeHttpMessageHandler();
        var endpoint = new VerdocsEndpoint(new VerdocsEndpointOptions { BaseUrl = TestBaseUrl }, new HttpClient(handler));
        return (endpoint, handler);
    }

    [Fact]
    public async Task ListDeliveriesAsync_SendsEveryFilter()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, "{\"count\": 1, \"rows\": 10, \"page\": 2, \"deliveries\": [" + DeliveryJson + "]}");
        handler.Enqueue(HttpStatusCode.OK, "{\"count\": 0, \"rows\": 50, \"page\": 0, \"deliveries\": []}");
        var ct = TestContext.Current.CancellationToken;

        var page = await endpoint.Webhooks.ListDeliveriesAsync(new ListWebhookDeliveriesOptions
        {
            Event = "envelope_completed",
            EnvelopeId = "env 1",
            Status = WebhookDeliveryStatus.Failed,
            CreatedAfter = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
            CreatedBefore = new DateTimeOffset(2026, 11, 30, 0, 0, 0, TimeSpan.Zero),
            Rows = 10,
            Page = 2,
        }, ct);
        await endpoint.Webhooks.ListDeliveriesAsync(cancellationToken: ct);

        Assert.Equal(1, page.Count);
        var delivery = Assert.Single(page.Deliveries);
        Assert.Equal(500, delivery.LastStatus);
        Assert.Equal(WebhookDeliveryStatus.Failed, delivery.Status);
        Assert.Equal(
            "/v2/webhooks/deliveries?event=envelope_completed&envelope_id=env%201&status=failed"
            + "&created_after=2026-11-01T00%3A00%3A00.0000000%2B00%3A00&created_before=2026-11-30T00%3A00%3A00.0000000%2B00%3A00"
            + "&rows=10&page=2",
            handler.Requests[0].Uri!.PathAndQuery);
        Assert.Equal("/v2/webhooks/deliveries", handler.Requests[1].Uri!.PathAndQuery);
    }

    [Fact]
    public async Task StatsDetailAndResend_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """[{"date": "2026-11-12", "delivered": 4, "failed": 1, "pending": 0}]""");
        handler.Enqueue(HttpStatusCode.OK, "[]");
        handler.Enqueue(HttpStatusCode.OK, DeliveryJson.Replace("\"status\": \"failed\"}",
            "\"status\": \"failed\", \"organization_id\": \"org-1\", \"body\": {\"event\": \"envelope_completed\"}, \"last_result\": \"Internal Server Error\"}",
            StringComparison.Ordinal));
        handler.Enqueue(HttpStatusCode.OK, DeliveryJson.Replace("\"failed\"", "\"delivered\"", StringComparison.Ordinal));
        var ct = TestContext.Current.CancellationToken;

        var stats = await endpoint.Webhooks.GetDeliveryStatsAsync(14, ct);
        await endpoint.Webhooks.GetDeliveryStatsAsync(0, ct);
        var detail = await endpoint.Webhooks.GetDeliveryAsync("d-1", ct);
        var resent = await endpoint.Webhooks.ResendDeliveryAsync("d-1", ct);

        Assert.Equal(4, Assert.Single(stats).Delivered);
        Assert.Equal("envelope_completed", detail.Body!.Value.GetProperty("event").GetString());
        Assert.Equal("Internal Server Error", detail.LastResult);
        Assert.Equal(WebhookDeliveryStatus.Delivered, resent.Status);
        Assert.Equal(
            [
                "GET /v2/webhooks/deliveries/stats?days=14",
                "GET /v2/webhooks/deliveries/stats",
                "GET /v2/webhooks/deliveries/d-1",
                "POST /v2/webhooks/deliveries/d-1/resend",
            ],
            handler.Requests.Select(r => r.Method + " " + r.Uri!.PathAndQuery));
        Assert.Throws<ArgumentException>(() => { _ = endpoint.Webhooks.GetDeliveryAsync("", ct); });
    }

    [Fact]
    public void IdEventWebhookBody_ReadsFailedEvents()
    {
        var body = JsonSerializer.Deserialize<IdEventWebhookBody>("""
            {"event": "id_failed", "organization_id": "org-1", "reason": "face_mismatch",
             "recipient": {"envelope_id": "env-1", "role_name": "Signer", "email": "r@example.com", "status": "invited",
                           "sequence": 1, "first_name": "R", "last_name": "One", "type": "signer"}}
            """, VerdocsJson.Options)!;

        Assert.Equal(IdEventWebhookBody.IdFailed, body.Event);
        Assert.Equal(IdFailedReason.FaceMismatch, body.Reason);
        Assert.Equal("Signer", body.Recipient.RoleName);
    }
}
