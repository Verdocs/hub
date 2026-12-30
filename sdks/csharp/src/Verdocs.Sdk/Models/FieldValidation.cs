using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A regular expression a text field's whole value has to match (the js-sdk IFieldValidation).</summary>
public sealed record FieldValidation
{
    /// <summary>The JavaScript regular expression.</summary>
    public required string Pattern { get; init; }

    /// <summary>What the signer sees when the value doesn't match.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Message { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
