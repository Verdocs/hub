// Writes src/verdocs/_number_locales.py: the slice of ICU number formatting data that
// verdocs.validators needs to mirror the js-sdk's Intl.NumberFormat calls without a CLDR
// dependency. Run from sdks/python with the Node version the js-sdk targets:
//
//   node scripts/generate_number_locales.mjs
//
// Add a locale or currency to the lists below and rerun; never edit the output by hand. The
// output is already in ruff format's layout, so the lint check passes without reformatting.

import fs from 'node:fs';

const LOCALES = [
  'af', 'af-ZA', 'ar', 'ar-AE', 'bg', 'bg-BG', 'ca', 'ca-ES', 'cs', 'cs-CZ', 'da', 'da-DK',
  'de', 'de-AT', 'de-BE', 'de-CH', 'de-DE', 'de-LU', 'el', 'el-GR',
  'en', 'en-AU', 'en-CA', 'en-GB', 'en-HK', 'en-IE', 'en-IN', 'en-NZ', 'en-PH', 'en-SG', 'en-US', 'en-ZA',
  'es', 'es-419', 'es-AR', 'es-CL', 'es-CO', 'es-ES', 'es-MX', 'es-PE', 'es-US',
  'et', 'et-EE', 'fi', 'fi-FI', 'fil', 'fil-PH',
  'fr', 'fr-BE', 'fr-CA', 'fr-CH', 'fr-FR', 'fr-LU', 'he', 'he-IL', 'hi', 'hi-IN', 'hr', 'hr-HR',
  'hu', 'hu-HU', 'id', 'id-ID', 'is', 'is-IS', 'it', 'it-CH', 'it-IT', 'ja', 'ja-JP', 'ko', 'ko-KR',
  'lt', 'lt-LT', 'lv', 'lv-LV', 'ms', 'ms-MY', 'nb', 'nb-NO', 'nl', 'nl-BE', 'nl-NL', 'no',
  'pl', 'pl-PL', 'pt', 'pt-BR', 'pt-PT', 'ro', 'ro-RO', 'ru', 'ru-RU', 'sk', 'sk-SK', 'sl', 'sl-SI',
  'sv', 'sv-FI', 'sv-SE', 'sw', 'sw-KE', 'th', 'th-TH', 'tr', 'tr-TR', 'uk', 'uk-UA', 'vi', 'vi-VN',
  'zh', 'zh-CN', 'zh-HK', 'zh-TW',
];

const CURRENCIES = ['AUD', 'BRL', 'CAD', 'CHF', 'CNY', 'EUR', 'GBP', 'INR', 'JPY', 'MXN', 'USD'];

// Currencies whose ICU default fraction digits aren't 2. Every other code gets 2.
const ODD_DIGIT_CURRENCIES = ['BHD', 'CLP', 'IQD', 'ISK', 'JOD', 'JPY', 'KRW', 'KWD', 'LYD', 'OMR', 'PYG', 'TND', 'UGX', 'VND', 'XAF', 'XOF'];

const NUMBER_PARTS = new Set(['integer', 'group', 'decimal', 'fraction']);

// A pattern with the number collapsed to {n} and the currency symbol to {c}.
const template = (parts) => {
  let out = '';
  for (const part of parts) {
    if (NUMBER_PARTS.has(part.type)) {
      if (!out.endsWith('{n}')) out += '{n}';
    } else if (part.type === 'currency') {
      out += '{c}';
    } else {
      out += part.value;
    }
  }
  return out;
};

const pyString = (value) => JSON.stringify(value).replace(/[\u007f-\uffff]/g, (c) => `\\u${c.charCodeAt(0).toString(16).padStart(4, '0')}`);

