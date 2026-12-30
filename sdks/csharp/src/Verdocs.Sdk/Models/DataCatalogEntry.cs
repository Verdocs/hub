using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// One key in a data catalog (the js-sdk IDataCatalogEntry). The content fields match
/// <see cref="DataCatalogEntryFields"/>; records here are sealed, so they're repeated rather
/// than inherited.
/// </summary>
public sealed record DataCatalogEntry
{
    /// <summary>The entry's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The catalog the entry belongs to.</summary>
    public string CatalogId { get; init; } = null!;

    /// <summary>Matches the data_key on template and envelope fields, such as "applicant.full_name".</summary>
    public string Key { get; init; } = null!;

    /// <summary>What template owners see for this key, such as "Applicant name".</summary>
    public string Label { get; init; } = null!;

    /// <summary>What a caller sends for this key; see <see cref="DataCatalogEntryType"/>.</summary>
    public string Type { get; init; } = null!;

    /// <summary>What the value is.</summary>
    public string? Description { get; init; }

    /// <summary>An example value, real or made up, as the organization chose.</summary>
    public string? Example { get; init; }

    /// <summary>For a choice, the accepted values.</summary>
    public IReadOnlyList<DataCatalogOption>? Options { get; init; }

    /// <summary>Keeps the example out of MCP answers and AI prompts.</summary>
    public bool Sensitive { get; init; }

    /// <summary>"active" entries can be used; "proposed" entries wait for an admin to approve them.</summary>
    public string Status { get; init; } = null!;

    /// <summary>The profile that proposed the entry, if a member did.</summary>
    public string? ProposedBy { get; init; }

    /// <summary>For an entry imported from the marketplace, the source's version of it, used to review updates.</summary>
    public DataCatalogEntryFields? SourceEntry { get; init; }

    /// <summary>When the entry was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the entry last changed.</summary>
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
