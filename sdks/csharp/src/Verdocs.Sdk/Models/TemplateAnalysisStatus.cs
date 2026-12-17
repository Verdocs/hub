namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="TemplateAnalysis.Status"/> (the js-sdk TTemplateAnalysisStatus
/// union). Poll until the status is complete or failed. Properties stay typed as string so an
/// unknown future value never breaks deserialization.
/// </summary>
public static class TemplateAnalysisStatus
{
    /// <summary>Waiting to start.</summary>
    public const string Queued = "queued";

    /// <summary>Working through the pages.</summary>
    public const string Running = "running";

    /// <summary>Finished; the suggestions are ready.</summary>
    public const string Complete = "complete";

    /// <summary>The analysis failed; its error says what went wrong.</summary>
    public const string Failed = "failed";
}
