using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using Verdocs.Models;

namespace Verdocs.Helpers;

/// <summary>
/// Field-input validators and field fill/validity checks, ported from the js-sdk's
/// Templates/Validators.ts and Envelopes/Fields.ts. Validators always check strings, because
/// that is all a user can enter in an input field, and they never throw; they just return
/// whether the value is valid.
/// </summary>
public static class Validators
{
    // The patterns are ported verbatim from the js-sdk. RegexOptions.ECMAScript keeps \d, \w,
    // \s, and \b at their ASCII JavaScript semantics so the SDKs agree on what validates.
    private static readonly Regex EmailRegex = new(
        @"^(([^<>()\[\]\\.,;:\s@""]+(\.[^<>()\[\]\\.,;:\s@""]+)*)|("".+""))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$",
        RegexOptions.ECMAScript);

    // @see https://www.regextester.com/1978. Unanchored like the js-sdk original, so a phone
    // number embedded anywhere in the value matches.
    private static readonly Regex PhoneRegex = new(
        @"((?:\+|00)[17](?: |\-)?|(?:\+|00)[1-9]\d{0,2}(?: |\-)?|(?:\+|00)1\-\d{3}(?: |\-)?)?(0\d|\([0-9]{3}\)|[1-9]{0,3})(?:((?: |\-)[0-9]{2}){4}|((?:[0-9]{2}){4})|((?: |\-)[0-9]{3}(?: |\-)[0-9]{4})|([0-9]{7}))",
        RegexOptions.ECMAScript);

    private static readonly Regex UrlRegex = new(
        @"https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)",
        RegexOptions.ECMAScript);

    private static readonly Regex PostalCodeRegex = new(
        @"^[A-Za-z0-9-\s]{3,10}$",
        RegexOptions.ECMAScript);

    private static readonly Regex NumberRegex = new(
        @"^\d+$",
        RegexOptions.ECMAScript);

    // The alternation binds loosely, like the js-sdk original: the first alternative is only
    // anchored at the start and the second only at the end, so trailing garbage after a
    // yyyy-mm-dd date (or leading garbage before a mm-dd-yyyy one) still matches.
    private static readonly Regex DateRegex = new(
        @"^(\d{4}[-\/]\d{2}[-\/]\d{2})|(\d{2}[-\/]\d{2}[-\/]\d{4})$",
        RegexOptions.ECMAScript);

    // {0,32} means the empty string is a valid tag, like the js-sdk original.
    private static readonly Regex TagRegex = new(
        @"^[a-zA-Z0-9-]{0,32}$",
        RegexOptions.ECMAScript);

    // How number fields store their values: a dot for decimals, no grouping or symbols.
    private static readonly Regex PlainNumberRegex = new(@"^-?\d+(\.\d+)?$", RegexOptions.ECMAScript);

    private static readonly Regex NonDigitRegex = new(@"[^0-9]", RegexOptions.ECMAScript);

    // A parenthesized amount or any minus sign (hyphen or U+2212) makes a parsed number negative.
    private static readonly Regex NegativeMarkerRegex = new(@"^\(.*\)$|[-\u2212]", RegexOptions.ECMAScript);

    private static readonly Regex RelativeDayRegex = new(@"^today(?:([+-]\d+)([dwmy]))?$", RegexOptions.ECMAScript);

    private static readonly Regex StoredDateRegex = new(@"^(\d{2})\/(\d{2})\/(\d{4})$", RegexOptions.ECMAScript);

    // Field validation patterns come from template authors, so a pathological one must not
    // hang the caller.
    private static readonly TimeSpan PatternTimeout = TimeSpan.FromSeconds(1);

    private static readonly ConcurrentDictionary<(string Currency, string Culture), string> CurrencySymbols = new();

    // Insertion-ordered to match the js-sdk's Object.keys(VALIDATORS) enumeration.
    private static readonly string[] ValidatorNames = ["email", "phone", "url", "postal_code", "number", "date"];

    private static readonly Dictionary<string, Regex> ValidatorsByName = new()
    {
        ["email"] = EmailRegex,
        ["phone"] = PhoneRegex,
        ["url"] = UrlRegex,
        ["postal_code"] = PostalCodeRegex,
        ["number"] = NumberRegex,
        ["date"] = DateRegex,
    };

