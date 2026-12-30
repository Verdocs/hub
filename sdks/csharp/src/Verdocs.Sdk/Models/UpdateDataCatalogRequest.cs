using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// Changes for <see cref="Resources.DataCatalogs.UpdateAsync"/> (the js-sdk
/// IUpdateDataCatalogRequest). Properties left null are not sent and stay as they are.
/// </summary>
public sealed record UpdateDataCatalogRequest
{
    /// <summary>The catalog's name.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>What the catalog is for.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; init; }

    /// <summary>private, or shared to make released versions available to every organization below this one.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Sharing { get; init; }
}
