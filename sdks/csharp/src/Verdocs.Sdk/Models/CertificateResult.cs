namespace Verdocs.Models;

/// <summary>
/// Known values for the certificate_result query parameter eID Easy adds to the return URL passed
/// to <see cref="Resources.Recipients.StartCertificateSessionAsync"/>. "signed" means eID Easy
/// finished, not that the signature is confirmed: check
/// <see cref="Resources.Recipients.GetCertificateStateAsync"/> for that.
/// </summary>
public static class CertificateResult
{
    /// <summary>The signer finished on eID Easy.</summary>
    public const string Signed = "signed";

    /// <summary>eID Easy reported a failure.</summary>
    public const string Fail = "fail";

    /// <summary>The signer canceled on eID Easy.</summary>
    public const string Cancel = "cancel";
}
