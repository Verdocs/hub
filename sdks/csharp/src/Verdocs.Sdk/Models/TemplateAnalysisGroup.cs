using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Fields that answer one question (the js-sdk ITemplateAnalysisGroup).</summary>
public sealed record TemplateAnalysisGroup
{
    /// <summary>A snake_case name for the question.</summary>
    public string ApiName { get; init; } = null!;

    /// <summary>The question, as the form asks it.</summary>
    public string Label { get; init; } = null!;

    /// <summary>radio when one answer applies, checkbox_set for "check all that apply".</summary>
    public string Kind { get; init; } = null!;

    /// <summary>The fields that answer it, each with the value it stands for.</summary>
    public IReadOnlyList<TemplateAnalysisGroupMember> Members { get; init; } = [];

    /// <summary>Why the model grouped them, in a few words.</summary>
    public string Reason { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
