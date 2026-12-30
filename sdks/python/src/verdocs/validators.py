"""Field-input validators, fill checks, and field formatting (js-sdk: Templates/Validators.ts, Envelopes/Fields.ts).

These run entirely client-side and never call the API. The regexes are ported
byte-for-byte from the js-sdk and evaluated with search() to match JS
RegExp.test semantics: patterns without anchors match anywhere in the string.
Validators always check strings, because that is all a user can enter in an
HTML input field, and they never raise: they just return a boolean.

The js-sdk formats and reads field numbers with the browser's
Intl.NumberFormat. Python has no ICU in the standard library, so
parse_field_number and format_field_number read a table generated from ICU
(_number_locales.py, built by scripts/generate_number_locales.mjs). Locales in
the table match the js-sdk exactly; any other locale falls back to its
language, then to en-US, and currencies outside the table show their ISO code
where ICU might know a symbol.
"""

from __future__ import annotations

import math
import re
import unicodedata
from calendar import monthrange
from datetime import date, timedelta
from decimal import ROUND_HALF_UP, Context, Decimal
from typing import Literal, NamedTuple, TypedDict

from ._number_locales import CURRENCY_DIGITS, NUMBER_LOCALES, NumberLocale
from .models import DateFieldConfig, EnvelopeField, FieldNumberFormat, Role, TextFieldConfig

_EMAIL_REGEX = re.compile(
    r'^(([^<>()\[\]\\.,;:\s@"]+(\.[^<>()\[\]\\.,;:\s@"]+)*)|(".+"))'
    r"@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$"
)

# The js-sdk credits https://www.regextester.com/1978 for this pattern. re.ASCII pins \d to [0-9],
# matching the JS \d, so unicode digits do not pass where the js-sdk rejects them.
_PHONE_REGEX = re.compile(
    r"((?:\+|00)[17](?: |\-)?|(?:\+|00)[1-9]\d{0,2}(?: |\-)?|(?:\+|00)1\-\d{3}(?: |\-)?)?"
    r"(0\d|\([0-9]{3}\)|[1-9]{0,3})"
    r"(?:((?: |\-)[0-9]{2}){4}|((?:[0-9]{2}){4})|((?: |\-)[0-9]{3}(?: |\-)[0-9]{4})|([0-9]{7}))",
    re.ASCII,
)

_URL_REGEX = re.compile(
    r"https?://(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)"
)

_POSTAL_CODE_REGEX = re.compile(r"^[A-Za-z0-9-\s]{3,10}$")

_NUMBER_REGEX = re.compile(r"^\d+$", re.ASCII)

# Ported verbatim, including the js-sdk's anchoring quirk: the ^ binds only to the first alternative
# and the $ only to the second, so trailing garbage after a YYYY-MM-DD date (or leading garbage before
# a MM-DD-YYYY one) still matches.
_DATE_REGEX = re.compile(r"^(\d{4}[-/]\d{2}[-/]\d{2})|(\d{2}[-/]\d{2}[-/]\d{4})$", re.ASCII)


class _Validator(TypedDict):
    regex: re.Pattern[str]
    label: str


_VALIDATORS: dict[str, _Validator] = {
    "email": {"regex": _EMAIL_REGEX, "label": "Email Address"},
    "phone": {"regex": _PHONE_REGEX, "label": "Phone Number"},
    "url": {"regex": _URL_REGEX, "label": "URL"},
    "postal_code": {"regex": _POSTAL_CODE_REGEX, "label": "Zip/Postal Code"},
    "number": {"regex": _NUMBER_REGEX, "label": "Number"},
    "date": {"regex": _DATE_REGEX, "label": "Date"},
}

_TAG_REGEX = re.compile(r"^[a-zA-Z0-9-]{0,32}$")


def is_valid_input(value: str, validator: str) -> bool:
    """Check a value against one of the named field validators.

    Ports js-sdk Templates/Validators.ts isValidInput.

    Args:
        value: The value to check.
        validator: The validator name; see get_validators for the options.

    Returns:
        True when the validator exists and the value passes it.

    @sdkOperation validator.isValidInput
    @sdkGroup Validators
    @sdkPage Helpers
    """
    entry = _VALIDATORS.get(validator)
    return entry is not None and entry["regex"].search(value) is not None


