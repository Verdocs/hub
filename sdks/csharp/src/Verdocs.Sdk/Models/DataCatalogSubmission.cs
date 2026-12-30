using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A request to list one released version of a catalog in the public marketplace, and Verdocs'
/// decision on it (the js-sdk IDataCatalogSubmission).
/// </summary>
public sealed record DataCatalogSubmission
{
    /// <summary>The submission's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The catalog submitted.</summary>
    public string CatalogId { get; init; } = null!;

    /// <summary>The released version under review.</summary>
    public int Version { get; init; }

    /// <summary>Where the submission stands; see <see cref="DataCatalogSubmissionStatus"/>.</summary>
    public string Status { get; init; } = null!;

    /// <summary>What the submitter wanted reviewers to know.</summary>
    public string? Notes { get; init; }

    /// <summary>The profile that submitted it.</summary>
    public string? SubmittedBy { get; init; }

    /// <summary>When Verdocs decided.</summary>
    public DateTimeOffset? ReviewedAt { get; init; }

    /// <summary>The reason for a rejection.</summary>
    public string? ReviewNotes { get; init; }

    /// <summary>When the submission was made.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the submission last changed.</summary>
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
