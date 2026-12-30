using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A frozen, released version of a catalog's live entries (the js-sdk IDataCatalogVersion).</summary>
public sealed record DataCatalogVersion
{
    /// <summary>The version's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The catalog it belongs to.</summary>
    public string CatalogId { get; init; } = null!;

    /// <summary>The version number, starting at 1.</summary>
    public int Version { get; init; }

    /// <summary>The catalog's live entries when the version was released.</summary>
    public IReadOnlyList<DataCatalogEntryFields> Entries { get; init; } = [];

    /// <summary>What changed in this version.</summary>
    public string? Notes { get; init; }

    /// <summary>The profile that released it.</summary>
    public string? ReleasedBy { get; init; }

    /// <summary>When it was released.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
