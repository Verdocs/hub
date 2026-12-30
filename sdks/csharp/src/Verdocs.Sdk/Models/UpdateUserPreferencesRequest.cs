using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// Preferences for <see cref="Resources.Users.UpdateMyPreferencesAsync"/> (the js-sdk
/// IUpdateUserPreferencesRequest). The keys sent are merged into the saved preferences, and a
/// key sent as null is removed. The typed properties are left off the wire when null, so to
/// remove one of them (or any other key), put the key in <see cref="Other"/> with a null value.
/// Keys must be lowercase snake_case up to 64 characters, and the whole record must stay under
/// 8 KB.
///
/// <example>
/// <code>
/// await endpoint.Users.UpdateMyPreferencesAsync(new UpdateUserPreferencesRequest
/// {
///     TemplateBuilder = "builder",
///     Other = new Dictionary&lt;string, object?&gt; { ["high_contrast"] = null, ["my_app_theme"] = "dark" },
/// });
/// </code>
/// </example>
/// </summary>
public sealed record UpdateUserPreferencesRequest
{
    /// <summary>The template builder to show: build (verdocs-build, the default) or builder (verdocs-builder).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TemplateBuilder { get; init; }

    /// <summary>Draw Builder fields in high contrast.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HighContrast { get; init; }

    /// <summary>Other keys to save, sent as written. A null value removes that key, including template_builder and high_contrast.</summary>
    [JsonExtensionData]
    public Dictionary<string, object?>? Other { get; init; }
}
