namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="CertificateSignature.Status"/> (the js-sdk
/// TCertificateSignatureStatus union): where one QES attempt on one document stands.
/// Properties stay typed as string so an unknown future value never breaks deserialization.
/// </summary>
public static class CertificateSignatureStatus
{
    /// <summary>The document was handed to eID Easy and is waiting for the signer.</summary>
    public const string Prepared = "prepared";

    /// <summary>The signer signed and the signed document came back.</summary>
    public const string Signed = "signed";

    /// <summary>The attempt failed.</summary>
    public const string Failed = "failed";

    /// <summary>The signer canceled on eID Easy's page.</summary>
    public const string Canceled = "canceled";

    /// <summary>The attempt ran out of time before the signer finished.</summary>
    public const string Expired = "expired";
}