def get_validators() -> list[str]:
    """Get the list of available validators for field inputs.

    Ports js-sdk Templates/Validators.ts getValidators.

    Returns:
        The validator names accepted by is_valid_input.

    @sdkOperation validator.getValidators
    @sdkGroup Validators
    @sdkPage Helpers
    """
    return list(_VALIDATORS)


def is_valid_email(email: str | None) -> bool:
    """Check whether a string looks like an email address.

    Ports js-sdk Templates/Validators.ts isValidEmail.

    Args:
        email: The value to check; None and the empty string fail.

    Returns:
        True when the value passes the email pattern.

    @sdkOperation validator.isValidEmail
    @sdkGroup Validators
    @sdkPage Helpers
    """
    return bool(email) and _EMAIL_REGEX.search(email) is not None


def is_valid_phone(phone: str | None) -> bool:
    """Check whether a string looks like a phone number.

    Ports js-sdk Templates/Validators.ts isValidPhone.

    Args:
        phone: The value to check; None and the empty string fail.

    Returns:
        True when the value passes the phone pattern.

    @sdkOperation validator.isValidPhone
    @sdkGroup Validators
    @sdkPage Helpers
    """
    return bool(phone) and _PHONE_REGEX.search(phone) is not None


def is_valid_role_name(value: str, roles: list[Role]) -> bool:
    """Check whether a value names one of the template's roles.

    Ports js-sdk Templates/Validators.ts isValidRoleName.

    Args:
        value: The role name to look for.
        roles: The template's roles.

    Returns:
        True when a role with that exact name exists.

    @sdkOperation validator.isValidRoleName
    @sdkGroup Validators
    @sdkPage Helpers
    """
    return any(role.name == value for role in roles)


def is_valid_tag(value: str, tags: list[str]) -> bool:
    """Check whether a value is usable as a template tag.

    Ports js-sdk Templates/Validators.ts isValidTag: the value must be 0-32
    alphanumeric-or-dash characters (yes, the empty string passes; ported
    as-is), or already present in the known tag list.

    Args:
        value: The tag to check.
        tags: Already-known tags, which pass regardless of format.

    Returns:
        True when the tag is well formed or already known.

    @sdkOperation validator.isValidTag
    @sdkGroup Validators
    @sdkPage Helpers
    """
    return _TAG_REGEX.search(value) is not None or value in tags


# Envelopes/Fields.ts

# Which of a text field's checks a value fails (js-sdk: TFieldFormatProblem).
FieldFormatProblem = Literal["format", "range", "mask", "pattern", "length"]


class DateFieldLimits(NamedTuple):
    """The earliest and latest days a date field allows, as YYYY-MM-DD, or None where it sets no limit."""

    min: str | None
    max: str | None


# How number fields store their values: a dot for decimals, no grouping or symbols.
_PLAIN_NUMBER = re.compile(r"-?\d+(\.\d+)?", re.ASCII)

_RELATIVE_DAY = re.compile(r"today(?:([+-]\d+)([dwmy]))?", re.ASCII)

_STORED_DATE = re.compile(r"(\d{2})/(\d{2})/(\d{4})", re.ASCII)

_NEGATIVE_NUMBER = re.compile(r"^\(.*\)\Z|[-\u2212]")

_NON_DIGITS = re.compile(r"\D", re.ASCII)

# A loose BCP 47 shape check. Intl.NumberFormat throws on malformed tags like
# "en_US", and the js-sdk's try/catch turns that into "no answer", so we do too.
_LOCALE_TAG = re.compile(r"[A-Za-z]{2,8}(-[A-Za-z0-9]{1,8})*", re.ASCII)

# JS String.prototype.trim strips these; Python's str.strip() misses U+FEFF.
_JS_WHITESPACE = (
    " \t\n\v\f\r\u00a0\u1680\u2000\u2001\u2002\u2003\u2004\u2005\u2006"
    "\u2007\u2008\u2009\u200a\u2028\u2029\u202f\u205f\u3000\ufeff"
)

