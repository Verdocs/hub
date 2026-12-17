using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// How a number field shows its value (the js-sdk IFieldNumberFormat). The stored value is
/// always a plain number like 12450.5; <see cref="Helpers.Validators.FormatFieldNumber"/> and
/// <see cref="Helpers.Validators.ParseFieldNumber"/> convert between the two.
/// </summary>
public sealed record FieldNumberFormat
{
    /// <summary>Show the value as a number, currency, or percent; see <see cref="FieldNumberStyle"/>.</summary>
    public required string Style { get; init; }

    /// <summary>The locale to format with, like "de-DE". Defaults to en-US.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Locale { get; init; }

    /// <summary>The ISO 4217 code for currency, like "USD". Defaults to USD.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; init; }

    /// <summary>Decimal places to show.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Decimals { get; init; }

    /// <summary>The smallest number the signer may enter.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Min { get; init; }

    /// <summary>The largest number the signer may enter.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? Max { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
