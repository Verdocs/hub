namespace Verdocs.Models;

/// <summary>
/// Filters and paging for <see cref="Resources.Webhooks.ListDeliveriesAsync"/> (the js-sdk
/// IListWebhookDeliveriesParams). Properties left null are not sent.
/// </summary>
public sealed record ListWebhookDeliveriesOptions
{
    /// <summary>Only deliveries for this event; see <see cref="WebhookEvent"/>.</summary>
    public string? Event { get; init; }

    /// <summary>Only deliveries about this envelope.</summary>
    public string? EnvelopeId { get; init; }

    /// <summary>Only deliveries in this state; see <see cref="WebhookDeliveryStatus"/>.</summary>
    public string? Status { get; init; }

    /// <summary>Only deliveries created at or after this time.</summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>Only deliveries created before this time.</summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>Page size, up to 100. Defaults to 25.</summary>
    public int? Rows { get; init; }

    /// <summary>Page to retrieve (0-based). Defaults to 0.</summary>
    public int? Page { get; init; }
}
