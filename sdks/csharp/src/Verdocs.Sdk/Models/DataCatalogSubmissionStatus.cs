namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="DataCatalogSubmission.Status"/> (the js-sdk
/// TDataCatalogSubmissionStatus union). Properties stay typed as string so an unknown future
/// value never breaks deserialization.
/// </summary>
public static class DataCatalogSubmissionStatus
{
    /// <summary>Waiting for Verdocs to review it.</summary>
    public const string Submitted = "submitted";

    /// <summary>Listed in the public marketplace.</summary>
    public const string Approved = "approved";

    /// <summary>Not listed; the submission's review notes say why.</summary>
    public const string Rejected = "rejected";

    /// <summary>Withdrawn by the organization while in review.</summary>
    public const string Withdrawn = "withdrawn";
}
