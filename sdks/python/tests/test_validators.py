"""Validator and field-fill tests (js-sdk: Templates/Validators.ts, Envelopes/Fields.ts).

Each validator gets a valid and an invalid case, plus tests pinning the
js-sdk regex quirks we ported on purpose (search semantics, the date
anchoring bug, and empty-string tags). Fixture objects are built locally
with the wire models because importlib import mode keeps test modules from
importing each other.
"""

from __future__ import annotations

from datetime import date
from typing import Any

from verdocs.models import DateFieldConfig, EnvelopeField, FieldNumberFormat, Role
from verdocs.validators import (
    DateFieldLimits,
    format_field_number,
    get_date_field_limits,
    get_field_format_problem,
    get_validators,
    is_field_filled,
    is_field_valid,
    is_valid_email,
    is_valid_input,
    is_valid_phone,
    is_valid_role_name,
    is_valid_tag,
    parse_field_number,
)


def make_field(field_type: str = "textbox", value: str | None = None, **overrides: Any) -> EnvelopeField:
    data: dict[str, Any] = {
        "envelope_id": "envelope-1",
        "document_id": "document-1",
        "name": "field-1",
        "role_name": "Recipient 1",
        "type": field_type,
        "page": 1,
        "x": 10,
        "y": 10,
        "width": 150,
        "height": 15,
        "multiline": False,
        "is_valid": True,
        "value": value,
    }
    data.update(overrides)
    return EnvelopeField.model_validate(data)


def make_role(name: str) -> Role:
    return Role.model_validate(
        {
            "template_id": "template-1",
            "name": name,
            "type": "signer",
            "sequence": 1,
            "order": 1,
            "name_locked": False,
        }
    )


# Templates/Validators.ts


def test_get_validators_lists_the_js_sdk_names_in_order():
    assert get_validators() == ["email", "phone", "url", "postal_code", "number", "date"]


def test_is_valid_input_email():
    assert is_valid_input("test@example.com", "email") is True
    assert is_valid_input("not-an-email", "email") is False


def test_is_valid_input_phone():
    assert is_valid_input("(555) 123-4567", "phone") is True
    assert is_valid_input("+1 555 123 4567", "phone") is True
    assert is_valid_input("no digits here", "phone") is False


def test_is_valid_input_phone_matches_substrings_like_regexp_test():
    # The js pattern has no anchors and RegExp.test scans the whole string,
    # so a phone number anywhere in the value passes. Ported semantics.
    assert is_valid_input("call me at 5551234567 ok", "phone") is True


def test_is_valid_input_url():
    assert is_valid_input("https://verdocs.com/sign", "url") is True
    assert is_valid_input("http://www.example.org", "url") is True
    assert is_valid_input("verdocs.com", "url") is False


def test_is_valid_input_postal_code():
    assert is_valid_input("94105", "postal_code") is True
    assert is_valid_input("SW1A 1AA", "postal_code") is True
    assert is_valid_input("ab", "postal_code") is False


def test_is_valid_input_number():
    assert is_valid_input("12345", "number") is True
    assert is_valid_input("12.5", "number") is False
    assert is_valid_input("12a45", "number") is False


def test_is_valid_input_number_rejects_unicode_digits():
    # JS \d is ASCII-only; re.ASCII keeps the port exact, so Arabic-Indic
    # digits (U+0661..) fail here just like in the js-sdk.
    assert is_valid_input("\u0661\u0662\u0663", "number") is False


def test_is_valid_input_date():
    assert is_valid_input("2026-01-31", "date") is True
    assert is_valid_input("01/31/2026", "date") is True
    assert is_valid_input("January 31", "date") is False


def test_is_valid_input_date_anchoring_quirk():
    # Ported js-sdk bug: the ^ binds only to the YYYY-MM-DD alternative and
    # the $ only to the MM-DD-YYYY one, so trailing or leading garbage can
    # still match.
    assert is_valid_input("2026-01-31 with trailing text", "date") is True
    assert is_valid_input("note from 01/31/2026", "date") is True


def test_is_valid_input_unknown_validator():
    assert is_valid_input("anything", "ssn") is False