    /// <summary>
    /// True when the value passes the named validator. Ports the js-sdk's isValidInput
    /// (Templates/Validators.ts). Unknown validator names always fail.
    ///
    /// <example>
    /// <code>
    /// if (Validators.IsValidInput(value, "email"))
    /// {
    ///     // ...
    /// }
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <param name="validator">The validator name; see <see cref="GetValidators"/> for the known names.</param>
    /// <returns>True when the value is valid for the named validator.</returns>
    /// <sdkOperation>validator.isValidInput</sdkOperation>
    /// <sdkGroup>Validators</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static bool IsValidInput(string value, string validator) =>
        ValidatorsByName.TryGetValue(validator, out var regex) && regex.IsMatch(value);

    /// <summary>
    /// The available validator names for field inputs. Ports the js-sdk's getValidators
    /// (Templates/Validators.ts).
    ///
    /// <example>
    /// <code>
    /// var validatorNames = Validators.GetValidators();
    /// </code>
    /// </example>
    /// </summary>
    /// <returns>The validator names, in the js-sdk's order.</returns>
    /// <sdkOperation>validator.getValidators</sdkOperation>
    /// <sdkGroup>Validators</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static IReadOnlyList<string> GetValidators() => ValidatorNames;

    /// <summary>
    /// True when the value is a well-formed email address. Ports the js-sdk's isValidEmail
    /// (Templates/Validators.ts). Null and empty values fail.
    ///
    /// <example>
    /// <code>
    /// if (Validators.IsValidEmail(email))
    /// {
    ///     // ...
    /// }
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="email">The value to check, or null.</param>
    /// <returns>True when the value is a valid email address.</returns>
    /// <sdkOperation>validator.isValidEmail</sdkOperation>
    /// <sdkGroup>Validators</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static bool IsValidEmail(string? email) =>
        !string.IsNullOrEmpty(email) && EmailRegex.IsMatch(email);

    /// <summary>
    /// True when the value contains a plausible phone number. Ports the js-sdk's isValidPhone
    /// (Templates/Validators.ts). Null and empty values fail.
    ///
    /// <example>
    /// <code>
    /// if (Validators.IsValidPhone(phone))
    /// {
    ///     // ...
    /// }
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="phone">The value to check, or null.</param>
    /// <returns>True when the value contains a valid phone number.</returns>
    /// <sdkOperation>validator.isValidPhone</sdkOperation>
    /// <sdkGroup>Validators</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static bool IsValidPhone(string? phone) =>
        !string.IsNullOrEmpty(phone) && PhoneRegex.IsMatch(phone);

    /// <summary>
    /// True when the value names one of the given template roles. Ports the js-sdk's
    /// isValidRoleName (Templates/Validators.ts).
    ///
    /// <example>
    /// <code>
    /// if (Validators.IsValidRoleName("Signer1", roles))
    /// {
    ///     // ...
    /// }
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="value">The role name to look for.</param>
    /// <param name="roles">The template's roles.</param>
    /// <returns>True when a role with that exact name exists.</returns>
    /// <sdkOperation>validator.isValidRoleName</sdkOperation>
    /// <sdkGroup>Validators</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static bool IsValidRoleName(string value, IEnumerable<Role> roles) =>
        roles.Any(role => role.Name == value);

    /// <summary>
    /// True when the value is an acceptable tag: up to 32 letters, digits, or hyphens, or an
    /// exact match for an existing tag. Ports the js-sdk's isValidTag
    /// (Templates/Validators.ts), including its quirk that the empty string passes.
    ///
    /// <example>
    /// <code>
    /// if (Validators.IsValidTag("invoice", tags))
    /// {
    ///     // ...
    /// }
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="value">The tag to check.</param>
    /// <param name="tags">The existing tags.</param>
    /// <returns>True when the tag is acceptable.</returns>
    /// <sdkOperation>validator.isValidTag</sdkOperation>
    /// <sdkGroup>Validators</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static bool IsValidTag(string value, IEnumerable<string> tags) =>
        TagRegex.IsMatch(value) || tags.Contains(value);

