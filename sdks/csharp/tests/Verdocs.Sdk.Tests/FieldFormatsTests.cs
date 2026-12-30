using Verdocs.Helpers;
using Verdocs.Models;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>
/// Field formats, number formatting, and date limits, ported from the js-sdk's
/// __tests__/Envelopes/Fields.spec.ts.
/// </summary>
public sealed class FieldFormatsTests
{
    private static EnvelopeField Field(
        string type = FieldType.Textbox,
        string? value = "",
        string? validator = null,
        bool? required = true,
        bool? readOnly = null,
        FieldConfig? config = null) => new()
    {
        EnvelopeId = "env-1",
        DocumentId = "doc-1",
        Name = "f",
        RoleName = "Signer",
        Type = type,
        Value = value,
        Validator = validator,
        Required = required,
        Readonly = readOnly,
        Config = config,
        Page = 1,
    };

    private static EnvelopeField Text(TextFieldConfig config, string? value = "", string? validator = null, bool? required = true) =>
        Field(value: value, validator: validator, required: required, config: config);

    private static EnvelopeField Date(DateFieldConfig config, string value) =>
        Field(type: FieldType.Date, value: value, required: false, config: config);

    [Fact]
    public void KnownFormats_AreEnforcedOnRequiredTextFields()
    {
        Assert.True(Validators.IsFieldValid(Field(validator: "email", value: "jordan@example.com"), []));
        Assert.False(Validators.IsFieldValid(Field(validator: "email", value: "jordan@example"), []));
        Assert.True(Validators.IsFieldValid(Field(validator: "url", value: "https://verdocs.com"), []));
        Assert.False(Validators.IsFieldValid(Field(validator: "url", value: "verdocs"), []));
        Assert.True(Validators.IsFieldFilled(Field(validator: "email", value: " jordan@example.com "), []));
    }

    [Fact]
    public void OptionalFields_StayEmptyButAreCheckedOnceFilled()
    {
        Assert.True(Validators.IsFieldValid(Field(required: false, validator: "email", value: "  "), []));
        Assert.False(Validators.IsFieldValid(Field(required: false, validator: "email", value: "not an email"), []));
        Assert.True(Validators.IsFieldValid(Field(validator: "custom_thing", value: "anything"), []));
        Assert.False(Validators.IsFieldValid(Field(validator: "custom_thing", value: ""), []));
        Assert.True(Validators.IsFieldValid(Text(new TextFieldConfig { InputMask = "___-__-____" }, value: "", required: false), []));
        Assert.False(Validators.IsFieldValid(Text(new TextFieldConfig { InputMask = "___-__-____" }, value: "123-45", required: false), []));
        Assert.True(Validators.IsFieldValid(Field(type: FieldType.Checkbox, required: false, value: "false"), []));
    }

    [Fact]
    public void ReadOnlyFields_AreAlwaysValid()
    {
        Assert.True(Validators.IsFieldValid(Field(required: false, readOnly: true, validator: "email", value: "n/a"), []));
    }

    [Fact]
    public void MasksPatternsAndLength_AreCheckedInOrder()
    {
        var phone = Text(new TextFieldConfig { InputMask = "(___) ___-____" });
        Assert.Null(Validators.GetFieldFormatProblem(phone, "(555) 012-3456"));
        Assert.Equal(FieldFormatProblem.Mask, Validators.GetFieldFormatProblem(phone, "(555) 012-345"));
        Assert.Equal(FieldFormatProblem.Mask, Validators.GetFieldFormatProblem(phone, "555-012-34567"));

        var policy = Text(new TextFieldConfig { Validation = new FieldValidation { Pattern = @"HO-\d{4}" } });
        Assert.Null(Validators.GetFieldFormatProblem(policy, "HO-1234"));
        Assert.Equal(FieldFormatProblem.Pattern, Validators.GetFieldFormatProblem(policy, "HO-12345"));
        Assert.Equal(FieldFormatProblem.Pattern, Validators.GetFieldFormatProblem(policy, "xHO-1234"));
        Assert.Null(Validators.GetFieldFormatProblem(Text(new TextFieldConfig { Validation = new FieldValidation { Pattern = "(broken" } }), "anything"));

        Assert.Null(Validators.GetFieldFormatProblem(Text(new TextFieldConfig { MaxLength = 5 }), "12345"));
        Assert.Equal(FieldFormatProblem.Length, Validators.GetFieldFormatProblem(Text(new TextFieldConfig { MaxLength = 5 }), "123456"));
        Assert.Equal(FieldFormatProblem.Format,
            Validators.GetFieldFormatProblem(Text(new TextFieldConfig { MaxLength = 5 }, validator: "email"), "too long to be an email"));

        Assert.True(Validators.IsFieldFilled(Text(new TextFieldConfig { Validation = new FieldValidation { Pattern = "[A-Z]{2}" } }, value: "OH"), []));
        Assert.False(Validators.IsFieldFilled(Text(new TextFieldConfig { Validation = new FieldValidation { Pattern = "[A-Z]{2}" } }, value: "Ohio"), []));
    }

