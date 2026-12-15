import { IEnvelope } from './Models';

export type TRequestStatus = 'OK' | 'ERROR';

export type TBasicResponse = { status: TRequestStatus, message?: string }

export type TTemplateSender = 'envelope_creator' | 'template_owner';

export type TTemplateAction =
  | 'create_personal'
  | 'create_org'
  | 'create_public'
  | 'read'
  | 'write'
  | 'delete'
  | 'change_visibility_personal'
  | 'change_visibility_org'
  | 'change_visibility_public';

export type TRecipientAction = 'submit' | 'decline' | 'prepare' | 'update';

/**
 * An envelope becomes 'expired' when it passes its expires_at before every recipient has acted. Unlike
 * 'canceled', the sender can bring it back with resetEnvelope().
 */
export type TEnvelopeStatus = 'complete' | 'pending' | 'in progress' | 'declined' | 'canceled' | 'expired';

/**
 * A recipient becomes 'failed' after too many wrong passcode, SMS, or email codes, or a failed or timed-out
 * KBA check. They cannot continue until the sender resets them with resetEnvelope() or resetRecipient().
 */
export type TRecipientStatus = 'invited' | 'opened' | 'signed' | 'submitted' | 'canceled' | 'pending' | 'declined' | 'failed';

export type TRecipientType = 'signer' | 'cc' | 'approver';

/**
 * The environment an organization works in. Every page of an envelope sent from a 'development' organization carries
 * a test-document watermark. Envelopes from 'uat' and 'production' organizations are not watermarked.
 */
export type TOrganizationEnvironment = 'production' | 'uat' | 'development';

/**
 * Plans provide access to Verdocs product features.
 */
// export type TPlan = 'env:essential' | 'org:standard';

export type TSortTemplateBy = 'created_at' | 'updated_at' | 'name' | 'last_used_at' | 'counter' | 'star_counter';

export type TAccessKeyType = 'email' | 'in_app' | 'in_person_link' | 'sms';

/** @deprecated. See envelope.created_at, .updated_at, and .canceled_at. */
export type TDeprecatedHistoryEvent = 'envelope:created' | 'envelope:completed';

export type THistoryEvent =
  | 'recipient:signed'
  | 'recipient:opened'
  | 'recipient:submitted'
  | 'recipient:prepared'
  | 'recipient:claimed'
  | 'recipient:agreed'
  | 'recipient:invited'
  | 'recipient:reminder'
  | 'recipient:delegated'
  | 'recipient:updated_info'
  | 'recipient:declined'
  | 'recipient:kba_verified'
  | 'recipient:kba_failed'
  | 'recipient:id_verified'
  | 'recipient:id_failed'
  | 'recipient:pin_verified'
  | 'recipient:pin_failed'
  | 'recipient:qes_invited'
  | 'recipient:qes_started'
  | 'recipient:qes_signed'
  | 'recipient:qes_error'
  | 'recipient:aes_invited'
  | 'recipient:aes_started'
  | 'recipient:aes_signed'
  | 'recipient:aes_error'
  | 'recipient:session_started'
  | 'recipient:otp_sent'
  | 'recipient:otp_verified'
  | 'recipient:otp_failed'
  | 'invitation:resent'
  | 'envelope:cc'
  | 'envelope:canceled'
  | 'envelope:expired'
  | 'envelope:reset'
  | 'owner:updated_recipient_info'
  | 'owner:get_in_person_link'
  | TDeprecatedHistoryEvent;

export type TEventDetail =
  | 'in_app'
  | 'mail'
  | 'signer'
  | 'sms'
  | 'reminder'
  | 'preparer'
  | 'manual'
  | 'in_person_link'
  | 'guest'
  | 'email'
  | ''
  | string; // Modification events have a string description

export type TEnvelopeUpdateResult = Omit<IEnvelope, 'histories' | 'recipients' | 'certificate' | 'document' | 'fields' | 'profile'>;

export type TEnvelopeDocumentType = 'attachment' | 'certificate';

/** How a text field changes the case of what the signer types. */
export type TFieldTextCase = 'upper' | 'lower';

/** How a text field shows its number. The stored value is always a plain number like 12450.5. */
export type TFieldNumberStyle = 'number' | 'currency' | 'percent';

/** How a date or timestamp field shows and prints its date. Date fields still store MM/dd/yyyy. */
export type TFieldDateFormat = 'MM/dd/yyyy' | 'dd/MM/yyyy' | 'yyyy-MM-dd' | 'MMMM d, yyyy' | 'd MMMM yyyy';

export type TFieldType =
  | 'signature'
  | 'initial'
  | 'checkbox'
  | 'radio'
  | 'textbox'
  | 'timestamp'
  | 'date'
  | 'dropdown'
  | 'textarea'
  | 'attachment'
  | 'payment';

/**
 * A field's starting value. The API stores it as text: booleans become "true" or "false", and numbers get thousands
 * separators ("12,345" or "1,234.50"). A date field given an ISO 8601 date starts out showing it as MM/dd/yyyy.
 */
export type TFieldDefault = string | number | boolean;

