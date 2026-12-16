namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="WebhookDelivery.Status"/> and
/// <see cref="ListWebhookDeliveriesOptions.Status"/> (the js-sdk TWebhookDeliveryStatus union).
/// Properties stay typed as string so an unknown future value never breaks deserialization.
/// </summary>
public static class WebhookDeliveryStatus
{
    /// <summary>The receiver accepted the delivery.</summary>
    public const string Delivered = "delivered";

    /// <summary>Every attempt failed.</summary>
    public const string Failed = "failed";

    /// <summary>Not delivered yet; more attempts are coming.</summary>
    public const string Pending = "pending";
}
