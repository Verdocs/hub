using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>What <see cref="Resources.Recipients.GetQesStateAsync"/> returns (the js-sdk IQesStateResponse).</summary>
public sealed record QesStateResponse
{
    /// <summary>Where the signer stands in the envelope's QES phase (see <see cref="Models.QesState"/>), or null if they aren't a qualified recipient.</summary>
    public string? QesState { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
