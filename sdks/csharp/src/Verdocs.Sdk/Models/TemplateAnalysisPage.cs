using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Suggestions for one page of a template document (the js-sdk ITemplateAnalysisPage).</summary>
public sealed record TemplateAnalysisPage
{
    /// <summary>The template document the page belongs to.</summary>
    public string DocumentId { get; init; } = null!;

    /// <summary>The page number, starting at 1.</summary>
    public int Page { get; init; }

    /// <summary>complete, or failed when the model couldn't analyze this page.</summary>
    public string Status { get; init; } = null!;

    /// <summary>Who fills this page, as a short role name such as "Applicant".</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Signer { get; init; }

    /// <summary>One suggestion per field on the page.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TemplateAnalysisField>? Fields { get; init; }

    /// <summary>Radio groups and check-all-that-apply sets.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TemplateAnalysisGroup>? Groups { get; init; }

    /// <summary>Conditional fields.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TemplateAnalysisRule>? Rules { get; init; }

    /// <summary>Fields on the page that have no suggestion.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Missing { get; init; }

    /// <summary>Fields to place, when the template had none.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TemplateAnalysisPlacement>? Placements { get; init; }

    /// <summary>What went wrong, when the page failed.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Error { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