    /// <summary>
    /// True when the field has been filled in, per its type's rules: text fields must have a
    /// non-blank value that passes <see cref="GetFieldFormatProblem"/>, dates must be set and
    /// inside their config's allowed range, signature/initial/attachment fields must have been
    /// acted on, timestamps always count as filled, and grouped radio buttons count when any
    /// field in the group is selected. Ports the js-sdk's isFieldFilled (Envelopes/Fields.ts).
    /// Unknown field types are never filled.
    ///
    /// <example>
    /// <code>
    /// if (Validators.IsFieldFilled(field, allRecipientFields))
    /// {
    ///     // ...
    /// }
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="field">The field to check.</param>
    /// <param name="allRecipientFields">Every field assigned to the same recipient, used to resolve grouped fields.</param>
    /// <returns>True when the field counts as filled.</returns>
    /// <sdkOperation>envelope.isFieldFilled</sdkOperation>
    /// <sdkGroup>Envelope</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static bool IsFieldFilled(EnvelopeField field, IReadOnlyList<EnvelopeField> allRecipientFields)
    {
        ArgumentNullException.ThrowIfNull(field);

        // The js-sdk's destructuring default only fires for undefined, so a JSON-null value
        // takes a different path there in a couple of branches. C# cannot tell null from
        // missing, so both normalize to empty here.
        var value = field.Value ?? string.Empty;
        switch (field.Type)
        {
            case FieldType.Textarea:
            case FieldType.Textbox:
                var text = value.Trim();
                return text.Length > 0 && GetFieldFormatProblem(field, text) is null;

            case FieldType.Signature:
                return value == "signed";

            case FieldType.Initial:
                return value == "initialed";

            // Timestamp fields get automatically filled when the envelope is submitted.
            case FieldType.Timestamp:
                return true;

            case FieldType.Date:
                return value.Length > 0 && !DateOutsideRange(field);

            case FieldType.Attachment:
                return value == "attached";

            case FieldType.Dropdown:
                return value.Length > 0;

            case FieldType.Checkbox:
                return value == "true";

            case FieldType.Radio:
                if (!string.IsNullOrEmpty(field.Group))
                {
                    return allRecipientFields
                        .Where(f => f.Group == field.Group)
                        .Any(f => f.Value == "true");
                }

                return field.Value == "true";

            default:
                return false;
        }
    }

    /// <summary>
    /// True when the field is ready to submit. A required field has to be filled in. An
    /// optional field can be left empty, but a text field that has a value still has to pass
    /// <see cref="GetFieldFormatProblem"/>, and a date has to fall within its config's allowed
    /// range. Read-only fields are always ready, since the signer can't change them. Ports the
    /// js-sdk's isFieldValid (Envelopes/Fields.ts).
    ///
    /// <example>
    /// <code>
    /// if (Validators.IsFieldValid(field, allRecipientFields))
    /// {
    ///     // ...
    /// }
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="field">The field to check.</param>
    /// <param name="allRecipientFields">Every field assigned to the same recipient, used to resolve grouped fields.</param>
    /// <returns>True when the field is valid.</returns>
    /// <sdkOperation>envelope.isFieldValid</sdkOperation>
    /// <sdkGroup>Envelope</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static bool IsFieldValid(EnvelopeField field, IReadOnlyList<EnvelopeField> allRecipientFields)
    {
        ArgumentNullException.ThrowIfNull(field);

        if (field.Readonly == true)
        {
            return true;
        }

        if (field.Required == true)
        {
            return IsFieldFilled(field, allRecipientFields);
        }

        if (field.Type == FieldType.Date)
        {
            return !DateOutsideRange(field);
        }

        return field.Type is not (FieldType.Textbox or FieldType.Textarea)
            || GetFieldFormatProblem(field, (field.Value ?? string.Empty).Trim()) is null;
    }

