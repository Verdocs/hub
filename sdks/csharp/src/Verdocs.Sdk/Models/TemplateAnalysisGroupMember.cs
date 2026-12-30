using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>One field that answers a grouped question, with the value it stands for.</summary>
public sealed record TemplateAnalysisGroupMember
{
    /// <summary>The template field.</summary>
    public string Name { get; init; } = null!;

    /// <summary>The answer the field stands for.</summary>
    public string Value { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
