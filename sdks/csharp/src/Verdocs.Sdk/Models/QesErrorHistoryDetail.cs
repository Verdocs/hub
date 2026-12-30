using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// The event_detail of a recipient:qes_error history entry (the js-sdk IQesErrorHistoryDetail).
/// The API stores it as a JSON string; parse <see cref="EnvelopeHistory.EventDetail"/> into this.
/// </summary>
public sealed record QesErrorHistoryDetail
{
    /// <summary>Why the attempt failed; see <see cref="QesErrorReason"/>.</summary>
    public string Reason { get; init; } = null!;

    /// <summary>For not_qualified, the level eID Easy reported instead.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SignatureLevel { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
