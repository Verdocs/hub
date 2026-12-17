using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A user's saved preferences (the js-sdk IUserPreferences). Verdocs apps read the keys modeled
/// here; your own apps may store others, which land in <see cref="AdditionalData"/>.
/// </summary>
public sealed record UserPreferences
{
    /// <summary>The template builder to show: build for verdocs-build (the default) or builder for verdocs-builder.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TemplateBuilder { get; init; }

    /// <summary>Draw Builder fields in high contrast. Unset follows the browser's own contrast setting.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HighContrast { get; init; }

    /// <summary>Every other saved preference, by key.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
