using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for timestamp fields (the js-sdk ITimestampFieldConfig).</summary>
public sealed record TimestampFieldConfig : FieldConfig
{
    /// <summary>Creates settings for a timestamp field.</summary>
    public TimestampFieldConfig()
    {
        Type = FieldType.Timestamp;
    }

    /// <summary>Print the time along with the date. Defaults to true.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IncludeTime { get; init; }

    /// <summary>How the date is printed; see <see cref="FieldDateFormat"/>. Defaults to yyyy-MM-dd.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }
}
