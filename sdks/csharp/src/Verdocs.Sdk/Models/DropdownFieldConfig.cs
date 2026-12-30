using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for dropdown fields (the js-sdk IDropdownFieldConfig).</summary>
public sealed record DropdownFieldConfig : FieldConfig
{
    /// <summary>Creates settings for a dropdown field.</summary>
    public DropdownFieldConfig()
    {
        Type = FieldType.Dropdown;
    }

    /// <summary>Print the chosen option's id or its label. Defaults to id.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Stamp { get; init; }
}
