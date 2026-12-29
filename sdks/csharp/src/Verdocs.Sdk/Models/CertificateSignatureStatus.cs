namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="CertificateSignature.Status"/>. Properties stay typed as string so
/// an unknown future value never breaks deserialization.
/// </summary>
public static class CertificateSignatureStatus
{
    /// <summary>Sent to eID Easy and waiting for the signer. A signer has at most one prepared attempt at a time.</summary>
    public const string Prepared = "prepared";

    /// <summary>The signer signed and the signed documents were stored.</summary>
    public const string Signed = "signed";

    /// <summary>The attempt failed; <see cref="CertificateSignature.Error"/> holds a <see cref="CertificateErrorReason"/>.</summary>
    public const string Failed = "failed";

    /// <summary>Replaced by a newer attempt when the signer started another eID Easy session.</summary>
    public const string Canceled = "canceled";

    /// <summary>For attempts whose eID Easy session expired. The API doesn't set it yet.</summary>
    public const string Expired = "expired";
}