const rows = [];
for (const locale of LOCALES) {
  const decimal = new Intl.NumberFormat(locale);
  if (decimal.resolvedOptions().numberingSystem !== 'latn') {
    throw new Error(`${locale} doesn't write Latin digits; leave it out`);
  }

  const find = (parts, type) => parts.find((part) => part.type === type)?.value ?? '';
  const big = decimal.formatToParts(1234567.5);
  const integers = big.filter((part) => part.type === 'integer').map((part) => part.value.length);
  const primary = integers[integers.length - 1];
  const secondary = integers.length > 2 ? integers[integers.length - 2] : primary;
  const minGrouping = decimal.formatToParts(1234).some((part) => part.type === 'group') ? 1 : 2;

  const percent = new Intl.NumberFormat(locale, {style: 'percent'});
  // Sample the currency pattern with USD's narrow symbol, "$" everywhere, so ICU's
  // currency spacing (a space beside letter symbols like "CHF") doesn't leak into it.
  const dollar = new Intl.NumberFormat(locale, {style: 'currency', currency: 'USD', currencyDisplay: 'narrowSymbol'});
  // Some locales (de-AT, for one) group and mark decimals differently in money.
  const money = dollar.formatToParts(1234567.5);
  const symbols = {};
  for (const currency of CURRENCIES) {
    const symbol = find(new Intl.NumberFormat(locale, {style: 'currency', currency}).formatToParts(1), 'currency');
    if (symbol !== currency) symbols[currency] = symbol;
  }

  rows.push({
    locale,
    decimal: find(big, 'decimal'),
    group: find(big, 'group'),
    currencyDecimal: find(money, 'decimal'),
    currencyGroup: find(money, 'group'),
    primary,
    secondary,
    minGrouping,
    number: [template(decimal.formatToParts(1)), template(decimal.formatToParts(-1))],
    percent: [template(percent.formatToParts(1)), template(percent.formatToParts(-1))],
    currency: [template(dollar.formatToParts(1)), template(dollar.formatToParts(-1))],
    symbols,
  });
}

// A region that formats exactly like its language adds nothing, since lookups fall back
// from "de-AT" to "de" anyway, so we leave those rows out.
const byLocale = new Map(rows.map((row) => [row.locale, row]));
const sameAs = (a, b) => JSON.stringify({...a, locale: ''}) === JSON.stringify({...b, locale: ''});
const kept = rows.filter((row) => {
  const language = row.locale.split('-')[0];
  return row.locale === language || !byLocale.has(language) || !sameAs(row, byLocale.get(language));
});

const digits = Object.fromEntries(
  ODD_DIGIT_CURRENCIES.map((code) => [code, new Intl.NumberFormat('en', {style: 'currency', currency: code}).resolvedOptions().maximumFractionDigits]),
);

const lines = [
  '"""Number formatting data for verdocs.validators, generated from ICU. Do not edit by hand.',
  '',
  `Generated by scripts/generate_number_locales.mjs under Node ${process.versions.node} (ICU ${process.versions.icu}).`,
  'Each locale lists its decimal and group separators (for numbers, then money), its grouping sizes, and its',
  'number, percent, and currency patterns (positive, negative) with the number as {n}',
  'and the currency symbol as {c}, plus the symbols that differ from the ISO code.',
  '"""',
  '',
  'from __future__ import annotations',
  '',
  'from typing import NamedTuple',
  '',
  '',
  'class NumberLocale(NamedTuple):',
  '    decimal: str',
  '    group: str',
  '    currency_decimal: str',
  '    currency_group: str',
  '    primary_grouping: int',
  '    secondary_grouping: int',
  '    min_grouping: int',
  '    number: tuple[str, str]',
  '    percent: tuple[str, str]',
  '    currency: tuple[str, str]',
  '    symbols: dict[str, str]',
  '',
  '',
  'NUMBER_LOCALES: dict[str, NumberLocale] = {',
];
for (const row of kept) {
  lines.push(`    ${pyString(row.locale.toLowerCase())}: NumberLocale(`);
  lines.push(`        ${pyString(row.decimal)},`);
  lines.push(`        ${pyString(row.group)},`);
  lines.push(`        ${pyString(row.currencyDecimal)},`);
  lines.push(`        ${pyString(row.currencyGroup)},`);
  lines.push(`        ${row.primary},`);
  lines.push(`        ${row.secondary},`);
  lines.push(`        ${row.minGrouping},`);
  lines.push(`        (${pyString(row.number[0])}, ${pyString(row.number[1])}),`);
  lines.push(`        (${pyString(row.percent[0])}, ${pyString(row.percent[1])}),`);
  lines.push(`        (${pyString(row.currency[0])}, ${pyString(row.currency[1])}),`);
  const symbols = Object.entries(row.symbols);
  if (symbols.length === 0) {
    lines.push('        {},');
  } else {
    lines.push('        {');
    for (const [code, symbol] of symbols) {
      lines.push(`            ${pyString(code)}: ${pyString(symbol)},`);
    }
    lines.push('        },');
  }
  lines.push('    ),');
}
lines.push('}');
lines.push('');
lines.push('# ICU default fraction digits for currencies that differ from 2.');
lines.push('CURRENCY_DIGITS: dict[str, int] = {');
for (const [code, n] of Object.entries(digits)) {
  lines.push(`    ${pyString(code)}: ${n},`);
}
lines.push('}');
lines.push('');

fs.writeFileSync(new URL('../src/verdocs/_number_locales.py', import.meta.url), lines.join('\n'));
console.log(`Wrote ${kept.length} of ${rows.length} locales`);