    /// <summary>
    /// Reads a number the way a number format's locale writes it, like "12.450,50" for de-DE or
    /// "$12,450.50" for en-US. Pass a text field's <see cref="TextFieldConfig.Number"/>. Save the
    /// result as a plain invariant string, since that's how number fields store their values.
    /// Ports the js-sdk's parseFieldNumber (Envelopes/Fields.ts); the locale's decimal separator
    /// comes from .NET culture data instead of Intl.
    ///
    /// <example>
    /// <code>
    /// var number = Validators.ParseFieldNumber(new FieldNumberFormat { Style = FieldNumberStyle.Number, Locale = "de-DE" }, "12.450,50");
    /// // 12450.5
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="format">The field's number format, or null for en-US.</param>
    /// <param name="text">The text to read.</param>
    /// <returns>The number, or null when the text isn't a number or the locale is unknown.</returns>
    /// <sdkOperation>envelope.parseFieldNumber</sdkOperation>
    /// <sdkGroup>Envelope</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static double? ParseFieldNumber(FieldNumberFormat? format, string? text)
    {
        var value = (text ?? string.Empty).Trim();
        try
        {
            var separator = ResolveCulture(format?.Locale).NumberFormat.NumberDecimalSeparator;
            if (string.IsNullOrEmpty(separator))
            {
                separator = ".";
            }

            var parts = value.Split(separator).Select(part => NonDigitRegex.Replace(part, string.Empty)).ToArray();
            var whole = parts[0];
            var fraction = parts.Length > 1 ? parts[1] : string.Empty;
            if (parts.Length > 2 || (whole.Length == 0 && fraction.Length == 0))
            {
                return null;
            }

            var number = double.Parse(
                (whole.Length == 0 ? "0" : whole) + (fraction.Length == 0 ? string.Empty : "." + fraction),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture);
            return NegativeMarkerRegex.IsMatch(value) ? -number : number;
        }
        catch (Exception exception) when (exception is CultureNotFoundException or FormatException or OverflowException)
        {
            return null;
        }
    }

    /// <summary>
    /// Shows a number field's stored value the way its format writes it, like "$12,450.50" for
    /// 12450.5 as en-US currency. Pass a text field's <see cref="TextFieldConfig.Number"/>.
    /// Values that aren't plain numbers come back unchanged. Ports the js-sdk's
    /// formatFieldNumber (Envelopes/Fields.ts). Separators, grouping, and symbol placement come
    /// from .NET culture data rather than the browser's Intl, and a currency that isn't the
    /// locale's own takes its symbol from a culture that uses it, so en-US shows CAD as "$"
    /// where a browser shows "CA$".
    ///
    /// <example>
    /// <code>
    /// var shown = Validators.FormatFieldNumber(
    ///     new FieldNumberFormat { Style = FieldNumberStyle.Number, Locale = "de-DE", Decimals = 2 }, "12450.5");
    /// // "12.450,50"
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="format">The field's number format, or null to leave the value alone.</param>
    /// <param name="value">The stored value, a plain number like "12450.5".</param>
    /// <returns>The formatted number, or the value unchanged (empty for null) when it can't be formatted.</returns>
    /// <sdkOperation>envelope.formatFieldNumber</sdkOperation>
    /// <sdkGroup>Envelope</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static string FormatFieldNumber(FieldNumberFormat? format, string? value)
    {
        var text = (value ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(format?.Style) || !PlainNumberRegex.IsMatch(text))
        {
            return value ?? string.Empty;
        }

        try
        {
            var culture = ResolveCulture(format.Locale);
            var number = decimal.Parse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
            var currency = string.IsNullOrEmpty(format.Currency) ? "USD" : format.Currency.ToUpperInvariant();

            // Intl's defaults when decimals is unset: up to 3 places for numbers, up to 2 for
            // percents (the js-sdk caps them), and the currency's own minor units for money.
            var (minDigits, maxDigits) = format.Decimals is { } decimals
                ? (decimals, decimals)
                : format.Style switch
                {
                    FieldNumberStyle.Number => (0, 3),
                    FieldNumberStyle.Percent => (0, 2),
                    FieldNumberStyle.Currency => (CurrencyDigits(currency), CurrencyDigits(currency)),
                    _ => (-1, -1),
                };
            if (minDigits < 0)
            {
                return value ?? string.Empty;
            }

            var rounded = Math.Round(number, maxDigits, MidpointRounding.AwayFromZero);
            var digits = Math.Clamp(SignificantDecimals(rounded), minDigits, maxDigits);
            var specifier = digits.ToString(CultureInfo.InvariantCulture);

            switch (format.Style)
            {
                case FieldNumberStyle.Number:
                    return rounded.ToString("N" + specifier, culture);

                // The stored value is the percent itself (12.5), and "P" multiplies by 100.
                case FieldNumberStyle.Percent:
                    return (rounded / 100m).ToString("P" + specifier, culture);

                default:
                    var numberFormat = (NumberFormatInfo)culture.NumberFormat.Clone();
                    numberFormat.CurrencySymbol = CurrencySymbol(currency, culture);
                    return rounded.ToString("C" + specifier, numberFormat);
            }
        }
        catch (Exception exception) when (exception is CultureNotFoundException or FormatException or OverflowException or ArgumentOutOfRangeException)
        {
            return value ?? string.Empty;
        }
    }

