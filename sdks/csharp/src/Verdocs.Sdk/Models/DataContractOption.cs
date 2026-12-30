using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>One accepted value for a choice data key (the js-sdk IDataContractOption).</summary>
public sealed record DataContractOption
{
    /// <summary>What to send in prefill data. The label is accepted too.</summary>
    public string Value { get; init; } = null!;

    /// <summary>What the signer sees for this choice.</summary>
    public string Label { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
