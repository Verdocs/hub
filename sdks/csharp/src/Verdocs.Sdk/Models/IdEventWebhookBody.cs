using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// The body of an id_event webhook (the js-sdk TIdEventWebhookBody union, as one record):
/// <see cref="Event"/> is id_verified when a signer passes ID verification, or id_failed when
/// they fail it, and only a failure carries a <see cref="Reason"/>. A failure also sends
/// recipient_auth_fail. The recipient's date of birth, SSN, and ID check results are removed
/// before delivery. Deserialize a received webhook body into this type yourself; the SDK
/// never receives webhooks.
///
/// <example>
/// <code>
/// var body = JsonSerializer.Deserialize&lt;IdEventWebhookBody&gt;(json, new JsonSerializerOptions
/// {
///     PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
/// });
/// if (body?.Event == IdEventWebhookBody.IdFailed &amp;&amp; body.Reason == IdFailedReason.FaceMismatch)
/// {
///     // ...
/// }
/// </code>
/// </example>
/// </summary>
public sealed record IdEventWebhookBody
{
    /// <summary>The <see cref="Event"/> value when a signer passes ID verification.</summary>
    public const string IdVerified = "id_verified";

    /// <summary>The <see cref="Event"/> value when a signer fails ID verification.</summary>
    public const string IdFailed = "id_failed";

    /// <summary><see cref="IdVerified"/> or <see cref="IdFailed"/>.</summary>
    public string Event { get; init; } = null!;

    /// <summary>The organization that sent the envelope.</summary>
    public string OrganizationId { get; init; } = null!;

    /// <summary>The recipient who was verified, without their date of birth, SSN, or ID check results.</summary>
    public Recipient Recipient { get; init; } = null!;

    /// <summary>For id_failed, why the signer failed; see <see cref="IdFailedReason"/>. Null for id_verified.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reason { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
