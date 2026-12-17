using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>How strictly an envelope create treats its prefill data (the js-sdk IPrefillOptions).</summary>
public sealed record PrefillOptions
{
    /// <summary>
    /// Reject the request, creating nothing, when a key goes unused, a value doesn't fit its
    /// field or its field's format, or the key for a read-only field is missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Strict { get; init; }

    /// <summary>
    /// With Strict, keys that no field uses are still listed in unused_keys but don't reject the
    /// request. Useful when the prefill data is a larger record than the template needs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IgnoreUnused { get; init; }
}
