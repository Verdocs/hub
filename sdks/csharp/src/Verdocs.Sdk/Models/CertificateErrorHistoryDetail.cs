using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// The event detail of a recipient:aes_error or recipient:qes_error history entry. The API stores
/// it as a JSON string in <see cref="EnvelopeHistory.EventDetail"/>, so deserialize that.
/// </summary>
public sealed record CertificateErrorHistoryDetail
{
    /// <summary>See <see cref="CertificateErrorReason"/> for known values.</summary>
    public string Reason { get; init; } = null!;

    /// <summary>For "not_qualified": the level eID Easy reported instead.</summary>
    public string? SignatureLevel { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
