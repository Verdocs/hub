using System.Text.Json;
using System.Text.Json.Nodes;
using Verdocs.Models;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>Field configs read into the record that matches their type and write back unchanged.</summary>
public sealed class FieldConfigTests
{
    private static FieldConfig? Read(string json) => JsonSerializer.Deserialize<FieldConfig>(json, VerdocsJson.Options);

    [Fact]
    public void TextboxAndTextarea_ReadAsTextConfigs()
    {
        var textbox = Assert.IsType<TextFieldConfig>(Read("""
            {"type": "textbox", "max_length": 5, "input_mask": "___-__-____",
             "validation": {"pattern": "\\d+", "message": "Digits only"},
             "number": {"style": "currency", "currency": "EUR", "decimals": 2, "max": 1000}}
            """));
        Assert.Equal(5, textbox.MaxLength);
        Assert.Equal("Digits only", textbox.Validation!.Message);
        Assert.Equal(FieldNumberStyle.Currency, textbox.Number!.Style);
        Assert.Equal(1000, textbox.Number.Max);

        var textarea = Assert.IsType<TextFieldConfig>(Read("""{"type": "textarea"}"""));
        Assert.Equal(FieldType.Textarea, textarea.Type);
    }

    [Theory]
    [InlineData("signature", typeof(SignatureFieldConfig))]
    [InlineData("initial", typeof(SignatureFieldConfig))]
    [InlineData("date", typeof(DateFieldConfig))]
    [InlineData("timestamp", typeof(TimestampFieldConfig))]
    [InlineData("checkbox", typeof(CheckboxFieldConfig))]
    [InlineData("radio", typeof(RadioFieldConfig))]
    [InlineData("dropdown", typeof(DropdownFieldConfig))]
    [InlineData("attachment", typeof(AttachmentFieldConfig))]
    [InlineData("payment", typeof(PaymentFieldConfig))]
    public void EachType_ReadsAsItsRecord(string type, Type expected)
    {
        var config = Read("{\"type\": \"" + type + "\"}");
        Assert.IsType(expected, config);
        Assert.Equal(type, config!.Type);
    }

    [Fact]
    public void UnknownTypes_FallBackToTheBaseRecordAndKeepTheirData()
    {
        var config = Read("""{"type": "hologram", "shimmer": 3}""");
        Assert.Equal(typeof(FieldConfig), config!.GetType());
        Assert.Equal("hologram", config.Type);
        Assert.Equal(3, config.AdditionalData!["shimmer"].GetInt32());

        var written = JsonNode.Parse(JsonSerializer.Serialize(config, VerdocsJson.Options))!;
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"type": "hologram", "shimmer": 3}"""), written));
        Assert.Null(Read("null"));
    }

    [Fact]
    public void Configs_RoundTripThroughFields()
    {
        const string json = """
            {"type": "date", "allowed": "past", "min": "today-120y", "max": "today-18y", "format": "MM/DD/YYYY"}
            """;
        var field = new UpdateFieldRequest { Config = Read(json) };
        var written = JsonNode.Parse(JsonSerializer.Serialize(field, VerdocsJson.Options))!;
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(json), written["config"]));

        var text = JsonSerializer.Serialize<FieldConfig>(new TextFieldConfig { MaxLength = 3 }, VerdocsJson.Options);
        Assert.Equal("""{"type":"textbox","max_length":3}""", text);
    }
}