    [Fact]
    public void FormatFieldNumber_WritesTheLocaleFormat()
    {
        var euros = new FieldNumberFormat { Style = FieldNumberStyle.Currency, Locale = "de-DE", Currency = "EUR" };
        // Intl writes a no-break space before the euro sign; ICU versions differ on which one.
        Assert.Equal("12.450,50 \u20ac", Validators.FormatFieldNumber(euros, "12450.5").Replace('\u00a0', ' ').Replace('\u202f', ' '));
        Assert.Equal("$12,450.50", Validators.FormatFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Currency }, "12450.5"));
        Assert.Equal("12.5%", Validators.FormatFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Percent }, "12.5"));
        Assert.Equal("12,451", Validators.FormatFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Number, Decimals = 0 }, "12450.5"));
        Assert.Equal("12,450.5", Validators.FormatFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Number }, "12450.5"));
        Assert.Equal("not a number", Validators.FormatFieldNumber(euros, "not a number"));
        Assert.Equal("12450.5", Validators.FormatFieldNumber(null, "12450.5"));
    }

    [Fact]
    public void ParseFieldNumber_ReadsTheLocaleFormat()
    {
        Assert.Equal(12450.5, Validators.ParseFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Currency, Locale = "de-DE" }, "12.450,50 \u20ac"));
        Assert.Equal(-12450.5, Validators.ParseFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Currency }, "-$12,450.50"));
        Assert.Equal(-1000, Validators.ParseFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Currency }, "($1,000)"));
        Assert.Equal(12.5, Validators.ParseFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Percent }, "12.5%"));
        Assert.Null(Validators.ParseFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Number }, "1.2.3"));
        Assert.Null(Validators.ParseFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Number }, "none"));
    }

    [Fact]
    public void NumberFields_AreCheckedByStyleAndRange()
    {
        var premium = Text(
            new TextFieldConfig { Number = new FieldNumberFormat { Style = FieldNumberStyle.Currency, Min = 0, Max = 1000 } },
            validator: "number");
        Assert.Null(Validators.GetFieldFormatProblem(premium, "$999.99"));
        Assert.Null(Validators.GetFieldFormatProblem(premium, "999.99"));
        Assert.Equal(FieldFormatProblem.Range, Validators.GetFieldFormatProblem(premium, "$1,000.01"));
        Assert.Equal(FieldFormatProblem.Format, Validators.GetFieldFormatProblem(premium, "lots"));
        Assert.False(Validators.IsFieldValid(premium with { Value = "1500" }, []));
    }

    [Fact]
    public void Dates_AreHeldToTheirAllowedRange()
    {
        var today = DateTime.Now.ToString("MM/dd/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        Assert.True(Validators.IsFieldValid(Date(new DateFieldConfig { Allowed = "future" }, today), []));
        Assert.False(Validators.IsFieldValid(Date(new DateFieldConfig { Allowed = "future" }, "01/01/2000"), []));
        Assert.True(Validators.IsFieldValid(Date(new DateFieldConfig { Allowed = "past" }, "01/01/2000"), []));
        Assert.False(Validators.IsFieldValid(Date(new DateFieldConfig { Allowed = "past" }, "01/01/2999"), []));
        Assert.True(Validators.IsFieldValid(Date(new DateFieldConfig { Min = "2026-01-01", Max = "2026-12-31" }, "06/15/2026"), []));
        Assert.False(Validators.IsFieldValid(Date(new DateFieldConfig { Min = "2026-01-01", Max = "2026-12-31" }, "01/15/2027"), []));
        Assert.False(Validators.IsFieldFilled(Date(new DateFieldConfig { Allowed = "past" }, "01/01/2999") with { Required = true }, []));
        Assert.True(Validators.IsFieldValid(Date(new DateFieldConfig { Allowed = "future" }, ""), []));
        Assert.True(Validators.IsFieldValid(Date(new DateFieldConfig { Max = "today-18y" }, "01/01/2000"), []));
        Assert.False(Validators.IsFieldValid(Date(new DateFieldConfig { Max = "today-18y" }, "01/01/2020"), []));
        Assert.False(Validators.IsFieldValid(Date(new DateFieldConfig { Min = "today-30d" }, "01/01/2000"), []));
    }

    [Fact]
    public void GetDateFieldLimits_WorksOutRelativeLimits()
    {
        var now = new DateTime(2026, 12, 2, 9, 30, 0);
        Assert.Equal(new DateFieldLimits { Min = "2026-01-01", Max = "2026-12-02" },
            Validators.GetDateFieldLimits(new DateFieldConfig { Allowed = "past", Min = "2026-01-01" }, now));
        Assert.Equal(new DateFieldLimits { Max = "2008-12-02" }, Validators.GetDateFieldLimits(new DateFieldConfig { Max = "today-18y" }, now));
        Assert.Equal(new DateFieldLimits { Min = "2026-11-02", Max = "2026-12-16" },
            Validators.GetDateFieldLimits(new DateFieldConfig { Min = "today-30d", Max = "today+2w" }, now));
        Assert.Equal(new DateFieldLimits { Min = "2027-02-28" },
            Validators.GetDateFieldLimits(new DateFieldConfig { Allowed = "future", Min = "today+1m" }, new DateTime(2027, 1, 31)));
        Assert.Equal(new DateFieldLimits(), Validators.GetDateFieldLimits(null, now));
    }
}
