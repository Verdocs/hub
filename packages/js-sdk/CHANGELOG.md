# @verdocs/js-sdk

## 6.22.0

### Minor Changes

- - Added `recipient_kba_attempts` to organizations: how many KBA attempts each signer gets, 1 to 3. Admins set it with `updateOrganization`, and null goes back to the parent organization's setting, or 1 at the top level.
  - Added `kba_attempts` to recipients: how many KBA attempts the signer has started. It resets to 0 when the sender resets the recipient.
  - Added `supports_retries` to KBA verification requests. Signing UIs send it to say they can show challenge questions and let the signer try again. Without it, signers get one attempt and no challenge questions, as before.
  - Added recipient matching: with `match_identifiers` on, the signer must enter the same date of birth and SSN last 4 the sender set in `dob` and `ssn_last_4`.
  - Added `require_recipient_match` to organizations (read-only): whether KBA recipients must use recipient matching.

## 6.21.0

### Minor Changes

- - New Clickwrap module for terms people accept with a checkbox: agreements, drafts, publishing, coverage, a person's status, acceptance sessions, headless outcomes, record lookup, and download links for certificates, replays, and evidence packages.
  - The four session calls (get the session, report events, accept, decline) take the session token as an argument and send it on that request only, so they never replace the endpoint's own session.
  - Python reaches it as `endpoint.clickwrap`, and C# as `endpoint.Clickwrap`.
  - New webhook events for recorded acceptances and declines: clickwrap_accepted and clickwrap_declined.
  - Records can be searched by agreement as well as by person or metadata.

### Patch Changes

- - Added `ICreateFieldFromTextTag` for settings a document's text tags can't hold, such as a timestamp's `include_time`. `createEnvelope` and `createTemplate` accept these entries in `fields`, matched to placeholders by `alias` or to typed tags by `role_name` and `name`.

## 6.20.1

### Patch Changes

- - Added `environment` to organizations: `production`, `uat`, or `development`. Owners switch it with `updateOrganization`, and `createOrganization` accepts it for a child organization.
  - Added `environment` to envelopes, recording the organization's environment when the envelope was created. Envelopes sent from a `development` organization carry a test-document watermark on every page.

## 6.20.0

### Minor Changes

- - Date field limits (`min` and `max`) accept "today" moved by days, weeks, months, or years, like "today-18y" or "today+30d", and `isFieldValid` checks them.
  - Added `getDateFieldLimits` to work out a date field's earliest and latest days from the signer's own today.
  - Date and timestamp field configs take a `format`, like "MMMM d, yyyy", for how the date is shown and printed.

### Patch Changes

- - Added `startQesSession`, `getQesState`, `getQesReturnUrl`, and `consumeQesResult` for recipients who sign with a qualified electronic signature (QES).
  - Recipients and roles accept an optional `signature_level`, and the QES history events, entitlements, and types have been added to match.

## 6.19.1

### Patch Changes

- - Added `updateTemplateDocument` to rename a template document or change its position.
  - Docs for `deleteTemplateDocument` now describe its actual response, the updated template.
  - Docs for `addBrandAppDomain` now describe the single CNAME record a custom signing domain needs.

## 6.19.0

### Minor Changes

- - Template roles can be optional. Set `required` to false on a role, and a send from the template that leaves it out drops that role and its fields.
  - Dry runs list the optional roles a send would leave out in `omitted_roles`.

## 6.18.0

### Minor Changes

- - Template analyses now suggest fields to place on templates that have none yet, such as a flat PDF. Each page's `placements` list the type, position, size, label, API name, and role of every suggested field.

### Patch Changes

- - Envelope history now records each step of a signing session: when a session starts, when a one-time code is sent, and each correct or incorrect entry, with the session ID, IP address, and attempt details.

## 6.17.0

### Minor Changes

- - Added `align` to text field settings, to line a value up with the left, center, or right of its box.

### Patch Changes

- - Docs have been updated to explain that AI field suggestions are for organizations with an active envelope plan.

