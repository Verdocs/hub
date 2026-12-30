using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// How a text field's value fits its box when stamped (the js-sdk IFieldTextFit). Without it,
/// text prints at 11 points and runs over.
/// </summary>
public sealed record FieldTextFit
{
    /// <summary>The size stamping starts at, in points.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxFontSize { get; init; }

    /// <summary>The smallest size stamping shrinks to, in points.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MinFontSize { get; init; }

    /// <summary>What happens to text that still doesn't fit at the smallest size: truncate, ellipsize, or overflow.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Overflow { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