    /// <summary>
    /// Checks a text field's value against its format (validator, or number style and range),
    /// mask, pattern, and character limit, and returns the first check it fails (see
    /// <see cref="FieldFormatProblem"/>) or null. Empty values pass, since
    /// <see cref="IsFieldFilled"/> decides whether a field has to be filled in. Number fields
    /// accept their stored plain number or the text their locale writes. Ports the js-sdk's
    /// getFieldFormatProblem (Envelopes/Fields.ts).
    ///
    /// <example>
    /// <code>
    /// var problem = Validators.GetFieldFormatProblem(field with { Validator = "email" }, "jordan@example");
    /// // "format"
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="field">The field the value is for. Only its validator and a <see cref="TextFieldConfig"/> matter.</param>
    /// <param name="value">The value to check.</param>
    /// <returns>The first failed check, or null when the value passes.</returns>
    /// <sdkOperation>envelope.getFieldFormatProblem</sdkOperation>
    /// <sdkGroup>Envelope</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static string? GetFieldFormatProblem(EnvelopeField field, string value)
    {
        ArgumentNullException.ThrowIfNull(field);
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        var config = field.Config is TextFieldConfig { Type: FieldType.Textbox or FieldType.Textarea } text ? text : null;
        if (config?.Number is { } numberFormat)
        {
            var number = PlainNumberRegex.IsMatch(value)
                ? double.Parse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture)
                : ParseFieldNumber(numberFormat, value);
            if (number is null)
            {
                return FieldFormatProblem.Format;
            }

            if ((numberFormat.Min is { } min && number < min) || (numberFormat.Max is { } max && number > max))
            {
                return FieldFormatProblem.Range;
            }
        }
        else if (HasFormat(field) && !IsValidInput(value, field.Validator!))
        {
            return FieldFormatProblem.Format;
        }

        if (!string.IsNullOrEmpty(config?.InputMask) && !MatchesMask(config.InputMask, value))
        {
            return FieldFormatProblem.Mask;
        }

        if (!string.IsNullOrEmpty(config?.Validation?.Pattern) && !MatchesPattern(config.Validation.Pattern, value))
        {
            return FieldFormatProblem.Pattern;
        }

