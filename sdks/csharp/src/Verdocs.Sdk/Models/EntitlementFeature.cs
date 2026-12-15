namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="Entitlement.Feature"/> (the js-sdk TEntitlement union; renamed
/// here to avoid clashing with the <see cref="Entitlement"/> record). Properties stay typed as
/// string so an unknown future value never breaks deserialization.
/// </summary>
public static class EntitlementFeature
{
    /// <summary>Envelope creation.</summary>
    public const string Envelope = "envelope";

    /// <summary>Knowledge-based recipient authentication.</summary>
    public const string KbaAuth = "kba_auth";

    /// <summary>Passcode recipient authentication.</summary>
    public const string PasscodeAuth = "passcode_auth";

    /// <summary>SMS one-time-code recipient authentication.</summary>
    public const string SmsAuth = "sms_auth";

    /// <summary>Combined knowledge-based and ID recipient authentication.</summary>
    public const string KbaIdAuth = "kba_id_auth";

    /// <summary>ID-based recipient verification.</summary>
    public const string IdAuth = "id_auth";

    /// <summary>Custom signing disclaimer text.</summary>
    public const string CustomDisclaimer = "custom_disclaimer";

    /// <summary>Advanced (AES) and qualified (QES) signatures through eID Easy.</summary>
    public const string SignatureLevel = "signature_level";

    /// <summary>Qualified (QES) signatures on eID Easy's sandbox, for testing.</summary>
    public const string QesSandbox = "qes_sandbox";
}