def test_is_valid_email():
    assert is_valid_email("test@example.com") is True
    assert is_valid_email("not-an-email") is False
    assert is_valid_email("") is False
    assert is_valid_email(None) is False


def test_is_valid_phone():
    assert is_valid_phone("+1 (555) 123-4567") is True
    assert is_valid_phone("letters only") is False
    assert is_valid_phone("") is False
    assert is_valid_phone(None) is False


def test_is_valid_role_name():
    roles = [make_role("Signer 1"), make_role("Signer 2")]

    assert is_valid_role_name("Signer 1", roles) is True
    assert is_valid_role_name("signer 1", roles) is False
    assert is_valid_role_name("Signer 3", roles) is False
    assert is_valid_role_name("Signer 1", []) is False


def test_is_valid_tag():
    assert is_valid_tag("alpha-1", []) is True
    assert is_valid_tag("has space", []) is False
    assert is_valid_tag("a" * 33, []) is False
    # A known tag passes regardless of format.
    assert is_valid_tag("has space", ["has space"]) is True
    assert is_valid_tag("a" * 33, ["a" * 33]) is True


def test_is_valid_tag_accepts_the_empty_string():
    # Ported js-sdk quirk: the pattern quantifier is {0,32}, so "" passes.
    assert is_valid_tag("", []) is True


# Envelopes/Fields.ts


def test_is_field_filled_textbox():
    assert is_field_filled(make_field(value="hello"), []) is True
    assert is_field_filled(make_field(value="   "), []) is False
    assert is_field_filled(make_field(value=""), []) is False
    assert is_field_filled(make_field(value=None), []) is False


def test_is_field_filled_textarea_uses_the_text_rules():
    assert is_field_filled(make_field("textarea", value="notes"), []) is True
    assert is_field_filled(make_field("textarea", value="  "), []) is False


def test_is_field_filled_textbox_email_validator():
    assert is_field_filled(make_field(value="test@example.com", validator="email"), []) is True
    assert is_field_filled(make_field(value="not-an-email", validator="email"), []) is False
    assert is_field_filled(make_field(value=None, validator="email"), []) is False


def test_is_field_filled_textbox_phone_validator():
    assert is_field_filled(make_field(value="(555) 123-4567", validator="phone"), []) is True
    assert is_field_filled(make_field(value="letters only", validator="phone"), []) is False


def test_is_field_filled_textbox_checks_every_known_validator():
    # The js-sdk now runs any known validator through getFieldFormatProblem, not just email and phone.
    assert is_field_filled(make_field(value="not a number", validator="number"), []) is False
    assert is_field_filled(make_field(value="12345", validator="number"), []) is True


def test_is_field_filled_textbox_unknown_validator_is_plain_text():
    assert is_field_filled(make_field(value="anything", validator="made-up"), []) is True


def test_is_field_filled_signature():
    assert is_field_filled(make_field("signature", value="signed"), []) is True
    assert is_field_filled(make_field("signature", value="pending"), []) is False
    assert is_field_filled(make_field("signature", value=None), []) is False


def test_is_field_filled_initial():
    assert is_field_filled(make_field("initial", value="initialed"), []) is True
    assert is_field_filled(make_field("initial", value=""), []) is False


def test_is_field_filled_timestamp_is_always_filled():
    # Timestamp fields get automatically filled when the envelope is submitted.
    assert is_field_filled(make_field("timestamp", value=None), []) is True


def test_is_field_filled_date():
    assert is_field_filled(make_field("date", value="2026-01-31"), []) is True
    assert is_field_filled(make_field("date", value=""), []) is False
    assert is_field_filled(make_field("date", value=None), []) is False


def test_is_field_filled_attachment():
    assert is_field_filled(make_field("attachment", value="attached"), []) is True
    assert is_field_filled(make_field("attachment", value=None), []) is False


def test_is_field_filled_dropdown():
    assert is_field_filled(make_field("dropdown", value="option-1"), []) is True
    assert is_field_filled(make_field("dropdown", value=""), []) is False


