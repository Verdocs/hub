using System.Globalization;
using Verdocs.Models;

namespace Verdocs.Resources;

/// <summary>
/// Webhook calls, reached through the endpoint's Webhooks property. An organization has one
/// webhook configuration that delivers event notifications to a caller-supplied URL; every
/// call requires the caller to be an admin.
/// </summary>
public sealed class Webhooks
{
    private readonly VerdocsEndpoint _endpoint;

    internal Webhooks(VerdocsEndpoint endpoint)
    {
        _endpoint = endpoint;
    }

    /// <summary>
    /// Gets the webhook configuration for the caller's organization. The server answers 404
    /// when no configuration has ever been set. The client secret and signing secret are
    /// masked to their last four characters in this response.
    ///
    /// <example>
    /// <code>
    /// var webhook = await endpoint.Webhooks.GetAsync();
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The organization's webhook configuration.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because nothing is configured yet.</exception>
    /// <sdkOperation>webhook.getWebhooks</sdkOperation>
    /// <sdkGroup>Webhook</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Webhook> GetAsync(CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<Webhook>(HttpMethod.Get, "/v2/webhooks", null, cancellationToken);
    }

    /// <summary>
    /// Sets the webhook configuration for the caller's organization. Configurations cannot be
    /// deleted; disable deliveries by setting Active to false or the URL to an empty string.
    ///
    /// <example>
    /// <code>
    /// await endpoint.Webhooks.SetAsync(new SetWebhookRequest
    /// {
    ///     Url = "https://hooks.example.com/verdocs",
    ///     Active = true,
    ///     AuthMethod = WebhookAuthMethod.Hmac,
    ///     Events = new Dictionary&lt;string, bool&gt; { [WebhookEvent.EnvelopeCompleted] = true },
    /// });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="request">The configuration to apply.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated webhook configuration.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the URL is not HTTPS.</exception>
    /// <sdkOperation>webhook.setWebhooks</sdkOperation>
    /// <sdkGroup>Webhook</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Webhook> SetAsync(SetWebhookRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<Webhook>(HttpMethod.Patch, "/v2/webhooks", request, cancellationToken);
    }

    /// <summary>
    /// Rotates (or first creates) the secret used to sign webhook deliveries. Until a secret
    /// exists, deliveries carry no signature header. Deliveries already queued keep the old
    /// signature; new events use the new secret. To authenticate a delivery, compare an
    /// HMAC-SHA256 hex digest of the payload's inner "body" field against the
    /// x-webhook-signature request header.
    ///
    /// <example>
    /// <code>
    /// var webhook = await endpoint.Webhooks.RotateSecretAsync();
    /// var newSecret = webhook.SecretKey;
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The webhook configuration including the new, unmasked secret key.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because nothing is configured yet.</exception>
    /// <sdkOperation>webhook.rotateWebhookSecret</sdkOperation>
    /// <sdkGroup>Webhook</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Webhook> RotateSecretAsync(CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<Webhook>(HttpMethod.Put, "/v2/webhooks/rotate-secret", null, cancellationToken);
    }

    /// <summary>
    /// Lists the organization's webhook deliveries, newest first. Deliveries are kept for 90
    /// days.
    ///
    /// <example>
    /// <code>
    /// var page = await endpoint.Webhooks.ListDeliveriesAsync(new ListWebhookDeliveriesOptions { Status = WebhookDeliveryStatus.Failed });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="options">Filters and paging, or null for the first page of everything.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>One page of deliveries with the total count.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>webhook.getWebhookDeliveries</sdkOperation>
    /// <sdkGroup>Webhook</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<WebhookDeliveryList> ListDeliveriesAsync(ListWebhookDeliveriesOptions? options = null, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<WebhookDeliveryList>(HttpMethod.Get, BuildDeliveriesPath(options), null, cancellationToken);
    }

    /// <summary>
    /// Gets daily delivery counts by status for the last <paramref name="days"/> days (UTC),
    /// oldest first. Days with no deliveries are included with zero counts.
    ///
    /// <example>
    /// <code>
    /// var days = await endpoint.Webhooks.GetDeliveryStatsAsync(14);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="days">How many days to include, up to 90, or null for the server default of 30.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>One entry per day, oldest first.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>webhook.getWebhookDeliveryStats</sdkOperation>
    /// <sdkGroup>Webhook</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<IReadOnlyList<WebhookDeliveryStats>> GetDeliveryStatsAsync(int? days = null, CancellationToken cancellationToken = default)
    {
        // The js-sdk drops days when it's falsy, so 0 means the server default there too.
        var path = days is { } count and not 0
            ? "/v2/webhooks/deliveries/stats?days=" + count.ToString(CultureInfo.InvariantCulture)
            : "/v2/webhooks/deliveries/stats";
        return _endpoint.SendAsync<IReadOnlyList<WebhookDeliveryStats>>(HttpMethod.Get, path, null, cancellationToken);
    }

    /// <summary>
    /// Gets one webhook delivery, including the payload that was sent and the receiver's last
    /// answer.
    ///
    /// <example>
    /// <code>
    /// var delivery = await endpoint.Webhooks.GetDeliveryAsync(deliveryId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="deliveryId">The delivery to get.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The delivery with its payload and last response.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because no such delivery exists.</exception>
    /// <sdkOperation>webhook.getWebhookDelivery</sdkOperation>
    /// <sdkGroup>Webhook</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<WebhookDeliveryDetail> GetDeliveryAsync(string deliveryId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(deliveryId);
        return _endpoint.SendAsync<WebhookDeliveryDetail>(
            HttpMethod.Get, "/v2/webhooks/deliveries/" + Uri.EscapeDataString(deliveryId), null, cancellationToken);
    }

    /// <summary>
    /// Sends a webhook delivery again, right away.
    ///
    /// <example>
    /// <code>
    /// var delivery = await endpoint.Webhooks.ResendDeliveryAsync(deliveryId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="deliveryId">The delivery to send again.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The delivery after the attempt.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because no such delivery exists.</exception>
    /// <sdkOperation>webhook.resendWebhookDelivery</sdkOperation>
    /// <sdkGroup>Webhook</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<WebhookDelivery> ResendDeliveryAsync(string deliveryId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(deliveryId);
        return _endpoint.SendAsync<WebhookDelivery>(
            HttpMethod.Post, "/v2/webhooks/deliveries/" + Uri.EscapeDataString(deliveryId) + "/resend", null, cancellationToken);
    }

    private static string BuildDeliveriesPath(ListWebhookDeliveriesOptions? options)
    {
        const string path = "/v2/webhooks/deliveries";
        if (options is null)
        {
            return path;
        }

        var parameters = new List<string>();

        void Add(string key, string value) => parameters.Add(key + "=" + Uri.EscapeDataString(value));

        if (options.Event is { } eventName)
        {
            Add("event", eventName);
        }

        if (options.EnvelopeId is { } envelopeId)
        {
            Add("envelope_id", envelopeId);
        }

        if (options.Status is { } status)
        {
            Add("status", status);
        }

        if (options.CreatedAfter is { } createdAfter)
        {
            Add("created_after", createdAfter.ToString("O", CultureInfo.InvariantCulture));
        }

        if (options.CreatedBefore is { } createdBefore)
        {
            Add("created_before", createdBefore.ToString("O", CultureInfo.InvariantCulture));
        }

        if (options.Rows is { } rows)
        {
            Add("rows", rows.ToString(CultureInfo.InvariantCulture));
        }

        if (options.Page is { } page)
        {
            Add("page", page.ToString(CultureInfo.InvariantCulture));
        }

        return parameters.Count == 0 ? path : path + "?" + string.Join("&", parameters);
    }
}
