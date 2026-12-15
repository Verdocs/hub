---
"@verdocs/js-sdk": patch
---

- Added `ICreateFieldFromTextTag` for settings a document's text tags can't hold, such as a timestamp's `include_time`. `createEnvelope` and `createTemplate` accept these entries in `fields`, matched to placeholders by `alias` or to typed tags by `role_name` and `name`.
