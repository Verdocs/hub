using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A data catalog (the js-sdk IDataCatalog): the keys template fields can be bound to with
/// data_key and filled from an envelope's prefill_data. Lists leave out the entries and the
/// submission; <see cref="Resources.DataCatalogs.GetAsync"/> includes them.
/// </summary>
public sealed record DataCatalog
{
    /// <summary>The catalog's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The organization that owns it.</summary>
    public string OrganizationId { get; init; } = null!;

    /// <summary>The catalog's name.</summary>
    public string Name { get; init; } = null!;

    /// <summary>What the catalog is for.</summary>
    public string? Description { get; init; }

    /// <summary>How it started: scratch, import, or marketplace.</summary>
    public string Source { get; init; } = null!;

    /// <summary>For a catalog imported from the marketplace, the catalog it came from.</summary>
    public string? SourceCatalogId { get; init; }

    /// <summary>The source version this catalog was imported or last updated from.</summary>
    public int? SourceVersion { get; init; }

    /// <summary>private, or shared to make released versions available to every organization below this one.</summary>
    public string Sharing { get; init; } = null!;

    /// <summary>The newest released version, 0 until the first release.</summary>
    public int LatestVersion { get; init; }

    /// <summary>The version Verdocs approved for the public marketplace, null when it isn't listed there.</summary>
    public int? PublicVersion { get; init; }

    /// <summary>The newest public marketplace submission (when getting one catalog), null if there's never been one.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DataCatalogSubmission? Submission { get; init; }

    /// <summary>Whether this is the organization's default catalog.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsDefault { get; init; }

    /// <summary>For an imported catalog, whether its source has released a newer version.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? UpdateAvailable { get; init; }

    /// <summary>For a shared or previously released catalog, whether its live entries differ from its latest release.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HasUnreleasedChanges { get; init; }

    /// <summary>How many live entries it has (in lists).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EntryCount { get; init; }

    /// <summary>The entries (when getting one catalog). Members see live entries and their own proposals; admins see every proposal.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<DataCatalogEntry>? Entries { get; init; }

    /// <summary>When the catalog was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the catalog last changed.</summary>
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