## 6.16.12

### Patch Changes

- - `RolePermissions` now gives the deprecated `basic_user` role the same permissions as `member`, matching the API.
- - Added `createTemplateAnalysis`, `getTemplateAnalyses`, and `getTemplateAnalysis`, so template editors can ask a model to suggest field names, labels, types, formats, radio groups, conditional rules, and signers.
  - `IPipelineSettings` now includes `ai_field_suggestions`, which an admin turns on before anyone in the organization can ask for suggestions.

## 6.16.11

### Patch Changes

- - The `basic_user` role is now marked deprecated. Use `member`, which the API treats the same.
- - Docs have been updated to explain that deleting the default data catalog leaves the organization without one until an admin picks another.
  - Docs have been updated to explain that new templates start with the organization's default data catalog and keep it when the default changes.

## 6.16.10

### Patch Changes

- - Added `submitDataCatalog` to ask Verdocs to list a catalog's newest release in the public marketplace, and `withdrawDataCatalogSubmission` to withdraw it while it's in review.
  - `IDataCatalog` now includes `public_version` and, when getting one catalog, its newest `submission`.
  - Marketplace listings can now be `public` as well as `shared`, and a listing's `version` is the one your organization can import.

## 6.16.9

### Patch Changes

- - Data catalog imports now accept a CSV header row (`format: 'csv_header'`), with each column becoming a text key.
  - `createDataCatalog` now accepts `entries`, so a catalog can start from keys you've already reviewed.

## 6.16.8

### Patch Changes

- - `IPrefillResult` now includes `format_problems`, listing prefilled values that went in their field but don't fit its format, range, mask, pattern, or character limit.
  - `ICreateEnvelopeDirectlyRequest` now accepts `prefill_data` and `prefill_options`, so envelopes sent without a template can be filled from your data too.
  - Docs have been updated to describe prefill on envelopes sent without a template and the format checks strict mode now includes.
  - `IPrefillOptions` now includes `ignore_unused`, so strict mode can still list keys no field uses without rejecting the request for them.
  - `previewEnvelope` now accepts envelopes sent without a template.

## 6.16.7

### Patch Changes

- - Added `arrangeTemplateRoles` to move several roles between steps in one call, such as swapping two steps.
  - Added `renumberRoles`, which numbers a template's steps and roles the way the api stores them, so editors can show a move before the api replies.

## 6.16.6

### Patch Changes

- - `TEntitlement` now includes `custom_branding`, `sms`, and `kba_sandbox`.
  - KBA verification requests accept `sandbox_test_type`, so organizations in the KBA sandbox can choose whether a test signer passes, fails, or gets the sandbox questions.

## 6.16.5

### Patch Changes

- - Template and envelope fields have a `config` object with settings for their type, told apart by a `type` that matches the field's own. Text fields get a character limit, letter case, validation, an input mask, number formatting, and text fit; signatures and initials choose what prints under them; dates get an allowed range and can start on today; timestamps, checkboxes, radio buttons, dropdowns, and attachments get stamping options; and attachments can limit file types and sizes.
  - `config` replaces the `max_length`, `text_case`, `validation_pattern`, `validation_message`, and `input_mask` field properties from 6.16.3, which nothing used yet.
  - Added `formatFieldNumber` and `parseFieldNumber` to show and read number values the way their format's locale writes them.
  - `getFieldFormatProblem` reads `config`, and reports `range` for numbers outside their limits. `isFieldValid` and `isFieldFilled` also hold dates to their allowed range.

## 6.16.4

### Patch Changes

- - Template and envelope fields have `max_length`, `text_case`, `validation_pattern`, `validation_message`, and `input_mask` for text fields.
  - Added `getFieldFormatProblem` to check a text field's value against its format, mask, pattern, and character limit.
  - `isFieldFilled` and `isFieldValid` apply those same checks.
  - `isFieldValid` treats read-only fields as ready, so a prefilled value that doesn't match its format can't stop a signer from finishing.

## 6.16.3

