using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>What happened to a request's prefill data (the js-sdk IPrefillResult). Keys are reported by name only.</summary>
public sealed record PrefillResult
{
    /// <summary>How many fields got a value.</summary>
    public int PlacementsFilled { get; init; }

    /// <summary>Keys you sent that no field uses.</summary>
    public IReadOnlyList<string> UnusedKeys { get; init; } = [];

    /// <summary>Keys on the fields that you didn't send.</summary>
    public IReadOnlyList<string> MissingKeys { get; init; } = [];

    /// <summary>Values that couldn't go in their field, such as "maybe" for a checkbox. Those fields keep their default.</summary>
    public IReadOnlyList<PrefillError> Errors { get; init; } = [];

    /// <summary>Values that went in their field but don't fit its format, range, mask, pattern, or character limit.</summary>
    public IReadOnlyList<PrefillError> FormatProblems { get; init; } = [];

    /// <summary>Likely corrections for unused keys.</summary>
    public IReadOnlyList<PrefillHint> Hints { get; init; } = [];

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