_INTL_STYLES = {"number", "currency", "percent"}

# Plenty for any double ICU would format; the default 28 digits can't hold 1e300 with fraction digits.
_DECIMAL_CONTEXT = Context(prec=1000)


def _js_trim(value: str) -> str:
    return value.strip(_JS_WHITESPACE)


def _js_length(value: str) -> int:
    # JS string lengths count UTF-16 code units, so an emoji counts as two.
    return len(value.encode("utf-16-le")) // 2


def _number_locale(locale: str | None) -> NumberLocale | None:
    tag = locale or "en-US"
    if not _LOCALE_TAG.fullmatch(tag):
        return None
    # Unicode extensions like -u-nu-arab change the digits, which the table
    # doesn't carry, so we read the locale without them.
    subtags = tag.lower().split("-u-")[0].split("-")
    while subtags:
        found = NUMBER_LOCALES.get("-".join(subtags))
        if found is not None:
            return found
        subtags.pop()
    return NUMBER_LOCALES["en"]


def _text_config(field: EnvelopeField) -> TextFieldConfig | None:
    config = field.config
    if isinstance(config, TextFieldConfig):
        return config
    # A config the field model couldn't type stays a dict; read it the way the js-sdk would.
    if isinstance(config, dict) and config.get("type") in ("textbox", "textarea"):
        try:
            return TextFieldConfig.model_validate(config)
        except ValueError:
            return None
    return None


def _date_config(field: EnvelopeField) -> DateFieldConfig | None:
    config = field.config
    if isinstance(config, DateFieldConfig):
        return config
    if isinstance(config, dict) and config.get("type") == "date":
        try:
            return DateFieldConfig.model_validate(config)
        except ValueError:
            return None
    return None


def _has_format(field: EnvelopeField) -> bool:
    # Validators API callers set that we don't know are treated as plain text, so they never block a signer.
    return bool(field.validator) and field.validator in _VALIDATORS


def _js_pattern(pattern: str) -> str:
    # The common JS-only spellings of named groups; anything else Python can't
    # compile is treated as a broken pattern below.
    named = re.sub(r"\(\?<([A-Za-z_]\w*)>", r"(?P<\1>", pattern)
    return re.sub(r"\\k<([A-Za-z_]\w*)>", r"(?P=\1)", named)


def _matches_pattern(pattern: str, value: str) -> bool:
    try:
        return re.fullmatch(f"(?:{_js_pattern(pattern)})", value, re.ASCII) is not None
    except re.error:
        # Never block a signer on a broken pattern.
        return True


def _matches_mask(mask: str, value: str) -> bool:
    # The js-sdk walks the mask by code point but indexes the value by UTF-16
    # unit; we keep that pairing so both SDKs agree on astral characters too.
    units = value.encode("utf-16-le")
    if len(units) // 2 != _js_length(mask):
        return False
    for index, char in enumerate(mask):
        if char == "_":
            continue
        unit = int.from_bytes(units[index * 2 : index * 2 + 2], "little") if index * 2 < len(units) else None
        if unit != ord(char):
            return False
    return True


def parse_field_number(number_format: FieldNumberFormat | None, text: str | None) -> float | None:
    """Read a number the way a number format's locale writes it, like "12.450,50" for de-DE or "$12,450.50" for en-US.

    Ports js-sdk Envelopes/Fields.ts parseFieldNumber. Pass a text field's
    config.number. Everything but digits and the locale's decimal separator
    is ignored, and parentheses or a minus sign anywhere make it negative.
    Save the result as a plain string, since that's how number fields store
    their values. The decimal separator comes from the module's ICU table
    (see the module docstring).

    Example:
        parse_field_number(FieldNumberFormat(style="number", locale="de-DE"), "12.450,50")  # 12450.5

    Args:
        number_format: The field's number format, or None for en-US.
        text: What the signer typed.

    Returns:
        The number, or None when the text isn't one or the locale tag is malformed.

    @sdkOperation envelope.parseFieldNumber
    @sdkGroup Envelope
    @sdkPage Helpers
    """
    value = _js_trim(text or "")
    locale = _number_locale(number_format.locale if number_format is not None else None)
    if locale is None:
        return None

    pieces = [_NON_DIGITS.sub("", piece) for piece in value.split(locale.decimal)]
    whole, fraction, extra = pieces[0], (pieces[1] if len(pieces) > 1 else ""), pieces[2:]
    if extra or (not whole and not fraction):
        return None

    number = float(f"{whole or '0'}{'.' + fraction if fraction else ''}")
    return -number if _NEGATIVE_NUMBER.search(value) else number


