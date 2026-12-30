using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for checkbox fields (the js-sdk ICheckboxFieldConfig).</summary>
public sealed record CheckboxFieldConfig : FieldConfig
{
    /// <summary>Creates settings for a checkbox field.</summary>
    public CheckboxFieldConfig()
    {
        Type = FieldType.Checkbox;
    }

    /// <summary>The mark for a checked box: check or x. Defaults to check.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Image { get; init; }

    /// <summary>Print an empty box when unchecked. Defaults to true.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StampUnchecked { get; init; }
}
