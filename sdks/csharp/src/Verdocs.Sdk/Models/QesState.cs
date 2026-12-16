namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="QesStateResponse.QesState"/> (the js-sdk TQesState union):
/// where a qualified recipient stands in an envelope's QES phase, which starts once every
/// recipient has submitted. Properties stay typed as string so an unknown future value never
/// breaks deserialization.
/// </summary>
public static class QesState
{
    /// <summary>Waiting for their turn.</summary>
    public const string Waiting = "waiting";

    /// <summary>Ready to sign with their eID.</summary>
    public const string Ready = "ready";

    /// <summary>Mid-session on eID Easy.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Signed.</summary>
    public const string Signed = "signed";
}