def _group_digits(digits: str, locale: NumberLocale, separator: str) -> str:
    if len(digits) < locale.primary_grouping + locale.min_grouping:
        return digits
    groups = [digits[-locale.primary_grouping :]]
    rest = digits[: -locale.primary_grouping]
    while rest:
        groups.insert(0, rest[-locale.secondary_grouping :])
        rest = rest[: -locale.secondary_grouping]
    return separator.join(groups)


def _with_currency_spacing(pattern: str, symbol: str) -> str:
    # ICU puts a no-break space between digits and a symbol that ends (or
    # starts) with a letter, so en-US shows "CHF 12.00" but "$12.00".
    def is_letterlike(char: str) -> bool:
        return unicodedata.category(char)[0] not in ("S", "Z")

    if "{c}{n}" in pattern and symbol and is_letterlike(symbol[-1]):
        pattern = pattern.replace("{c}{n}", "{c}\u00a0{n}")
    if "{n}{c}" in pattern and symbol and is_letterlike(symbol[0]):
        pattern = pattern.replace("{n}{c}", "{n}\u00a0{c}")
    return pattern.replace("{c}", symbol)


def format_field_number(number_format: FieldNumberFormat | None, value: str | None) -> str:
    """Show a number field's stored value the way its format writes it, like "$12,450.50" for 12450.5 as en-US currency.

    Ports js-sdk Envelopes/Fields.ts formatFieldNumber. Pass a text field's
    config.number. Values that aren't plain numbers come back unchanged, as do
    values under a style, locale, currency, or decimals setting that
    Intl.NumberFormat would reject. Numbers, percents, and currencies follow
    the module's ICU table (see the module docstring), rounding half away from
    zero like ICU.

    Example:
        format_field_number(FieldNumberFormat(style="number", locale="de-DE", decimals=2), "12450.5")  # "12.450,50"

    Args:
        number_format: The field's number format. Without a style, the value comes back unchanged.
        value: The stored value, a plain number like "12450.5".

    Returns:
        The formatted value, or the value itself (empty for None) when it can't be formatted.

    @sdkOperation envelope.formatFieldNumber
    @sdkGroup Envelope
    @sdkPage Helpers
    """
    original = value if value is not None else ""
    text = _js_trim(original)
    if number_format is None or not number_format.style or not _PLAIN_NUMBER.fullmatch(text):
        return original

    style = number_format.style
    locale = _number_locale(number_format.locale)
    currency = (number_format.currency or "USD").upper()
    decimals = number_format.decimals
    if (
        style not in _INTL_STYLES
        or locale is None
        or not re.fullmatch(r"[A-Z]{3}", currency, re.ASCII)
        or (decimals is not None and not 0 <= decimals <= 100)
    ):
        return original

    if style == "currency":
        default_digits = CURRENCY_DIGITS.get(currency, 2)
        min_digits = decimals if decimals is not None else default_digits
        max_digits = decimals if decimals is not None else default_digits
    else:
        min_digits = decimals if decimals is not None else 0
        max_digits = decimals if decimals is not None else (2 if style == "percent" else 3)

    # JS divides the double by 100 before ICU multiplies it back, and ICU
    # works from the shortest decimal that round-trips the double, which is
    # exactly what repr() gives us.
    number = float(text) / 100 if style == "percent" else float(text)
    negative = math.copysign(1.0, number) < 0
    amount = Decimal(repr(abs(number)))
    if style == "percent":
        amount = amount.scaleb(2)
    rounded = amount.quantize(Decimal(1).scaleb(-max_digits), rounding=ROUND_HALF_UP, context=_DECIMAL_CONTEXT)

    whole, _, fraction = f"{rounded:f}".partition(".")
    fraction = fraction.rstrip("0").ljust(min_digits, "0")
    money = style == "currency"
    decimal = locale.currency_decimal if money else locale.decimal
    digits = _group_digits(whole, locale, locale.currency_group if money else locale.group)
    digits += decimal + fraction if fraction else ""

    patterns = {"number": locale.number, "percent": locale.percent, "currency": locale.currency}[style]
    pattern = patterns[1] if negative else patterns[0]
    if style == "currency":
        pattern = _with_currency_spacing(pattern, locale.symbols.get(currency, currency))
    return pattern.replace("{n}", digits)


