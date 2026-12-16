namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="DateFieldConfig.Format"/> and
/// <see cref="TimestampFieldConfig.Format"/> (the js-sdk TFieldDateFormat union): how a date
/// or timestamp field shows and prints its date. Date fields still store MM/dd/yyyy whatever
/// the format. Properties stay typed as string so an unknown future value never breaks
/// deserialization.
/// </summary>
public static class FieldDateFormat
{
    /// <summary>12/31/2026. The default for date fields.</summary>
    public const string MonthDayYear = "MM/dd/yyyy";

    /// <summary>31/12/2026.</summary>
    public const string DayMonthYear = "dd/MM/yyyy";

    /// <summary>2026-12-31. The default for timestamp fields.</summary>
    public const string Iso = "yyyy-MM-dd";

    /// <summary>December 31, 2026.</summary>
    public const string LongMonthDayYear = "MMMM d, yyyy";

    /// <summary>31 December 2026.</summary>
    public const string LongDayMonthYear = "d MMMM yyyy";
}
