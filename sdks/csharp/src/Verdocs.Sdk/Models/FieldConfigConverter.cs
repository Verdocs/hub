using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// Picks the <see cref="FieldConfig"/> subtype from the config's own type property. We don't
/// use System.Text.Json's built-in polymorphism because one subtype answers to two
/// discriminators (textbox and textarea, signature and initial), the discriminator is also a
/// real property callers read, and an unknown type has to fall back to the base record
/// instead of failing the whole response.
/// </summary>
internal sealed class FieldConfigConverter : JsonConverter<FieldConfig>
{
    // The attribute on FieldConfig is not inherited, so subtypes serialize with the default
    // object converter and calling back into the serializer for them cannot recurse.
    public override bool CanConvert(Type typeToConvert) => typeToConvert == typeof(FieldConfig);

    public override FieldConfig? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw new JsonException("A field config must be a JSON object.");
        }

        var type = root.TryGetProperty("type", out var typeElement) && typeElement.ValueKind == JsonValueKind.String
            ? typeElement.GetString()
            : null;

        Type? subtype = type switch
        {
            FieldType.Textbox or FieldType.Textarea => typeof(TextFieldConfig),
            FieldType.Signature or FieldType.Initial => typeof(SignatureFieldConfig),
            FieldType.Date => typeof(DateFieldConfig),
            FieldType.Timestamp => typeof(TimestampFieldConfig),
            FieldType.Checkbox => typeof(CheckboxFieldConfig),
            FieldType.Radio => typeof(RadioFieldConfig),
            FieldType.Dropdown => typeof(DropdownFieldConfig),
            FieldType.Attachment => typeof(AttachmentFieldConfig),
            FieldType.Payment => typeof(PaymentFieldConfig),
            _ => null,
        };

        if (subtype is not null)
        {
            return (FieldConfig?)root.Deserialize(subtype, options);
        }

        var additional = new Dictionary<string, JsonElement>();
        foreach (var property in root.EnumerateObject())
        {
            if (property.Name != "type")
            {
                additional[property.Name] = property.Value.Clone();
            }
        }

        return new FieldConfig { Type = type!, AdditionalData = additional.Count == 0 ? null : additional };
    }

    public override void Write(Utf8JsonWriter writer, FieldConfig value, JsonSerializerOptions options)
    {
        if (value.GetType() != typeof(FieldConfig))
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
            return;
        }

        writer.WriteStartObject();
        if (value.Type is not null)
        {
            writer.WriteString("type", value.Type);
        }

        foreach (var (name, element) in value.AdditionalData ?? [])
        {
            writer.WritePropertyName(name);
            element.WriteTo(writer);
        }

        writer.WriteEndObject();
    }
}
