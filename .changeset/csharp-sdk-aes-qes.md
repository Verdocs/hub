---
"@verdocs/csharp-sdk": minor
---

- Advanced (AES) and qualified (QES) signatures through eID Easy. `Recipient`, `Role`, `CreateEnvelopeRecipient`, `CreateRoleRequest`, and `UpdateRoleRequest` gain `SignatureLevel` (`simple`, `advanced` or `qualified`). Signing sessions get `endpoint.Recipients.StartCertificateSessionAsync()` and `GetCertificateStateAsync()`, and `EnvelopePermissions` gains `IsAdvancedRecipient`, `IsQualifiedRecipient`, and `IsCertificateRecipient`.
- New types: `CertificateSignature`, `StartCertificateSessionRequest`, `StartCertificateSessionResponse`, `CertificateStateResponse`, `CertificateSignedHistoryDetail`, `CertificateErrorHistoryDetail`, and the `RecipientSignatureLevel`, `CertificateSignatureStatus`, `CertificateState`, `CertificateResult`, and `CertificateErrorReason` constants.
- Known values added: `EntitlementFeature.SignatureLevel` and `QesSandbox`, `UsageType.QesUsed` and `AesUsed`, the `HistoryEvent.RecipientQes*` and `RecipientAes*` events, and `EventName.RecipientQesInvited` and `RecipientAesInvited`.
