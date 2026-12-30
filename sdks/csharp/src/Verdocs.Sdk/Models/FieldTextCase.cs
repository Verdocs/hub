namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="TextFieldConfig.TextCase"/> (the js-sdk TFieldTextCase union):
/// how a text field changes the case of what the signer types. Properties stay typed as string
/// so an unknown future value never breaks deserialization.
/// </summary>
public static class FieldTextCase
{
    /// <summary>Upper case.</summary>
    public const string Upper = "upper";

    /// <summary>Lower case.</summary>
    public const string Lower = "lower";
}
