using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// Where a new catalog's entries come from (the js-sdk IDataCatalogImport): a sample payload
/// (nested objects become dotted keys), a JSON Schema, or a CSV header row (each column becomes
/// a text key).
/// </summary>
public sealed record DataCatalogImport
{
    /// <summary>json_sample, json_schema, or csv_header.</summary>
    public required string Format { get; init; }

    /// <summary>
    /// The sample or schema, as any object the serializer can write (a dictionary, a JsonElement
    /// or JsonNode, or your own type) or as a JSON string. A CSV header row is a string, and only
    /// its first line is read.
    /// </summary>
    public required object Content { get; init; }

    /// <summary>Use the sample's values (or the schema's examples) as entry examples. Defaults to true.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? KeepExamples { get; init; }
}
