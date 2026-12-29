namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="Recipient.SignatureLevel"/> and <see cref="Role.SignatureLevel"/>.
/// "advanced" (AES) and "qualified" (QES) recipients finish by signing every document through
/// eID Easy once all recipients have submitted. "advanced" needs the organization's
/// signature_level entitlement, and "qualified" needs signature_level or qes_sandbox. Properties
/// stay typed as string so an unknown future value never breaks deserialization.
/// </summary>
public static class RecipientSignatureLevel
{
    /// <summary>A standard Verdocs electronic signature.</summary>
    public const string Simple = "simple";

    /// <summary>An advanced electronic signature (AES) through eID Easy.</summary>
    public const string Advanced = "advanced";

    /// <summary>A qualified electronic signature (QES) through eID Easy.</summary>
    public const string Qualified = "qualified";
}
