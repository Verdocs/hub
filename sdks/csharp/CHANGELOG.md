# @verdocs/csharp-sdk

## 1.2.0

### Minor Changes

- - New Clickwrap module for terms people accept with a checkbox: agreements, drafts, publishing, coverage, a person's status, acceptance sessions, headless outcomes, record lookup, and download links for certificates, replays, and evidence packages.
  - The four session calls (get the session, report events, accept, decline) take the session token as an argument and send it on that request only, so they never replace the endpoint's own session.
  - Python reaches it as `endpoint.clickwrap`, and C# as `endpoint.Clickwrap`.
  - New webhook events for recorded acceptances and declines: clickwrap_accepted and clickwrap_declined.
  - Records can be searched by agreement as well as by person or metadata.

## 1.1.0

### Minor Changes

- Login sessions (`endpoint.Sessions.GetSessionsAsync()`, `RevokeSessionAsync(id)`, `RevokeOtherSessionsAsync()`), two-factor authentication (`endpoint.Mfa.GetMfaStatusAsync()`, `EnrollMfaAsync()`, `VerifyMfaEnrollmentAsync(code)`, `RegenerateBackupCodesAsync(code)`, `DisableMfaAsync(code)`), and sign-in additions: `MfaOtpGrantRequest`, `MfaRecoveryCodeGrantRequest`, and `LoginCodeGrantRequest` on `AuthenticateAsync`; `MfaRequiredException` (a `VerdocsApiException`) thrown when the token endpoint answers with an MFA challenge; `GetSocialProvidersAsync()` and `GetSocialLoginUrl()`; PKCE helpers `Pkce.CreateCodeVerifier()` and `Pkce.CreateCodeChallenge()`. `User` gains `HasPassword`, `PasswordChangedAt`, `SignInProviders`, and `Mfa`; `VerdocsSession` gains `Sid`. `ApiKey` now matches the API (`GlobalAdmin`, `ProfileId`, `CreatedAt`, `LastUsedAt`); the `Permission` field, which the API never sent, is gone along with `ApiKeyPermission`.
