using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// The event_detail of a recipient:qes_signed history entry (the js-sdk IQesSignedHistoryDetail).
/// The API stores it as a JSON string; parse <see cref="EnvelopeHistory.EventDetail"/> into this.
/// </summary>
public sealed record QesSignedHistoryDetail
{
    /// <summary>The signer's name, as their eID reports it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SignerName { get; init; }

    /// <summary>The signer's country, as their eID reports it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SignerCountry { get; init; }

    /// <summary>How they signed, such as mid-signature (Mobile-ID) or smart-id-signature.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SigningMethod { get; init; }

    /// <summary>Whether eID Easy validated the signature's long-term baseline for every document.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? BaselineVerified { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
