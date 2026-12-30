using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// Feedback for <see cref="Resources.Templates.SendFeedbackAsync"/> (the js-sdk
/// ITemplateFeedbackRequest). Only <see cref="Comments"/> is required; the rest describe where
/// the sender was when they wrote it.
/// </summary>
public sealed record TemplateFeedbackRequest
{
    /// <summary>The feedback, up to 4000 characters.</summary>
    public required string Comments { get; init; }

    /// <summary>The part of the app the feedback came from, such as "field-suggestions". Up to 64 characters.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Source { get; init; }

    /// <summary>The page the sender was viewing (1-based).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Page { get; init; }

    /// <summary>Total pages in the template's documents.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageCount { get; init; }

    /// <summary>How far down the document the sender had scrolled, from 0 to 100.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? ScrollPercent { get; init; }

    /// <summary>Viewport size, such as "1440x900".</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Viewport { get; init; }

    /// <summary>Screen size, such as "2560x1440".</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Screen { get; init; }

    /// <summary>Zoom level of the document view, such as 1.25.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Zoom { get; init; }

    /// <summary>The sender's language, such as "en-US".</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Language { get; init; }

    /// <summary>URL of the page the feedback came from.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url { get; init; }
}
