using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for date fields (the js-sdk IDateFieldConfig).</summary>
public sealed record DateFieldConfig : FieldConfig
{
    /// <summary>Creates settings for a date field.</summary>
    public DateFieldConfig()
    {
        Type = FieldType.Date;
    }

    /// <summary>Which dates the signer may choose, relative to today: any, past, or future.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Allowed { get; init; }

    /// <summary>The earliest date the signer may choose: a date like "2026-01-01", or "today" moved by days, weeks, months, or years, like "today-30d".</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Min { get; init; }

    /// <summary>The latest date the signer may choose, in the same form as Min, like "today-18y" for someone 18 or older.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Max { get; init; }

    /// <summary>Fill in today's date when the signer opens the envelope.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StartsToday { get; init; }

    /// <summary>How the date is shown and printed; see <see cref="FieldDateFormat"/>. Defaults to MM/dd/yyyy.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Format { get; init; }
}
