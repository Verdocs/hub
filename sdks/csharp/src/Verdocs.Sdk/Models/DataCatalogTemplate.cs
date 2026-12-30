using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>A template that uses a data key, as <see cref="DataCatalogChange.Templates"/> lists it.</summary>
public sealed record DataCatalogTemplate
{
    /// <summary>The template's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The template's name.</summary>
    public string Name { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
