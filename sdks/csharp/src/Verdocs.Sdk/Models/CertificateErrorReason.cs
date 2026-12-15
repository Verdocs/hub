namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="CertificateErrorHistoryDetail.Reason"/>: why an AES/QES attempt
/// failed. Properties stay typed as string so an unknown future value never breaks deserialization.
/// </summary>
public static class CertificateErrorReason
{
    /// <summary>eID Easy rejected the documents, so the signer never reached its page.</summary>
    public const string PrepareFailed = "prepare_failed";

    /// <summary>The signer signed, but at a lower level than the recipient requires.</summary>
    public const string NotQualified = "not_qualified";

    /// <summary>The signed documents couldn't be retrieved after every retry.</summary>
    public const string DownloadFailed = "download_failed";
}
