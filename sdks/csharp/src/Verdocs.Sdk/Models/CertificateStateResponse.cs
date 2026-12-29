using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Where a signer stands in the envelope's AES/QES phase.</summary>
public sealed record CertificateStateResponse
{
    /// <summary>See <see cref="Models.CertificateState"/> for known values. Null when the recipient isn't "advanced" or "qualified".</summary>
    public string? CertificateState { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
