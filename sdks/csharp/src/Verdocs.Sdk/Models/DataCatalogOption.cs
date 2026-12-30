using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>One accepted value for a choice entry in a data catalog (the js-sdk IDataCatalogOption).</summary>
public sealed record DataCatalogOption
{
    /// <summary>What to send in prefill_data. The label is accepted too.</summary>
    public required string Value { get; init; }

    /// <summary>What the signer sees for this choice.</summary>
    public required string Label { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
