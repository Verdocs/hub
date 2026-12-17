namespace Verdocs.Models;

/// <summary>
/// The values a signer can come back from eID Easy with (the js-sdk TQesResult union). The
/// API adds one to the return URL passed to <see cref="Resources.Recipients.StartQesSessionAsync"/>
/// as the qes_result query parameter. Signed means eID Easy finished, not that the signature
/// is confirmed: poll <see cref="Resources.Recipients.GetQesStateAsync"/> for that.
/// </summary>
public static class QesResult
{
    /// <summary>eID Easy finished signing.</summary>
    public const string Signed = "signed";

    /// <summary>Signing failed on eID Easy's page.</summary>
    public const string Fail = "fail";

    /// <summary>The signer canceled on eID Easy's page.</summary>
    public const string Cancel = "cancel";
}
