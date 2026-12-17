using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>The data a template's fields can be filled with (the js-sdk IDataContract).</summary>
public sealed record DataContract
{
    /// <summary>The template this contract describes.</summary>
    public string TemplateId { get; init; } = null!;

    /// <summary>Changes only when the keys, their types, whether they're needed, or their options change.</summary>
    public string ContractHash { get; init; } = null!;

    /// <summary>Every data key the template's fields use, sorted by key.</summary>
    public IReadOnlyList<DataContractKey> Keys { get; init; } = [];

    /// <summary>A JSON Schema for the prefill data this template accepts.</summary>
    public JsonElement JsonSchema { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
