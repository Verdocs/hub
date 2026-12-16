using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>One page of webhook deliveries (the js-sdk IWebhookDeliveriesResponse).</summary>
public sealed record WebhookDeliveryList
{
    /// <summary>The total number of matching deliveries.</summary>
    public int Count { get; init; }

    /// <summary>The page size used.</summary>
    public int Rows { get; init; }

    /// <summary>The page returned (0-based).</summary>
    public int Page { get; init; }

    /// <summary>The deliveries on this page, newest first.</summary>
    public IReadOnlyList<WebhookDelivery> Deliveries { get; init; } = [];

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
