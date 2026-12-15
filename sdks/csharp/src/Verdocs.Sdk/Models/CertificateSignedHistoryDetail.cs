using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// The event detail of a recipient:aes_signed or recipient:qes_signed history entry. The API
/// stores it as a JSON string in <see cref="EnvelopeHistory.EventDetail"/>, so deserialize that.
/// </summary>
public sealed record CertificateSignedHistoryDetail
{
    /// <summary>The signer's name, as reported by their eID.</summary>
    public string? SignerName { get; init; }

    /// <summary>The signer's country, as reported by their eID.</summary>
    public string? SignerCountry { get; init; }

    /// <summary>For example "mid-signature" (Mobile-ID) or "smart-id-signature".</summary>
    public string? SigningMethod { get; init; }

    /// <summary>Whether eID Easy validated the signature's long-term baseline for every document.</summary>
    public bool? BaselineVerified { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