def test_is_field_filled_dropdown_null_quirk():
    # Ported js-sdk quirk: only the empty string counts as unfilled for
    # dropdowns, so a null value passes the check.
    assert is_field_filled(make_field("dropdown", value=None), []) is True


def test_is_field_filled_checkbox():
    assert is_field_filled(make_field("checkbox", value="true"), []) is True
    assert is_field_filled(make_field("checkbox", value="false"), []) is False
    assert is_field_filled(make_field("checkbox", value=None), []) is False


def test_is_field_filled_radio_without_a_group():
    assert is_field_filled(make_field("radio", value="true"), []) is True
    assert is_field_filled(make_field("radio", value="false"), []) is False


def test_is_field_filled_radio_group_looks_across_the_group():
    field = make_field("radio", value=None, group="choices")
    selected_sibling = make_field("radio", value="true", group="choices", name="field-2")
    unselected_sibling = make_field("radio", value="false", group="choices", name="field-3")
    other_group = make_field("radio", value="true", group="other", name="field-4")

    assert is_field_filled(field, [field, selected_sibling, unselected_sibling]) is True
    assert is_field_filled(field, [field, unselected_sibling]) is False
    assert is_field_filled(field, [field, other_group]) is False


def test_is_field_filled_unknown_type():
    assert is_field_filled(make_field("payment", value="paid"), []) is False


def test_is_field_valid():
    assert is_field_valid(make_field(value="hello", required=True), []) is True
    assert is_field_valid(make_field(value=None, required=True), []) is False
    assert is_field_valid(make_field(value=None, required=False), []) is True
    # required is nullable on the wire; null means optional.
    assert is_field_valid(make_field(value=None), []) is True


def test_is_field_valid_optional_text_fields_still_check_their_format():
    # An optional field may be empty, but a value it does have must pass its format.
    assert is_field_valid(make_field(value="not-an-email", validator="email", required=False), []) is False
    assert is_field_valid(make_field(value="", validator="email", required=False), []) is True
    assert is_field_valid(make_field(value="jordan@example.com", validator="email", required=False), []) is True


# Expected strings below come from Node 24's Intl.NumberFormat (ICU 78), which the js-sdk calls.


def number_format(style: str, locale: str | None = None, **extra: Any) -> FieldNumberFormat:
    return FieldNumberFormat(style=style, locale=locale, **extra)


def test_format_field_number_matches_intl():
    assert format_field_number(number_format("currency", "en-US"), "12450.5") == "$12,450.50"
    assert format_field_number(number_format("number", "de-DE", decimals=2), "12450.5") == "12.450,50"
    assert format_field_number(number_format("number", "en-IN"), "1234567.891") == "12,34,567.891"
    assert format_field_number(number_format("percent", "en-US"), "12.345") == "12.35%"
    assert format_field_number(number_format("number", "en-US", decimals=2), "1.005") == "1.01"
    assert format_field_number(number_format("number", "de-CH"), "1234567.5") == "1'234'567.5"
    assert format_field_number(number_format("number", "en-US"), "-0") == "-0"


def test_format_field_number_follows_locale_details():
    # pl only groups from five digits up.
    assert format_field_number(number_format("number", "pl"), "1234") == "1234"
    assert format_field_number(number_format("number", "pl"), "12345") == "12\u00a0345"
    # de-AT groups money with dots but plain numbers with spaces.
    assert format_field_number(number_format("number", "de-AT"), "12450.5") == "12\u00a0450,5"
    assert format_field_number(number_format("currency", "de-AT", currency="EUR"), "12450.5") == "\u20ac\u00a012.450,50"
    assert (
        format_field_number(number_format("currency", "fr-FR", currency="EUR"), "-1234.5")
        == "-1\u202f234,50\u00a0\u20ac"
    )
    # JPY has no minor unit; a letter symbol gets a space before the digits.
    assert format_field_number(number_format("currency", "en-US", currency="JPY"), "1234.5") == "\u00a51,235"
    assert format_field_number(number_format("currency", "en-US", currency="CHF"), "12") == "CHF\u00a012.00"


