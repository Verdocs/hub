using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>What applying an imported catalog's update would do to one key (the js-sdk IDataCatalogChange).</summary>
public sealed record DataCatalogChange
{
    /// <summary>The data key.</summary>
    public string Key { get; init; } = null!;

    /// <summary>added (new upstream), removed (gone upstream), updated (changed upstream, untouched here), or conflict (changed in both).</summary>
    public string Kind { get; init; } = null!;

    /// <summary>This organization's version of the entry.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DataCatalogEntryFields? Local { get; init; }

    /// <summary>The source's new version of the entry.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DataCatalogEntryFields? Source { get; init; }

    /// <summary>For removed and conflicting keys, the templates that use the key.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DataCatalogTemplate>? Templates { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