def get_field_format_problem(field: EnvelopeField, value: str) -> FieldFormatProblem | None:
    """Get the first check a text field's value fails, or None when it passes them all.

    Ports js-sdk Envelopes/Fields.ts getFieldFormatProblem. The checks run in
    order: format (the validator, or for number fields the number style and
    its min and max as "range"), then the input mask, the pattern, and the
    character limit. Empty values pass, since is_field_filled decides whether
    a field has to be filled in. Number fields accept their stored plain
    number or the text their locale writes. Patterns are JavaScript regular
    expressions run with Python's re (named groups translated); one Python
    can't compile passes, the way a broken pattern does in the js-sdk.

    Example:
        get_field_format_problem(field.model_copy(update={"validator": "email"}), "jordan@example")  # "format"

    Args:
        field: The field whose validator and config to check against.
        value: The value to check, usually trimmed.

    Returns:
        "format", "range", "mask", "pattern", or "length", or None when the value passes.

    @sdkOperation envelope.getFieldFormatProblem
    @sdkGroup Envelope
    @sdkPage Helpers
    """
    if not value:
        return None

    config = _text_config(field)
    if config is not None and config.number is not None:
        number_format = config.number
        number = float(value) if _PLAIN_NUMBER.fullmatch(value) else parse_field_number(number_format, value)
        if number is None:
            return "format"
        if (number_format.min is not None and number < number_format.min) or (
            number_format.max is not None and number > number_format.max
        ):
            return "range"
    elif _has_format(field) and not is_valid_input(value, field.validator or ""):
        return "format"

    if config is not None and config.input_mask and not _matches_mask(config.input_mask, value):
        return "mask"

    if config is not None and config.validation is not None and config.validation.pattern:
        if not _matches_pattern(config.validation.pattern, value):
            return "pattern"

    if config is not None and config.max_length and _js_length(value) > config.max_length:
        return "length"
    return None


def get_date_field_limits(config: DateFieldConfig | None, now: date | None = None) -> DateFieldLimits:
    """Get the earliest and latest days a date field allows, as YYYY-MM-DD.

    Ports js-sdk Envelopes/Fields.ts getDateFieldLimits. "today" and limits
    like "today-18y" are worked out from the signer's own today, and today
    counts as both past and future. Month and year offsets keep a month-end
    day inside the target month, so January 31 plus a month is February 28.

    Example:
        # On December 2, 2026: DateFieldLimits(min="2026-01-01", max="2026-12-02")
        get_date_field_limits(DateFieldConfig(type="date", allowed="past", min="2026-01-01"))

    Args:
        config: The date field's config, or None.
        now: The day to count from. Defaults to today in local time.

    Returns:
        The limits, with None for a side the field doesn't limit.

    @sdkOperation envelope.getDateFieldLimits
    @sdkGroup Envelope
    @sdkPage Helpers
    """
    today_date = now if now is not None else date.today()
    year, month, day = today_date.year, today_date.month, today_date.day
    today = f"{year}-{month:02d}-{day:02d}"

    def resolve(limit: str | None) -> str | None:
        relative = _RELATIVE_DAY.fullmatch(limit) if limit is not None else None
        if relative is None:
            return limit

        amount = int(relative.group(1) or "0")
        unit = relative.group(2) or "d"
        if unit in ("d", "w"):
            shifted = date(year, month, day) + timedelta(days=amount * (7 if unit == "w" else 1))
            return shifted.isoformat()

        months = year * 12 + (month - 1) + amount * (12 if unit == "y" else 1)
        target_year, target_month = months // 12, months % 12 + 1
        last_day = monthrange(target_year, target_month)[1]
        return f"{target_year}-{target_month:02d}-{min(day, last_day):02d}"

    allowed = config.allowed if config is not None else None
    earliest = sorted(
        limit for limit in (today if allowed == "future" else None, resolve(config and config.min)) if limit
    )
    latest = sorted(limit for limit in (today if allowed == "past" else None, resolve(config and config.max)) if limit)
    return DateFieldLimits(min=earliest[-1] if earliest else None, max=latest[0] if latest else None)


