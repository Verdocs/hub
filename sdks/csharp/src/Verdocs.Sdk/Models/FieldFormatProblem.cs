namespace Verdocs.Models;

/// <summary>
/// The values <see cref="Helpers.Validators.GetFieldFormatProblem"/> returns (the js-sdk
/// TFieldFormatProblem union): which of a text field's checks a value fails.
/// </summary>
public static class FieldFormatProblem
{
    /// <summary>The value doesn't fit the field's validator, or isn't a number in a number field.</summary>
    public const string Format = "format";

    /// <summary>The number is below the format's min or above its max.</summary>
    public const string Range = "range";

    /// <summary>The value doesn't match the field's input mask.</summary>
    public const string Mask = "mask";

    /// <summary>The value doesn't match the field's validation pattern.</summary>
    public const string Pattern = "pattern";

    /// <summary>The value is longer than the field's character limit.</summary>
    public const string Length = "length";
}
