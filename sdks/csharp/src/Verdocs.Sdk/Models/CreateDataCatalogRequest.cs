using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A new catalog for <see cref="Resources.DataCatalogs.CreateAsync"/> (the js-sdk
/// ICreateDataCatalogRequest). Send one of <see cref="Import"/>, <see cref="Entries"/>, or
/// <see cref="FromCatalogId"/>, or none of them for an empty catalog.
/// </summary>
public sealed record CreateDataCatalogRequest
{
    /// <summary>Required unless importing from the marketplace, where it defaults to the source's name.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>What the catalog is for.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>Create the catalog's entries from a JSON sample, schema, or CSV header row.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DataCatalogImport? Import { get; init; }

    /// <summary>The entries to start with, such as keys reviewed after parsing an import yourself.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SaveDataCatalogEntry>? Entries { get; init; }

    /// <summary>Import a copy of a marketplace catalog's newest version.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FromCatalogId { get; init; }
}
