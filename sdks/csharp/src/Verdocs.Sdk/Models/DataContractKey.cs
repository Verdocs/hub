using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>One data key a template's fields read (the js-sdk IDataContractKey).</summary>
public sealed record DataContractKey
{
    /// <summary>The data key, such as "applicant.full_name".</summary>
    public string Key { get; init; } = null!;

    /// <summary>What to send for it; see <see cref="DataKeyType"/>.</summary>
    public string Type { get; init; } = null!;

    /// <summary>How many fields on the template use this key.</summary>
    public int Placements { get; init; }

    /// <summary>True when one of its fields is read-only, so the signer can't supply the value.</summary>
    public bool Needed { get; init; }

    /// <summary>For choices, the values that are accepted.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DataContractOption>? Options { get; init; }

    /// <summary>Whether the key is a live entry in the template organization's data catalog.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? InCatalog { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
