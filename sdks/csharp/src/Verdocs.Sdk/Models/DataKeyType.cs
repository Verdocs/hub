namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="DataContractKey.Type"/> (the js-sdk TDataKeyType union): what a
/// caller sends for a data key. Properties stay typed as string so an unknown future value
/// never breaks deserialization.
/// </summary>
public static class DataKeyType
{
    /// <summary>Any text.</summary>
    public const string Text = "text";

    /// <summary>An ISO 8601 date.</summary>
    public const string Date = "date";

    /// <summary>True or false.</summary>
    public const string Boolean = "boolean";

    /// <summary>One of the key's options.</summary>
    public const string Choice = "choice";

    /// <summary>The key's fields disagree about its type.</summary>
    public const string Mixed = "mixed";
}
