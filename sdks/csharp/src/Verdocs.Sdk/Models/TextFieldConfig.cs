using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Settings for textbox and textarea fields (the js-sdk ITextFieldConfig).</summary>
public sealed record TextFieldConfig : FieldConfig
{
    /// <summary>Creates text field settings for a textbox. Set <see cref="FieldConfig.Type"/> to textarea for a textarea field.</summary>
    public TextFieldConfig()
    {
        Type = FieldType.Textbox;
    }

    /// <summary>The most characters a signer may enter. Leave it out to fit the box.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxLength { get; init; }

    /// <summary>Converts what the signer types to upper or lower case; see <see cref="FieldTextCase"/>.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TextCase { get; init; }

    /// <summary>A pattern the value has to match.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FieldValidation? Validation { get; init; }

    /// <summary>An input mask where each "_" is a character the signer types, like "(___) ___-____".</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InputMask { get; init; }

    /// <summary>Shows the value as a number, currency, or percent.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FieldNumberFormat? Number { get; init; }

    /// <summary>How the value fits its box when stamped.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FieldTextFit? Fit { get; init; }

    /// <summary>Lines the value up with the left, center, or right of its box. Without it, values line up on the left.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Align { get; init; }
}
