---
"@verdocs/js-sdk": patch
---

- Added `recipient_kba_attempts` to organizations: how many KBA attempts each signer gets, 1 to 3. Admins set it with `updateOrganization`, and null goes back to the parent organization's setting, or 1 at the top level.
- Added `kba_attempts` to recipients: how many KBA attempts the signer has started. It resets to 0 when the sender resets the recipient.
