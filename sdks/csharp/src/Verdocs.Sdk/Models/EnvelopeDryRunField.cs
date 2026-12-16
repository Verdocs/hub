using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>One field a previewed envelope would include, with the value it would start with.</summary>
public sealed record EnvelopeDryRunField
{
    /// <summary>The field's name.</summary>
    public string Name { get; init; } = null!;

    /// <summary>The role that fills it.</summary>
    public string RoleName { get; init; } = null!;

    /// <summary>The field type; see <see cref="FieldType"/>.</summary>
    public string Type { get; init; } = null!;

    /// <summary>The field's data key, if it has one.</summary>
    public string? DataKey { get; init; }

    /// <summary>The value the field would start with.</summary>
    public string? Value { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
