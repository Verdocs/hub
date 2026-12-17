namespace Verdocs.Models;

/// <summary>
/// Known values for a data catalog entry's type (the js-sdk TDataCatalogEntryType union): what
/// a caller sends for the key. Properties stay typed as string so an unknown future value
/// never breaks deserialization.
/// </summary>
public static class DataCatalogEntryType
{
    /// <summary>Any text. The default.</summary>
    public const string Text = "text";

    /// <summary>An ISO 8601 date.</summary>
    public const string Date = "date";

    /// <summary>True or false.</summary>
    public const string Boolean = "boolean";

    /// <summary>One of a fixed set of choices, listed in the entry's options.</summary>
    public const string Choice = "choice";
}
