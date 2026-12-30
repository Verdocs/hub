using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// For a catalog imported from the marketplace, what applying its source's newest version would
/// change (the js-sdk IDataCatalogUpdate).
/// </summary>
public sealed record DataCatalogUpdate
{
    /// <summary>The source version this catalog is on.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? FromVersion { get; init; }

    /// <summary>The source's newest version.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ToVersion { get; init; }

    /// <summary>What applying the update would change, key by key. Empty when there's nothing to apply.</summary>
    public IReadOnlyList<DataCatalogChange> Changes { get; init; } = [];

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
