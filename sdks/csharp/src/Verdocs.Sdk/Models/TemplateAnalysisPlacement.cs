using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A field the model suggests placing on a page that has none (the js-sdk
/// ITemplateAnalysisPlacement). Coordinates match <see cref="CreateFieldRequest"/>'s.
/// </summary>
public sealed record TemplateAnalysisPlacement
{
    /// <summary>The field type; see <see cref="FieldType"/>.</summary>
    public string Type { get; init; } = null!;

    /// <summary>Left edge in PDF points from the left of the page.</summary>
    public double X { get; init; }

    /// <summary>Bottom edge in PDF points from the bottom of the page.</summary>
    public double Y { get; init; }

    /// <summary>Width in PDF points.</summary>
    public double Width { get; init; }

    /// <summary>Height in PDF points.</summary>
    public double Height { get; init; }

    /// <summary>What the person filling the form would call it, in sentence case.</summary>
    public string Label { get; init; } = null!;

    /// <summary>A snake_case name suited to prefill data and webhook payloads.</summary>
    public string ApiName { get; init; } = null!;

    /// <summary>For radio buttons, the name shared by every option of the same question.</summary>
    public string? Group { get; init; }

    /// <summary>Who fills it: one of the template's roles when one fits, otherwise a name read from the page.</summary>
    public string Role { get; init; } = null!;

    /// <summary>How sure the model is that this is a real field, from 0 to 1.</summary>
    public double Confidence { get; init; }

    /// <summary>What on the page suggested the field, in a few words.</summary>
    public string Reason { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
