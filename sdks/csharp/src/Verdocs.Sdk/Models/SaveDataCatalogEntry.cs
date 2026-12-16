using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// One entry for <see cref="Resources.DataCatalogs.SaveEntriesAsync"/> or a new catalog's
/// starting entries (the js-sdk ISaveDataCatalogEntry). Entries are matched by key.
/// </summary>
public sealed record SaveDataCatalogEntry
{
    /// <summary>Letters, digits, "_", and "-", with "." between levels, such as "applicant.full_name".</summary>
    public required string Key { get; init; }

    /// <summary>What template owners see for this key.</summary>
    public required string Label { get; init; }

    /// <summary>What a caller sends for this key; see <see cref="DataCatalogEntryType"/>. Defaults to text. A choice needs options.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Type { get; init; }

    /// <summary>What the value is.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>An example value.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Example { get; init; }

    /// <summary>For a choice, the accepted values.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DataCatalogOption>? Options { get; init; }

    /// <summary>Keeps the example out of MCP answers and AI prompts. Defaults to false.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Sensitive { get; init; }
}
