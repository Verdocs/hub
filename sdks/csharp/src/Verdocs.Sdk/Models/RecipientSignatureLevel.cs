namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="Recipient.SignatureLevel"/>, <see cref="Role.SignatureLevel"/>,
/// <see cref="CreateEnvelopeRecipient.SignatureLevel"/>, and
/// <see cref="CertificateSignature.SignatureLevel"/> (the js-sdk TRecipientSignatureLevel and
/// TRequestableSignatureLevel unions). Recipients and roles are created with
/// <see cref="Simple"/> or <see cref="Qualified"/>; <see cref="Advanced"/> only appears in
/// eID Easy's reports of the signature a signer actually produced. Properties stay typed as
/// string so an unknown future value never breaks deserialization.
/// </summary>
public static class RecipientSignatureLevel
{
    /// <summary>A standard Verdocs signature. The default.</summary>
    public const string Simple = "simple";

    /// <summary>An advanced electronic signature. Reported by eID Easy only; it can't be requested.</summary>
    public const string Advanced = "advanced";

    /// <summary>
    /// A qualified electronic signature (QES): the recipient finishes by signing every document
    /// with their eID once all recipients have submitted. Requires the organization's qes or
    /// qes_sandbox entitlement.
    /// </summary>
    public const string Qualified = "qualified";
}
