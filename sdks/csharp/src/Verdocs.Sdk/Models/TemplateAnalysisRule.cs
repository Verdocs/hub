using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Fields the form only wants filled depending on another answer (the js-sdk ITemplateAnalysisRule).</summary>
public sealed record TemplateAnalysisRule
{
    /// <summary>The fields that depend on the answer.</summary>
    public IReadOnlyList<string> TargetNames { get; init; } = [];

    /// <summary>The api_name of the controlling group, or of a single controlling checkbox.</summary>
    public string WhenGroup { get; init; } = null!;

    /// <summary>The member value that turns the fields on, or "checked".</summary>
    public string WhenValue { get; init; } = null!;

    /// <summary>The form wording behind the rule, in a few words.</summary>
    public string Reason { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
