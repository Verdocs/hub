using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Webhook delivery counts for one UTC day (the js-sdk IWebhookDeliveryStats).</summary>
public sealed record WebhookDeliveryStats
{
    /// <summary>The day, in YYYY-MM-DD format.</summary>
    public string Date { get; init; } = null!;

    /// <summary>Deliveries the receiver accepted.</summary>
    public int Delivered { get; init; }

    /// <summary>Deliveries that failed every attempt.</summary>
    public int Failed { get; init; }

    /// <summary>Deliveries still being attempted.</summary>
    public int Pending { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