### Patch Changes

- - Added an `ssn` validator, and `isFieldFilled` now enforces every validator from `getValidators` on text fields, not just email and phone. Validators it doesn't recognize are treated as plain text.
  - `isFieldValid` now checks optional text fields that have a value against their format, so an optional email field can be left empty but not filled with something that isn't an email address.
  - The `number` validator accepts separators, decimals, and a leading minus sign, and the `date` validator no longer accepts extra text after the date.

## 6.16.2

### Patch Changes

- - Added `getDataCatalogListing` to preview a marketplace catalog's keys before importing it, and marketplace search now matches publishers and keys too.

## 6.16.1

### Patch Changes

- - Data catalogs now report `has_unreleased_changes` when a shared or previously released catalog's live entries differ from its latest release.

## 6.16.0

### Minor Changes

- - Added data catalogs, which describe the keys an organization's templates are filled from: `getDataCatalogs`, `getDataCatalog`, `createDataCatalog` (from scratch, from a JSON sample or JSON Schema, or from the marketplace), `updateDataCatalog`, and `deleteDataCatalog`.
  - Added `saveDataCatalogEntries`, `updateDataCatalogEntry`, and `deleteDataCatalogEntry`. Admins' entries go live; members' entries become proposals for an admin to approve.
  - Added `releaseDataCatalogVersion`, `getDataCatalogVersions`, and `getDataCatalogMarketplace`, so a parent organization can share a catalog with the organizations below it.
  - Added `getDataCatalogUpdate` and `applyDataCatalogUpdate` for reviewing a newer version of an imported catalog key by key.
  - Templates and organizations gained `data_catalog_id` and `default_data_catalog_id`, and `getTemplateDataContract` reports whether each key is in the template's catalog.
  - Envelopes record the data catalog in effect when they're created, and `createEnvelope` accepts `data_catalog_id` to choose one.

## 6.15.0

### Minor Changes

- - Added `getTemplateDataContract`, which lists the data keys a template reads with their types, options, and whether each is needed, plus a JSON Schema for `prefill_data` and a hash that changes when the contract does.
  - Added `previewEnvelope`, which checks a template send and shows the value each field would get, without creating anything.

## 6.14.0

### Minor Changes

- - Added `prefill_data` to `createEnvelope`, which fills every field that has a `data_key` from your own data and returns a `prefill_result` with what was filled, what went unused, and what was missing.
  - Added `prefill_options.strict` to reject a request, creating nothing, when its keys don't line up with the template.

## 6.13.4

### Patch Changes

- - Added `data_key` to template and envelope fields, so a field can hold your own key for its value (such as `applicant.full_name`). Set it with `createField`, `updateField`, or on fields in a direct envelope request.

## 6.13.3

### Patch Changes

- - Added the `high_contrast` user preference, which turns on the Builder's high contrast mode.

## 6.13.2

### Patch Changes

- - Clarify the `cancel` and `reset` actions for `PUT /v2/envelopes/:id`.
  - Clarify the documentation on the `expired` envelope status, the `failed` recipient status, which envelopes the `inbox` view returns, that expiring an envelope doesn't set `canceled_at`, and that password sign-in always fails for accounts that only use social sign-in.
- - Added `updateMyPreferences` to save settings for the caller, such as which template builder to show.
  - `getMyUser` now returns the caller's `preferences`.

## 6.13.1

### Patch Changes

- - Added `getWebhookDeliveries` to list Webhook deliveries with filters for event, envelope, status, and date.
  - Added `getWebhookDelivery` to retrieve the payload for an individual delivery.
  - Added `resendWebhookDelivery` to retry a failed delivery.
  - Added `getWebhookDeliveryStats` to return daily Webhook delivery counts.
  - Failed deliveries are now retried automatically, and every attempt carries the same payload `id`. The signature docs now hash the payload's `data` field, which is what the API has always signed, and `getWebhooks`/`setWebhooks` note that secrets come back masked.

## 6.13.0

### Minor Changes

