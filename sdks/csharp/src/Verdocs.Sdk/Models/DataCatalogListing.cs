using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A catalog this organization can import from the marketplace (the js-sdk IDataCatalogListing).</summary>
public sealed record DataCatalogListing
{
    /// <summary>The catalog's ID, for <see cref="CreateDataCatalogRequest.FromCatalogId"/>.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The catalog's name.</summary>
    public string Name { get; init; } = null!;

    /// <summary>What the catalog is for.</summary>
    public string? Description { get; init; }

    /// <summary>How it's offered: shared by an organization above this one, or public in the marketplace Verdocs reviews.</summary>
    public string Listing { get; init; } = null!;

    /// <summary>The organization that publishes it.</summary>
    public DataCatalogPublisher Publisher { get; init; } = null!;

    /// <summary>The version this organization can import: the newest release when shared, the approved version when public.</summary>
    public int Version { get; init; }

    /// <summary>When that version was released.</summary>
    public DateTimeOffset? ReleasedAt { get; init; }

    /// <summary>How many keys that version has.</summary>
    public int KeyCount { get; init; }

    /// <summary>Whether this organization already imported it.</summary>
    public bool Imported { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
