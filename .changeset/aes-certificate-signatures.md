---
"@verdocs/js-sdk": minor
---

- Recipients and roles accept `signature_level: 'advanced'` for an advanced electronic signature (AES). Advanced signers sign through eID Easy before any qualified signers.
- The `qes` entitlement is replaced by `signature_level`, which unlocks both `advanced` and `qualified`. `qes_sandbox` is unchanged.
- Added the `recipient:aes_*` history events, the `aes_used` usage type, `isAdvancedRecipient`, and `isCertificateRecipient` (true for both AES and QES recipients).
- The QES signing functions and types now cover both levels, and have been renamed to match:
  - `startQesSession`, `getQesState`, `getQesReturnUrl` and `consumeQesResult` are now `startCertificateSession`, `getCertificateState`, `getCertificateReturnUrl` and `consumeCertificateResult`.
  - `IStartQesSessionRequest`, `IStartQesSessionResponse`, `IQesStateResponse`, `IQesSignedHistoryDetail`, `IQesErrorHistoryDetail`, `TQesState`, `TQesResult` and `TQesErrorReason` are now `IStartCertificateSessionRequest`, `IStartCertificateSessionResponse`, `ICertificateStateResponse`, `ICertificateSignedHistoryDetail`, `ICertificateErrorHistoryDetail`, `TCertificateState`, `TCertificateResult` and `TCertificateErrorReason`.
  - `getCertificateState` returns `certificate_state`, and eID Easy sends the signer back with a `certificate_result` query parameter.
