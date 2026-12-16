using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for signature and initial fields (the js-sdk ISignatureFieldConfig).</summary>
public sealed record SignatureFieldConfig : FieldConfig
{
    /// <summary>Creates settings for a signature field. Set <see cref="FieldConfig.Type"/> to initial for an initial field.</summary>
    public SignatureFieldConfig()
    {
        Type = FieldType.Signature;
    }

    /// <summary>What prints under the signature.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SignatureStamp? Stamp { get; init; }
}