def test_format_field_number_returns_unformattable_values_unchanged():
    assert format_field_number(None, "12") == "12"
    assert format_field_number(number_format("number"), "12,5") == "12,5"
    assert format_field_number(number_format("number"), None) == ""
    # Intl.NumberFormat throws on these, and the js-sdk falls back to the value.
    assert format_field_number(number_format("number", "en_US"), "12") == "12"
    assert format_field_number(number_format("unit"), "12") == "12"
    assert format_field_number(number_format("currency", currency="US"), "12") == "12"
    # An unknown locale falls back the way ICU does.
    assert format_field_number(number_format("number", "xx-YY"), "1234.5") == "1,234.5"


def test_parse_field_number_reads_the_locale_format():
    assert parse_field_number(number_format("number", "de-DE"), "12.450,50") == 12450.5
    assert parse_field_number(number_format("currency", "en-US"), "$12,450.50") == 12450.5
    assert parse_field_number(number_format("currency", "en-US"), "($12.50)") == -12.5
    assert parse_field_number(None, "\u22125") == -5
    assert parse_field_number(number_format("number", "de-DE"), "1,2,3") is None
    assert parse_field_number(number_format("number"), "abc") is None
    assert parse_field_number(number_format("number", "en_US"), "12") is None


def test_get_field_format_problem_runs_checks_in_order():
    number_field = make_field(config={"type": "textbox", "number": {"style": "number", "locale": "de-DE", "max": 100}})
    assert get_field_format_problem(number_field, "") is None
    assert get_field_format_problem(number_field, "12,5") is None
    assert get_field_format_problem(number_field, "12.5") is None
    assert get_field_format_problem(number_field, "abc") == "format"
    # "1.000" reads as a plain number (1), the way number fields store values; the locale's form is "1.000,5".
    assert get_field_format_problem(number_field, "1.000") is None
    assert get_field_format_problem(number_field, "1.000,5") == "range"

    assert get_field_format_problem(make_field(validator="email"), "jordan@example") == "format"

    masked = make_field(config={"type": "textbox", "input_mask": "(___) ___-____"})
    assert get_field_format_problem(masked, "(555) 012-3456") is None
    assert get_field_format_problem(masked, "555-012-3456") == "mask"

    patterned = make_field(config={"type": "textbox", "validation": {"pattern": "[A-Z]{2}\\d+"}})
    assert get_field_format_problem(patterned, "AB12") is None
    # The pattern has to match the whole value.
    assert get_field_format_problem(patterned, "xAB12") == "pattern"
    # A broken pattern never blocks a signer.
    broken = make_field(config={"type": "textbox", "validation": {"pattern": "["}})
    assert get_field_format_problem(broken, "anything") is None

    limited = make_field(config={"type": "textarea", "max_length": 3})
    assert get_field_format_problem(limited, "abcd") == "length"


def test_get_date_field_limits():
    today = date(2026, 12, 2)
    config = DateFieldConfig(type="date", allowed="past", min="2026-01-01")
    assert get_date_field_limits(config, today) == DateFieldLimits(min="2026-01-01", max="2026-12-02")

    adult = DateFieldConfig(type="date", max="today-18y")
    assert get_date_field_limits(adult, today) == DateFieldLimits(min=None, max="2008-12-02")

    # Month offsets keep a month-end day inside the target month.
    month_end = DateFieldConfig(type="date", min="today+1m")
    assert get_date_field_limits(month_end, date(2026, 1, 31)).min == "2026-02-28"
    weeks = DateFieldConfig(type="date", allowed="future", max="today+2w")
    assert get_date_field_limits(weeks, today) == DateFieldLimits(min="2026-12-02", max="2026-12-16")
    assert get_date_field_limits(None, today) == DateFieldLimits(min=None, max=None)


def test_date_fields_outside_their_range_are_not_filled():
    config = {"type": "date", "min": "2020-01-01", "max": "2020-12-31"}
    inside = make_field("date", value="06/15/2020", config=config)
    outside = make_field("date", value="06/15/2021", config=config)

    assert is_field_filled(inside, []) is True
    assert is_field_filled(outside, []) is False
    assert is_field_valid(outside.model_copy(update={"required": False}), []) is False
    assert is_field_valid(outside.model_copy(update={"readonly": True}), []) is True
