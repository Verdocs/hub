---
"@verdocs/python-sdk": minor
---

- Advanced (AES) and qualified (QES) signatures through eID Easy. Recipients, roles, envelope recipients, and role create/update params take `signature_level` (`simple`, `advanced` or `qualified`). Signing sessions get `endpoint.recipients.start_certificate_session()` and `get_certificate_state()`, and `verdocs.permissions` gains `is_advanced_recipient`, `is_qualified_recipient`, and `is_certificate_recipient`.
- New types: `CertificateSignature`, `CertificateSessionStartParams`, `CertificateSessionStartResponse`, `CertificateStateResponse`, `CertificateSignedHistoryDetail`, `CertificateErrorHistoryDetail`, `RecipientSignatureLevel`, `RequestableSignatureLevel`, `CertificateSignatureStatus`, `CertificateState`, `CertificateResult`, and `CertificateErrorReason`.
- Known values added: the `signature_level` and `qes_sandbox` entitlements, the `qes_used` and `aes_used` usage types, the `recipient:qes_*` and `recipient:aes_*` history events, and the `recipient:qes_invited` and `recipient:aes_invited` event names.
