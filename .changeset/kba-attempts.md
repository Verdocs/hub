---
"@verdocs/js-sdk": patch
---

- Added `recipient_kba_attempts` to organizations: how many KBA attempts each signer gets, 1 to 3. Admins set it with `updateOrganization`, and null goes back to the parent organization's setting, or 1 at the top level.
- Added `kba_attempts` to recipients: how many KBA attempts the signer has started. It resets to 0 when the sender resets the recipient.
- Added `supports_retries` to KBA verification requests. Signing UIs send it to say they can show challenge questions and let the signer try again. Without it, signers get one attempt and no challenge questions, as before.
- Added recipient matching: with `match_identifiers` on, the signer must enter the same date of birth and SSN last 4 the sender set in `dob` and `ssn_last_4`.
- Added `require_recipient_match` to organizations (read-only): whether KBA and ID check recipients must use recipient matching.
