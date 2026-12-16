using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A finished analysis's suggestions (the result of the js-sdk ITemplateAnalysis).</summary>
public sealed record TemplateAnalysisResult
{
    /// <summary>The suggestions, one entry per analyzed page.</summary>
    public IReadOnlyList<TemplateAnalysisPage> Pages { get; init; } = [];

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
