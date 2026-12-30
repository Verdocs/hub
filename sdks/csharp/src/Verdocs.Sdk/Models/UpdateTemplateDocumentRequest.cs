using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// Changes for <see cref="Resources.TemplateDocuments.UpdateAsync"/>. Properties left null are
/// not sent and stay as they are.
/// </summary>
public sealed record UpdateTemplateDocumentRequest
{
    /// <summary>New name for the document.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    /// <summary>New 1-based position for the document. A position past the end moves it last.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Order { get; init; }
}
