using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A likely correction for a prefill key no field uses (the js-sdk IPrefillHint).</summary>
public sealed record PrefillHint
{
    /// <summary>A key you sent that no field uses.</summary>
    public string Key { get; init; } = null!;

    /// <summary>The template's key it most likely meant.</summary>
    public string DidYouMean { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
