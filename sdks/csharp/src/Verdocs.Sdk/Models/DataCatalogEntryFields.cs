using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A data catalog entry's content, as released versions freeze it and update reviews compare
/// it (the js-sdk IDataCatalogEntryFields).
/// </summary>
public sealed record DataCatalogEntryFields
{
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

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
