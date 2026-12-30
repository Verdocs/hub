using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// One webhook delivery with its payload and the receiver's last answer (the js-sdk
/// IWebhookDeliveryDetail). The shared fields match <see cref="WebhookDelivery"/>; records here
/// are sealed, so they're repeated rather than inherited.
/// </summary>
public sealed record WebhookDeliveryDetail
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

    /// <summary>The organization the delivery belongs to.</summary>
    public string OrganizationId { get; init; } = null!;

    /// <summary>The payload sent, as raw JSON. Its shape depends on the event.</summary>
    public JsonElement? Body { get; init; }

    /// <summary>The body of the receiver's last answer, or the error the last attempt hit.</summary>
    public string? LastResult { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
