namespace Verdocs.Models;

/// <summary>
/// The earliest and latest days a date field allows, as
/// <see cref="Helpers.Validators.GetDateFieldLimits"/> works them out.
/// </summary>
public sealed record DateFieldLimits
{
    /// <summary>The earliest allowed day as YYYY-MM-DD, or null when the field has no lower limit.</summary>
    public string? Min { get; init; }

    /// <summary>The latest allowed day as YYYY-MM-DD, or null when the field has no upper limit.</summary>
    public string? Max { get; init; }
}
