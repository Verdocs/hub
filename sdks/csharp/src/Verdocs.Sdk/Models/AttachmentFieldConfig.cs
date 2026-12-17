using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for attachment fields (the js-sdk IAttachmentFieldConfig).</summary>
public sealed record AttachmentFieldConfig : FieldConfig
{
    /// <summary>Creates settings for an attachment field.</summary>
    public AttachmentFieldConfig()
    {
        Type = FieldType.Attachment;
    }

    /// <summary>File extensions like ".pdf" or types like "image/*" the signer may upload.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Accept { get; init; }

    /// <summary>The largest file the signer may upload, in megabytes.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? MaxSizeMb { get; init; }

    /// <summary>Print the attachment's name and size on the document. Defaults to true.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? StampCard { get; init; }
}
