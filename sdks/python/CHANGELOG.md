# @verdocs/python-sdk

## 1.2.0

### Minor Changes

- - New Clickwrap module for terms people accept with a checkbox: agreements, drafts, publishing, coverage, a person's status, acceptance sessions, headless outcomes, record lookup, and download links for certificates, replays, and evidence packages.
  - The four session calls (get the session, report events, accept, decline) take the session token as an argument and send it on that request only, so they never replace the endpoint's own session.
  - Python reaches it as `endpoint.clickwrap`, and C# as `endpoint.Clickwrap`.
  - New webhook events for recorded acceptances and declines: clickwrap_accepted and clickwrap_declined.
  - Records can be searched by agreement as well as by person or metadata.

## 1.1.0

### Minor Changes

- Login sessions (`endpoint.sessions.list()`, `revoke(session_id)`, `revoke_others()`), two-factor authentication (`endpoint.mfa.status()`, `enroll()`, `verify_enrollment(code)`, `regenerate_backup_codes(code)`, `disable(code)`), and sign-in additions: the `mfa-otp`, `mfa-recovery-code`, and `login-code` grants on `authenticate`; `MFARequiredError` raised when the token endpoint answers with an MFA challenge, with `is_mfa_required` and `get_mfa_challenge` helpers; `get_social_providers()` and `get_social_login_url()`; PKCE helpers `create_code_verifier()` and `create_code_challenge()`. `User` gains `has_password`, `password_changed_at`, `sign_in_providers`, and `mfa`; decoded user tokens gain `sid`. `ApiKey` now matches the API (`global_admin`, `profile_id`, `created_at`, `last_used_at`); the `permission` field, which the API never sent, is gone along with `ApiKeyPermission`.
