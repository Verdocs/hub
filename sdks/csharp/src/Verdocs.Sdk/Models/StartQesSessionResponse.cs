using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>What <see cref="Resources.Recipients.StartQesSessionAsync"/> returns (the js-sdk IStartQesSessionResponse).</summary>
public sealed record StartQesSessionResponse
{
    /// <summary>eID Easy's hosted signing page. Send the signer's whole window there: it hands off to Mobile-ID, Smart-ID, and card readers.</summary>
    public string SigningPageUrl { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
