namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="CertificateStateResponse.CertificateState"/>: where an "advanced" or
/// "qualified" recipient stands in the envelope's AES/QES phase, which starts once every recipient
/// has submitted. All "advanced" signers go first, then all "qualified" signers.
/// </summary>
public static class CertificateState
{
    /// <summary>Other recipients still have to submit or sign first.</summary>
    public const string Waiting = "waiting";

    /// <summary>The signer can start their eID Easy session.</summary>
    public const string Ready = "ready";

    /// <summary>The signer started an eID Easy session that hasn't been confirmed yet.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The signer's AES/QES is confirmed.</summary>
    public const string Signed = "signed";
}