export type TWebhookEvent =
  | 'envelope_created'
  | 'envelope_completed'
  | 'envelope_canceled'
  | 'envelope_updated'
  | 'envelope_expired'
  | 'template_created'
  | 'template_updated'
  | 'template_deleted'
  | 'template_used'
  | 'recipient_submitted'
  | 'recipient_updated'
  | 'recipient_delegated'
  | 'kba_event'
  | 'entitlement_used'
  | 'recipient_invited'
  | 'recipient_reminded'
  | 'recipient_opened'
  | 'recipient_auth_fail'
  | 'recipient_disclosure_accepted'
  | 'recipient_docs_downloaded'
  | 'recipient_invite_failed'
  | 'recipient_declined'
  | 'organization_deleted'
  | 'clickwrap_accepted'
  | 'clickwrap_declined'

export const WEBHOOK_EVENTS = [
  'envelope_created',
  'envelope_completed',
  'envelope_canceled',
  'envelope_updated',
  'envelope_expired',
  'template_created',
  'template_updated',
  'template_deleted',
  'template_used',
  'recipient_submitted',
  'recipient_updated',
  'recipient_delegated',
  'kba_event',
  'entitlement_used',
  'recipient_invited',
  'recipient_reminded',
  'recipient_opened',
  'recipient_auth_fail',
  'recipient_disclosure_accepted',
  'recipient_docs_downloaded',
  'recipient_invite_failed',
  'recipient_declined',
  'organization_deleted',
  'clickwrap_accepted',
  'clickwrap_declined'
] as const;

export type TTemplateVisibility = 'private' | 'shared' | 'public';

export type TEntitlement =
  | 'envelope'
  | 'kba_auth'
  | 'passcode_auth'
  | 'sms_auth'
  | 'kba_id_auth'
  | 'id_auth'
  | 'custom_disclaimer'
  | 'custom_branding'
  | 'sms'
  | 'kba_sandbox'
  | 'signature_level'
  | 'qes_sandbox'
  | 'clickwrap';

/**
 * The authentication method(s) required for a recipient to access an envelope. "Passcode" will require a
 * PIN or passcode to be entered, which is intended to be known to the sender and recipient ahead of time
 * and communicated by means of their choosing. "SMS" and "Email" will send a one-time-code via the respective
 * channel for the recipient to enter. "KBA" will require the recipient to confirm personal information such
 * as prior addresses, phone numbers, etc. "ID" will require the recipient to perform full ID-based verification.
 */
export type TRecipientAuthMethod = 'kba' | 'passcode' | 'sms' | 'email' | 'id';

export type TRecipientAuthStep = TRecipientAuthMethod | null;

export type TUsageType =
  | 'envelope'
  | 'envelope_canceled'
  | 'envelope_completed'
  | 'envelope_expired'
  | 'sms_invite'
  | 'template'
  | 'auth_email'
  | 'auth_sms'
  | 'auth_kba'
  | 'auth_id'
  | 'auth_passcode'
  | 'qes_used'
  | 'aes_used';

/**
 * Methods for authenticating webhook requests.
 */
export type TWebhookAuthMethod = 'none' | 'hmac' | 'client_credentials';

export type TNotificationType = 'sms' | 'email' | 'app';

export type TRecipientSignatureLevel = 'simple' | 'advanced' | 'qualified';

/**
 * The signature levels a recipient or role can be created with. 'advanced' (AES) needs the organization's
 * 'signature_level' entitlement, and 'qualified' (QES) needs 'signature_level' or 'qes_sandbox'.
 */
export type TRequestableSignatureLevel = TRecipientSignatureLevel;

export type TCertificateSignatureStatus = 'prepared' | 'signed' | 'failed' | 'canceled' | 'expired';

/**
 * Where an 'advanced' or 'qualified' recipient stands in an envelope's certificate (AES/QES) phase, which starts once
 * every recipient has submitted. All 'advanced' signers go first, then all 'qualified' signers. The state is:
 * waiting for their turn, ready to sign with their eID, mid-session on eID Easy, or signed.
 */
export type TCertificateState = 'waiting' | 'ready' | 'in_progress' | 'signed';

/**
 * How a signer came back from eID Easy's page. The API adds it to the return_url passed to startCertificateSession as the
 * certificate_result query parameter. 'signed' means eID Easy finished, not that the signature is confirmed: poll getCertificateState
 * for that.
 */
export type TCertificateResult = 'signed' | 'fail' | 'cancel';

/**
 * Why an AES/QES attempt failed, in a 'recipient:aes_error' or 'recipient:qes_error' history entry:
 *   - prepare_failed: eID Easy rejected the documents, so the signer never reached its page.
 *   - not_qualified: The signer signed, but at a lower level than the recipient requires.
 *   - download_failed: The signed documents couldn't be retrieved after every retry.
 */
export type TCertificateErrorReason = 'prepare_failed' | 'not_qualified' | 'download_failed';

export type TEventName =
  | 'invitation:canceled'
  | 'transaction:completed'
  | 'envelope:failed'
  | 'envelope:expired'
  | 'envelope:declined'
  | 'envelope:cc'
  | 'recipient:reminder'
  | 'transaction:requested'
  | 'envelope:completed'
  | 'transaction:canceled'
  | 'user:invited'
  | 'recipient:invited'
  | 'recipient:qes_invited'
  | 'recipient:aes_invited'
  | 'envelope:canceled'
  | 'transaction:sent'
  | 'envelope:signed'
  | 'email:verify'
  | 'email:otp'
  | 'sms:otp'
  | 'password:reset'
  | 'recipient:question'
  | 'delegate:requested'
  | 'delegate:send_confirmed';
