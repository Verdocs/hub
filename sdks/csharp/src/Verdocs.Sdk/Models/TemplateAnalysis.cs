using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A model's suggested cleanup of a template's fields (the js-sdk ITemplateAnalysis). Lists
/// leave out <see cref="Result"/>; <see cref="Resources.Templates.GetAnalysisAsync"/> includes
/// it once the analysis is complete.
/// </summary>
public sealed record TemplateAnalysis
{
    /// <summary>The analysis ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The template analyzed.</summary>
    public string TemplateId { get; init; } = null!;

    /// <summary>The organization that owns the template.</summary>
    public string OrganizationId { get; init; } = null!;

    /// <summary>Who asked for the analysis.</summary>
    public string? ProfileId { get; init; }

    /// <summary>Poll until this is complete or failed; see <see cref="TemplateAnalysisStatus"/>.</summary>
    public string Status { get; init; } = null!;

    /// <summary>The model that ran it.</summary>
    public string Model { get; init; } = null!;

    /// <summary>The effort level it ran at.</summary>
    public string Effort { get; init; } = null!;

    /// <summary>Pages to analyze: those with fields, or every page when the template has none.</summary>
    public int PagesTotal { get; init; }

    /// <summary>Pages finished so far, including any that failed.</summary>
    public int PagesDone { get; init; }

    /// <summary>The suggestions per page, once complete. Only <see cref="Resources.Templates.GetAnalysisAsync"/> includes them.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TemplateAnalysisResult? Result { get; init; }

    /// <summary>Token totals across every page.</summary>
    public TemplateAnalysisUsage? Usage { get; init; }

    /// <summary>What went wrong, when any page failed.</summary>
    public string? Error { get; init; }

    /// <summary>When the analysis finished.</summary>
    public DateTimeOffset? CompletedAt { get; init; }

    /// <summary>When the analysis was requested.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the analysis last changed.</summary>
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
