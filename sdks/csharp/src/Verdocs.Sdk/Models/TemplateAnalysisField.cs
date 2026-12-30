using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A suggested cleanup of one template field (the js-sdk ITemplateAnalysisField).</summary>
public sealed record TemplateAnalysisField
{
    /// <summary>The template field this suggestion describes.</summary>
    public string Name { get; init; } = null!;

    /// <summary>A snake_case name suited to prefill data and webhook payloads.</summary>
    public string ApiName { get; init; } = null!;

    /// <summary>What the person filling the form would call it, in sentence case.</summary>
    public string Label { get; init; } = null!;

    /// <summary>The field type that best fits what the form asks for; see <see cref="FieldType"/>.</summary>
    public string Type { get; init; } = null!;

    /// <summary>A validator that clearly applies (email, phone, url, postal_code, number, or ssn), or none.</summary>
    public string Format { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