        return config?.MaxLength is > 0 and var maxLength && value.Length > maxLength ? FieldFormatProblem.Length : null;
    }

    /// <summary>
    /// The earliest and latest days a date field allows, as YYYY-MM-DD, with "today" and limits
    /// like "today-18y" worked out from the signer's own today. Today counts as both past and
    /// future. Month and year offsets keep a month-end day inside the target month, so January
    /// 31 plus a month is February 28. Ports the js-sdk's getDateFieldLimits (Envelopes/Fields.ts).
    ///
    /// <example>
    /// <code>
    /// var limits = Validators.GetDateFieldLimits(
    ///     new DateFieldConfig { Allowed = "past", Min = "2026-01-01" }, new DateTime(2026, 12, 2));
    /// // Min "2026-01-01", Max "2026-12-02"
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="config">The date field's config, or null for no limits.</param>
    /// <param name="now">The signer's current local date and time, or null for <see cref="DateTime.Now"/>.</param>
    /// <returns>The limits; either is null when the field doesn't limit it.</returns>
    /// <sdkOperation>envelope.getDateFieldLimits</sdkOperation>
    /// <sdkGroup>Envelope</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static DateFieldLimits GetDateFieldLimits(DateFieldConfig? config, DateTime? now = null)
    {
        var current = (now ?? DateTime.Now).Date;
        var today = current.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        string? Resolve(string? limit)
        {
            var relative = limit is null ? null : RelativeDayRegex.Match(limit);
            if (relative is null || !relative.Success)
            {
                return limit;
            }

            var amount = relative.Groups[1].Success ? int.Parse(relative.Groups[1].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture) : 0;
            var unit = relative.Groups[2].Success ? relative.Groups[2].Value : "d";
            if (unit is "d" or "w")
            {
                return current.AddDays(amount * (unit == "w" ? 7 : 1)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            var months = (current.Year * 12) + (current.Month - 1) + (amount * (unit == "y" ? 12 : 1));
            var year = months / 12;
            var month = (months % 12) + 1;
            var day = Math.Min(current.Day, DateTime.DaysInMonth(year, month));
            return string.Create(CultureInfo.InvariantCulture, $"{year}-{month:D2}-{day:D2}");
        }

        var minimums = new[] { config?.Allowed == "future" ? today : null, Resolve(config?.Min) }
            .Where(day => !string.IsNullOrEmpty(day))
            .Order(StringComparer.Ordinal)
            .ToList();
        var maximums = new[] { config?.Allowed == "past" ? today : null, Resolve(config?.Max) }
            .Where(day => !string.IsNullOrEmpty(day))
            .Order(StringComparer.Ordinal)
            .ToList();

        return new DateFieldLimits { Min = minimums.LastOrDefault(), Max = maximums.FirstOrDefault() };
    }

    // Validators API callers set that we don't know are treated as plain text, so they never
    // block a signer.
    private static bool HasFormat(EnvelopeField field) =>
        !string.IsNullOrEmpty(field.Validator) && ValidatorNames.Contains(field.Validator);

    private static bool MatchesPattern(string pattern, string value)
    {
        try
        {
            return Regex.IsMatch(value, "^(?:" + pattern + ")$", RegexOptions.ECMAScript, PatternTimeout);
        }
        catch (Exception exception) when (exception is ArgumentException or RegexMatchTimeoutException)
        {
            // Never block a signer on a broken (or pathological) pattern.
            return true;
        }
    }

    private static bool MatchesMask(string mask, string value) =>
        value.Length == mask.Length && mask.Select((character, index) => character == '_' || character == value[index]).All(match => match);

    // Date fields hold MM/dd/yyyy.
    private static bool DateOutsideRange(EnvelopeField field)
    {
        if (field.Config is not DateFieldConfig { Type: FieldType.Date } config)
        {
            return false;
        }

        var match = StoredDateRegex.Match(field.Value ?? string.Empty);
        if (!match.Success)
        {
            return false;
        }

        var chosen = match.Groups[3].Value + "-" + match.Groups[1].Value + "-" + match.Groups[2].Value;
        var limits = GetDateFieldLimits(config);
        return (!string.IsNullOrEmpty(limits.Min) && string.CompareOrdinal(chosen, limits.Min) < 0)
            || (!string.IsNullOrEmpty(limits.Max) && string.CompareOrdinal(chosen, limits.Max) > 0);
    }

    private static CultureInfo ResolveCulture(string? locale) =>
        CultureInfo.GetCultureInfo(string.IsNullOrEmpty(locale) ? "en-US" : locale);

    private static int SignificantDecimals(decimal value)
    {
        var text = value.ToString("0.############################", CultureInfo.InvariantCulture);
        var point = text.IndexOf('.', StringComparison.Ordinal);
        return point < 0 ? 0 : text.Length - point - 1;
    }

    // ISO 4217 minor units for the currencies that don't use two decimal places.
    private static int CurrencyDigits(string currency) => currency switch
    {
        "BIF" or "CLP" or "DJF" or "GNF" or "ISK" or "JPY" or "KMF" or "KRW" or "PYG" or "RWF"
            or "UGX" or "UYI" or "VND" or "VUV" or "XAF" or "XOF" or "XPF" => 0,
        "BHD" or "IQD" or "JOD" or "KWD" or "LYD" or "OMR" or "TND" => 3,
        _ => 2,
    };

    // The culture's own symbol when it uses this currency; otherwise the symbol a culture that
    // does use it writes, preferring one in the same language.
    private static string CurrencySymbol(string currency, CultureInfo culture) =>
        CurrencySymbols.GetOrAdd((currency, culture.Name), key =>
        {
            if (RegionCurrency(key.Culture) == key.Currency)
            {
                return culture.NumberFormat.CurrencySymbol;
            }

            var candidates = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                .Where(candidate => RegionCurrency(candidate.Name) == key.Currency)
                .ToList();
            var match = candidates.FirstOrDefault(candidate => candidate.TwoLetterISOLanguageName == culture.TwoLetterISOLanguageName)
                ?? candidates.FirstOrDefault();
            return match?.NumberFormat.CurrencySymbol ?? key.Currency;
        });

    private static string? RegionCurrency(string cultureName)
    {
        try
        {
            return string.IsNullOrEmpty(cultureName) ? null : new RegionInfo(cultureName).ISOCurrencySymbol;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
