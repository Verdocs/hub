using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A prefill value that didn't fit its field (the js-sdk IPrefillError).</summary>
public sealed record PrefillError
{
    /// <summary>The data key whose value didn't fit.</summary>
    public string Key { get; init; } = null!;

    /// <summary>The field the value didn't fit, when there is one.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Field { get; init; }

    /// <summary>What was wrong, such as "Expected an ISO 8601 date".</summary>
    public string Message { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