- - `addBrandAppDomain`, `removeBrandAppDomain`, and `verifyBrandAppDomain` allow creation and management of custom domains for hosting signing experiences.
- - The envelope status enum now provides an `expired` status (previously an expiration showed as `canceled`).
  - A recipient who fails authentication will have an explicit `failed` status.
  - `resetEnvelope()` now revives an expired envelope or one held up by a failed recipient.
  - `userCanResetEnvelope()` mirrors resetEnvelope's server-side checks, to help drive UI functionality like enabling/disabling a "Reset" button.
  - `requestFreshSigningLink()` allows a signer holding an expired invite to request a new one.
- - Field defaults accept booleans and numbers as well as strings in `createField`, `updateField`, as well as envelope field overrides. Note that to retain backwards compatibility, the API will still store them as text (e.g. `"true"`, `"10/08/2026"`, or `"1,234.50"`). This change is required to prepare for native type handling in field defaults and values.
- - Docs have been updated to clarify the role-rules for organization members, invitations, and API keys.
  - Refresh tokens will now be invalidated when keys are rotated, deleted, or reassigned to a different profile.
  - Docs have been updated to clarify how `default`, `readonly`, and `validator` work in template fields.
  - Docs have been updated to clarify that `duplicateTemplate` will assign ownership of the new template to the caller.
- - Added `endCurrentSession` to sign out of the current login session.
  - Added `sendTemplateFeedback` to send feedback about a template to the Verdocs team.
  - Refresh tokens are now only emitted by API-key based authentication flows.
  - Access tokens now include `grant` and `client_id` claims for API-key based authentication flows.
  - Docs for `updateOrganizationInvitation` clarified to note that `role` is the only field accepted.
  - Fixed an issue with `toggleTemplateStar` preventing it from working properly. Note that starring/unstarring a template does not count as an "update" and will not fire a Webhook or set `updated_at`.
  - `getTemplates` can now sort by `star_counter`.
  - Docs for `sender_name`, `sender_email`, `refreshToken`, `requestFreshSigningLink`, and `resetRecipient` now match the API.
  - `IBrand.email_display_name` is deprecated in favor of `email_sender_name`.

## 6.12.4

### Patch Changes

- Add `email_sender_name` to brands. This sets the default "from" name on emails when the brand is used. Note that custom email sender domain configurations will override this.

## 6.12.3

### Patch Changes

- Add `last_active_at` to the admin-only user record returned with organization members.

## 6.12.2

### Patch Changes

- Add `resetOrganizationMemberMFA` for org admins and owners, and `mfa_enabled` / `mfa_enrolled_at` on the admin-only user record returned with organization members.

## 6.12.1

### Patch Changes

- Envelope creation accepts an optional `brand_key`, pinning the new envelope to one of the organization's brands. The brand must belong to the organization the envelope is created under. Left unset, branding is resolved when the envelope is read, from the organization's default brand and then its parent's, which is the existing behavior.

## 6.12.0

### Minor Changes

- The JS SDK now lives in this monorepo and is published from here. This release merges the standalone repo's final state (6.11.1: login sessions, TOTP MFA, Google and Microsoft sign-in, the PKCE helpers, and the API key shape true-up) with the documentation and tooling work done here. Build moved from rollup-plugin-ts to tsup, TypeScript to 6.0, and TypeDoc to 0.28; the OpenAPI and SDK docs generators were updated for TypeDoc 0.28's comment placement. No runtime behavior changed beyond what the retry changeset already describes.
- Removed the axios-retry dependency. The four envelope-document retrieval calls that opted into it now use a small internal helper that retries once on timeout (ECONNABORTED/ETIMEDOUT); everything else is unchanged. This also fixes the broken CJS entry (dist/index.js previously threw at import time under Node's CJS loader due to an axios-retry interop bug) and adds a package exports map (types/import/require) alongside the existing main/module fields. Dual CJS+ESM output is unchanged. Note for consumers doing deep imports of dist paths: the exports map now restricts entry points to the package root.
