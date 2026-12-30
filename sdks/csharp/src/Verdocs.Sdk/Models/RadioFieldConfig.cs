using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for radio button fields (the js-sdk IRadioFieldConfig).</summary>
public sealed record RadioFieldConfig : FieldConfig
{
    /// <summary>Creates settings for a radio button field.</summary>
    public RadioFieldConfig()
    {
        Type = FieldType.Radio;
    }

    /// <summary>Print an empty circle for options that weren't chosen. Defaults to false.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StampUnselected { get; init; }
}
