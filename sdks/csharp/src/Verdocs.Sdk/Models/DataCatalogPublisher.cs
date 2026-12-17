using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>The organization that publishes a marketplace catalog (the publisher of the js-sdk IDataCatalogListing).</summary>
public sealed record DataCatalogPublisher
{
    /// <summary>The organization's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The organization's name.</summary>
    public string Name { get; init; } = null!;

    /// <summary>The organization's logo, if it has one.</summary>
    public string? LogoUrl { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
