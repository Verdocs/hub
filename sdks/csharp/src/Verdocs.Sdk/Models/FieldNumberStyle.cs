namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="FieldNumberFormat.Style"/> (the js-sdk TFieldNumberStyle
/// union): how a text field shows its number. The stored value is always a plain number like
/// 12450.5. Properties stay typed as string so an unknown future value never breaks
/// deserialization.
/// </summary>
public static class FieldNumberStyle
{
    /// <summary>A plain number with grouping, like 12,450.5.</summary>
    public const string Number = "number";

    /// <summary>A currency amount, like $12,450.50.</summary>
    public const string Currency = "currency";

    /// <summary>A percentage, like 12.5%. The stored value is the percent itself (12.5), not a fraction.</summary>
    public const string Percent = "percent";
}
