using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// A field's settings, one shape per field type (the js-sdk TFieldConfig union). Responses
/// deserialize to the subtype that matches <see cref="Type"/>: <see cref="TextFieldConfig"/>,
/// <see cref="SignatureFieldConfig"/>, <see cref="DateFieldConfig"/>,
/// <see cref="TimestampFieldConfig"/>, <see cref="CheckboxFieldConfig"/>,
/// <see cref="RadioFieldConfig"/>, <see cref="DropdownFieldConfig"/>,
/// <see cref="AttachmentFieldConfig"/>, or <see cref="PaymentFieldConfig"/>. A type this SDK
/// doesn't know yet comes back as a plain FieldConfig with its settings in
/// <see cref="AdditionalData"/>, which is why this is an open record rather than an abstract
/// one. Pattern-match on the subtype to read the settings.
///
/// <example>
/// <code>
/// if (field.Config is TextFieldConfig { Number: { } number })
/// {
///     var shown = Validators.FormatFieldNumber(number, field.Value);
/// }
/// </code>
/// </example>
/// </summary>
[JsonConverter(typeof(FieldConfigConverter))]
public record FieldConfig
{
    /// <summary>The field type these settings are for, matching the field's own type; see <see cref="FieldType"/>.</summary>
    [JsonPropertyOrder(-1)]
    public string Type { get; init; } = null!;

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