def _date_outside_range(field: EnvelopeField) -> bool:
    # Date fields hold MM/dd/yyyy.
    config = _date_config(field)
    stored = _STORED_DATE.fullmatch(field.value or "")
    if config is None or stored is None:
        return False

    month, day, year = stored.groups()
    chosen = f"{year}-{month}-{day}"
    limits = get_date_field_limits(config)
    return (limits.min is not None and chosen < limits.min) or (limits.max is not None and chosen > limits.max)


def is_field_filled(field: EnvelopeField, all_recipient_fields: list[EnvelopeField]) -> bool:
    """Check whether an envelope field has been filled in.

    Ports js-sdk Envelopes/Fields.ts isFieldFilled. Text fields need a
    non-blank value that passes get_field_format_problem; dates need a value
    inside their config's allowed range; signature-like fields expect their
    marker values (signed, initialed, attached); timestamps count as filled
    because they are stamped automatically at submit; radio fields with a
    group count as filled when any field in the group is selected. One
    ported quirk: a dropdown with a null value counts as filled, because the
    js-sdk only treats the empty string as unfilled there.

    Args:
        field: The field to check.
        all_recipient_fields: Every field belonging to the same recipient,
            used to resolve radio groups.

    Returns:
        True when the field holds a submitted value.

    @sdkOperation envelope.isFieldFilled
    @sdkGroup Envelope
    @sdkPage Helpers
    """
    value = field.value
    match field.type:
        case "textarea" | "textbox":
            text = _js_trim(value or "")
            return text != "" and get_field_format_problem(field, text) is None

        case "signature":
            return value == "signed"

        case "initial":
            return value == "initialed"

        # Timestamp fields get automatically filled when the envelope is submitted.
        case "timestamp":
            return True

        case "date":
            return bool(value) and not _date_outside_range(field)

        case "attachment":
            return value == "attached"

        case "dropdown":
            return value != ""

        case "checkbox":
            return value == "true"

        case "radio":
            if field.group:
                return any(f.value == "true" for f in all_recipient_fields if f.group == field.group)

            return field.value == "true"

        case _:
            return False


def is_field_valid(field: EnvelopeField, all_recipient_fields: list[EnvelopeField]) -> bool:
    """Check whether an envelope field is ready to submit.

    Ports js-sdk Envelopes/Fields.ts isFieldValid. A required field has to be
    filled in. An optional field can be left empty, but a text field that has
    a value still has to pass get_field_format_problem, and a date has to fall
    within its config's allowed range. Read-only fields are always ready,
    since the signer can't change them.

    Args:
        field: The field to check.
        all_recipient_fields: Every field belonging to the same recipient,
            used to resolve radio groups.

    Returns:
        True when the field may be submitted.

    @sdkOperation envelope.isFieldValid
    @sdkGroup Envelope
    @sdkPage Helpers
    """
    if field.readonly:
        return True

    if field.required:
        return is_field_filled(field, all_recipient_fields)

    if field.type == "date":
        return not _date_outside_range(field)

    return (
        field.type not in ("textbox", "textarea")
        or get_field_format_problem(field, _js_trim(field.value or "")) is None
    )
