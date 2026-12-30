using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>One webhook event sent, or being sent, to the organization's webhook URL (the js-sdk IWebhookDelivery).</summary>
public sealed record WebhookDelivery
{
    /// <summary>The delivery's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The webhook configuration it was sent for.</summary>
    public string WebhookId { get; init; } = null!;

    /// <summary>The event delivered; see <see cref="WebhookEvent"/>.</summary>
    public string Event { get; init; } = null!;

    /// <summary>The envelope the event is about, if any.</summary>
    public string? EnvelopeId { get; init; }

    /// <summary>The URL it was sent to.</summary>
    public string Url { get; init; } = null!;

    /// <summary>When the delivery was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When it was last attempted.</summary>
    public DateTimeOffset? LastAttemptAt { get; init; }

    /// <summary>When the receiver accepted it.</summary>
    public DateTimeOffset? DeliveredAt { get; init; }

    /// <summary>The HTTP status the receiver answered the last attempt with.</summary>
    public int? LastStatus { get; init; }

    /// <summary>How many times it has been attempted.</summary>
    public int Attempts { get; init; }

    /// <summary>Where it stands; see <see cref="WebhookDeliveryStatus"/>.</summary>
    public string Status { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
