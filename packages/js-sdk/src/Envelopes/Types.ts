import type {TEnvelopeStatus, TFieldDefault, TFieldType, TQesErrorReason, TQesState, TRecipientAuthMethod, TRecipientIdVerificationLevel, TRecipientStatus, TRecipientType} from '../BaseTypes';
import type {TRequestableSignatureLevel} from '../BaseTypes';
import type {IDropdownOption, IEnvelope, IInitial, IRecipient, ISignature, TAccessKey, TFieldConfig} from '../Models';

export interface IEnvelopesSearchResult {
  page: number;
  total: number;
  result: IEnvelope[];
}

export interface IDocumentSearchOptions {
  rows?: number;
  page?: number;
  sort_by?: 'updated_at' | 'created_at';
  ascending?: boolean;
  is_owner?: boolean;
  is_recipient?: boolean;
  envelope_status?: TEnvelopeStatus[];
  recipient_status?: TRecipientStatus[];
}

export interface ICreateEnvelopeRecipientFromTemplate {
  /**
   * Unique identifier for the recipient. When using a template, must match one of the pre-defined roles in the template's Recipients list.
   */
  role_name: string;

  /** The name of the recipient as it will be displayed in reports and queries, e.g. 'Paige Turner'. */
  first_name: string;
  last_name: string;

  /** The email address of the recipient. One of `email` or `phone` must be provided. */
  email?: string;

  /**
   * The phone number of the recipient. One of `email` or `phone` must be provided. If `phone` is included, the
   * recipient will receive an SMS notification for the document.
   */
  phone?: string;

  /** Whether the recipient may delegate their tasks to others. Should be false for most standard workflows. */
  delegator?: boolean;

  /**
   * 'qualified' recipients finish by signing every document with their eID (a QES), once all recipients have submitted.
   * Requires the organization's 'qes' or 'qes_sandbox' entitlement. Can't be changed after the envelope is created.
   */
  signature_level?: TRequestableSignatureLevel;

  /** Decide between "Id Verification" and "Id Verification Plus" */
  id_verification_level?: TRecipientIdVerificationLevel;

  /** A custom message to include in the email or SMS invitation. May be left blank for a default message. */
  message?: string;

  /** To enable authentication for the recipient, set to 'pin' or 'identity'. */
  auth_methods?: TRecipientAuthMethod[];

  /** If Passcode-based authentication is used, the passcode to challenge the user to enter. */
  passcode?: string;

  /**
   * If SMS-based authentication is used, the phone number to which one-time codes should be sent.
   * NOTE: This may be different from the phone number used for notifications, but leaving it blank
   * will trigger an error rather than defaulting to the notifications phone number to avoid mistaken
   * assumptions (e.g. if SMS notifications are not enabled for the organization, but SMS authentication
   * is).
   */
  phone_auth?: string;

  /** Pre-fill KBA address for the recipient, if known. */
  address?: string;
  /** Pre-fill KBA city for the recipient, if known. */
  city?: string;
  /** Pre-fill KBA state for the recipient, if known. */
  state?: string;
  /** Pre-fill KBA zip for the recipient, if known. */
  zip?: string;
  /** The recipient's date of birth, for KBA. Never shown to the signer. Checked against what they enter only when match_identifiers is true. */
  dob?: string;
  /** The last 4 digits of the recipient's SSN, for KBA. Never shown to the signer. Checked against what they enter only when match_identifiers is true. */
  ssn_last_4?: string;
  /** If true, KBA fails the signer unless the dob and ssn_last_4 they enter match the ones set here. Requires both values, and KBA as an auth method. A mismatch gets three tries. */
  match_identifiers?: boolean;
}

export interface ICreateEnvelopeRecipientDirectly {
  /** The type of role to create. Most participants in standard flows will be "signer" recipients. */
  type: TRecipientType;

  /**
   * Unique identifier for the recipient. When using a template, must match one of the pre-defined roles in the template's Recipients list.
   */
  role_name: string;

  /** The name of the recipient as it will be displayed in reports and queries, e.g. 'Paige Turner'. */
  first_name: string;
  last_name: string;

  /** The email address of the recipient. One of `email` or `phone` must be provided. */
  email?: string;

  /**
   * The phone number of the recipient. One of `email` or `phone` must be provided. If `phone` is included, the
   * recipient will receive an SMS notification for the document.
   */
  phone?: string;

  /**
   * The 1-based sequence number for the recipient. This can be used to override the template's workflow. Recipients
   * are processed in parallel for each matching sequence number (e.g. all recipients at level "1" may act in parallel)
   * and in series between sequence numbers (e.g. all recipients at level "1" must complete their tasks before
   * recipients at level "2" may act).
   */
  sequence?: number;

  /**
   * The 1-based order within the sequence for the recipient. Recipients at the same sequence act in parallel, so
   * this is only for display purposes.
   */
  order?: number;

  /** Whether the recipient may delegate their tasks to others. Should be false for most standard workflows. */
  delegator?: boolean;

  /**
   * 'qualified' recipients finish by signing every document with their eID (a QES), once all recipients have submitted.
   * Requires the organization's 'qes' or 'qes_sandbox' entitlement. Can't be changed after the envelope is created.
   */
  signature_level?: TRequestableSignatureLevel;

  /** A custom message to include in the email or SMS invitation. May be left blank for a default message. */
  message?: string;

  /** To enable authentication for the recipient, set to 'pin' or 'identity'. */
  auth_methods?: TRecipientAuthMethod[];

  /** If Passcode-based authentication is used, the passcode to challenge the user to enter. */
  passcode?: string;

  /**
   * If SMS-based authentication is used, the phone number to which one-time codes should be sent.
   * NOTE: This may be different from the phone number used for notifications, but leaving it blank
   * will trigger an error rather than defaulting to the notifications phone number to avoid mistaken
   * assumptions (e.g. if SMS notifications are not enabled for the organization, but SMS authentication
   * is).
   */
  phone_auth?: string;

  /** Pre-fill KBA address for the recipient, if known. */
  address?: string;
  /** Pre-fill KBA city for the recipient, if known. */
  city?: string;
  /** Pre-fill KBA state for the recipient, if known. */
  state?: string;
  /** Pre-fill KBA zip for the recipient, if known. */
  zip?: string;
  /** The recipient's date of birth, for KBA. Never shown to the signer. Checked against what they enter only when match_identifiers is true. */
  dob?: string;
  /** The last 4 digits of the recipient's SSN, for KBA. Never shown to the signer. Checked against what they enter only when match_identifiers is true. */
  ssn_last_4?: string;
  /** If true, KBA fails the signer unless the dob and ssn_last_4 they enter match the ones set here. Requires both values, and KBA as an auth method. A mismatch gets three tries. */
  match_identifiers?: boolean;
}
export interface IRecipientDisclosureAgreeBody {
  locale?: string | null;
  timezone?: string | null;
}

export interface IRecipientSubmitBody {
  locale?: string | null;
  timezone?: string | null;
}

export interface ISignerTokenResponse {
  /**
   * An access token that may be used with a VerdocsEndpoint to perform signing operations.
   * When signing, the caller's "authentication" status will be recorded as "in-person".
   */
  access_token: string;
  /**
   * A copy of the envelope related to the signing session. This is almost always needed when
   * a signing session is being started, so it is included here for convenience.
   */
  envelope: IEnvelope;
  /**
   * A copy of the recipient record related to the signing session. This is almost always needed when
   * a signing session is being started, so it is included here for convenience.
   */
  recipient: IRecipient;
  /**
   * Stored signature blocks for the recipient. All entries are returned to support workflows in
   * which that is required, but for most use-cases, only the first entry should be used.
   */
  signatures?: ISignature[];
  /**
   * Stored initials blocks for the recipient. All entries are returned to support workflows in
   * which that is required, but for most use-cases, only the first entry should be used.
   */
  initials?: IInitial[];
  /** The org's default brand, if one is set. Contains style_overrides CSS and other branding fields. */
  brand?: Record<string, any> | null;
}

export interface IStartQesSessionRequest {
  /**
   * Where eID Easy sends the signer back to, with qes_result ('signed', 'fail' or 'cancel') added. Usually the signing
   * page itself, so the signer lands back in the same session. Must be http or https. Defaults to the signer's signing link.
   */
  return_url?: string;
}

export interface IStartQesSessionResponse {
  /** eID Easy's hosted signing page. Send the signer's whole window there: it hands off to Mobile-ID, Smart-ID and card readers. */
  signing_page_url: string;
}

export interface IQesStateResponse {
  /** Where the signer stands in the envelope's QES phase, or null if they aren't a 'qualified' recipient. */
  qes_state: TQesState | null;
}

/** The event_detail of a 'recipient:qes_signed' history entry, as JSON. */
export interface IQesSignedHistoryDetail {
  signer_name?: string | null;
  signer_country?: string | null;
  /** e.g. 'mid-signature' (Mobile-ID) or 'smart-id-signature' */
  signing_method?: string | null;
  /** Whether eID Easy validated the signature's long-term baseline for every document */
  baseline_verified?: boolean;
}

/** The event_detail of a 'recipient:qes_error' history entry, as JSON. */
export interface IQesErrorHistoryDetail {
  reason: TQesErrorReason;
  /** For 'not_qualified': the level eID Easy reported instead */
  signature_level?: string | null;
}

export interface IInPersonLinkResponse {
  /** A valid Verdocs Web URL that hosts a signing experience. */
  link: string;
  /**
   * An access token that may be used with a VerdocsEndpoint to perform signing operations.
   * When signing, the caller's "authentication" status will be recorded as "in-person".
   */
  access_token: string;
  /**
   * The access key that matches the signing session. May be used for later initiation requests
   * if in-person signing was desired, but not necessarily instant (e.g. to hand-off to a
   * companion application. **NOTE: Access keys are as sensitive as Bearer Tokens and must be
   * protected from theft and unauthorized sharing!**
   */
  access_key: TAccessKey;
  /**
   * A copy of the envelope related to the signing session. This is almost always needed when
   * a signing session is being started, so it is included here for convenience.
   */
  envelope: IEnvelope;
  /**
   * A copy of the recipient record related to the signing session. This is almost always needed when
   * a signing session is being started, so it is included here for convenience.
   */
  recipient: IRecipient;
}

export interface IUpdateRecipientStatus {
  first_name?: string;
  last_name?: string;
  agreed?: boolean;
  action?: 'prepare' | 'update';
}

export interface ICreateEnvelopeReminderRequest {
  setup_time: number;
  interval_time: number;
}

export interface IUpdateRecipientParams {
  /** Trigger a reminder invite, or fully reset the recipient's status. */
  action?: 'remind' | 'reset';
  /** The name of the recipient as it will be displayed in reports and queries, e.g. 'Paige Turner'. */
  first_name?: string;
  last_name?: string;
  /** The email address of the recipient. If changed, a new invite will be sent. */
  email?: string;
  /** The phone number of the recipient. If changed, a new invite will be sent. */
  phone?: string;
  /** A custom message to include in the email or SMS invitation. May be left blank for a default message. */
  message?: string;
  /** If Passcode-based authentication is used, the passcode to challenge the user to enter. May only be changed if the recipient has not already completed passcode-based auth. */
  passcode?: string;
  /** If KBA-based authentication is used, the recipient's address to prefill. May only be changed if the recipient has not already completed KBA-based auth. */
  address?: string;
  /** If KBA-based authentication is used, the recipient's city to prefill. May only be changed if the recipient has not already completed KBA-based auth. */
  city?: string;
  /** If KBA-based authentication is used, the recipient's state to prefill. May only be changed if the recipient has not already completed KBA-based auth. */
  state?: string;
  /** If KBA-based authentication is used, the recipient's zip code to prefill. May only be changed if the recipient has not already completed KBA-based auth. */
  zip?: string;
  /** The recipient's date of birth, for KBA. Never shown to the signer. Checked against what they enter only when match_identifiers is true. May only be changed if the recipient has not already completed KBA-based auth. */
  dob?: string;
  /** The last 4 digits of the recipient's SSN, for KBA. Never shown to the signer. Checked against what they enter only when match_identifiers is true. May only be changed if the recipient has not already completed KBA-based auth. */
  ssn_last_4?: string;
  /** If true, KBA fails the signer unless the dob and ssn_last_4 they enter match the ones set here. Requires both values, and KBA as an auth method. A mismatch gets three tries. May only be changed if the recipient has not already completed KBA-based auth. */
  match_identifiers?: boolean;
  /** If set, the recipient will not be allowed to change their legal name. */
  name_locked?: string;
}

export interface ICreateEnvelopeDocumentFromData {
  /** The order in which the document should be displayed. */
  order?: number;
  /** Override the detected MIME type for the document. */
  mime?: string;
  /** The name of the document. Will be used to generate the final filename. */
  name?: string;
  /** Base-64 encoded content of the document. */
  data: string;
}

export interface ICreateEnvelopeDocumentFromUri {
  /** The order in which the document should be displayed. */
  order?: number;
  /** Override the detected MIME type for the document. */
  mime?: string;
  /** The name of the document. Will be used to generate the final filename. */
  name?: string;
  /** URI from which Verdocs should download a copy of the document. Pre-signed URLs with short (<60s) expirations are strongly recommended. */
  uri: string;
}

export interface ICreateEnvelopeDocumentFromFile {
  /** The order in which the document should be displayed. */
  order?: number;
  /** Override the detected MIME type for the document. */
  mime?: string;
  /** The name of the document. Will be used to generate the final filename. */
  name?: string;
  /** Directly attach a file via form-url-encoded POST attachment. */
  file?: any;
}

export interface ICreateEnvelopeFieldFromTemplate {
  /** The machine name of the field, e.g. `Buyer-textbox-1` */
  name: string;
  /** The ID of the role in the recipients list, e.g. `Recipient 2` */
  role_name: string;
  /** Override the "required" setting from the template. */
  required?: boolean;
  /** Override the "readonly" setting from the template. */
  readonly?: boolean;
  /** Override the "label" setting from the template. */
  label?: string;
  /** Override the "default" setting from the template. If a default is provided, the field will be marked as "prepared". */
  default?: TFieldDefault;
  /** Override the "placeholder" setting from the template. */
  placeholder?: string;
  /** Override the "multiline" setting from the template. */
  multiline?: boolean;
  /** For fields that support grouping (radio buttons and check boxes) the value selected will be stored under this name. */
  group?: string;
  /** Override the "options" setting from the template. */
  options?: IDropdownOption[] | null;
}

export interface ICreateEnvelopeFieldDirectly {
  /** The array index of the document the field is for. */
  document_id: number;
  /** The machine name of the field, e.g. `Buyer-textbox-1` */
  name: string;
  /** The ID of the role in the recipients list, e.g. `Recipient 2` */
  role_name: string;
  /** The type of the field */
  type: TFieldType;
  /** The 1-based page number the field is displayed on. "Self-placed" fields that the user must apply will be on page 0. */
  page: number;
  /** The X position of the field. */
  x: number;
  /** The Y position of the field. */
  y: number;
  /** The width of the field. */
  width?: number;
  /** The height of the field. */
  height?: number;
  /** If true, the field will be required */
  required?: boolean;
  /** If true, the field will be not be editable by the participant(s). NOTE: Fields may not be both required and readonly. */
  readonly?: boolean;
  /** If set, the placeholder/label for the field. */
  label?: string;
  /** The default value for the field. */
  default?: TFieldDefault;
  /** The placeholder to show in the field. */
  placeholder?: string;
  /** For text boxes, allows more than one line of text to be entered. */
  multiline?: boolean;
  /** For fields that support grouping (radio buttons and check boxes) the value selected will be stored under this name. */
  group?: string;
  /** For dropdowns, the options that are selectable. */
  options?: IDropdownOption[] | null;
  /** Your key for this field's value, such as "applicant.full_name". Text, date, checkbox, radio, and dropdown fields only. */
  data_key?: string;
}

/**
 * Settings for a text tag in the documents, for things a tag can't hold like config. With alias, the entry fills every
 * placeholder with that name, such as {{F3}}, and the fields are named F3-1, F3-2, and so on. With name, it applies to
 * the typed tag with the same role and n: value, and the field is named like Buyer-F3-1. Entries that match no tag are
 * skipped.
 */
export interface ICreateFieldFromTextTag {
  /** The placeholder to fill, such as "F3" for {{F3}}. Set either alias or name. */
  alias?: string;
  /** The n: value of the typed tag these settings apply to. Set either alias or name. */
  name?: string;
  /** The role that fills the field. For a typed tag, the role the tag names. */
  role_name: string;
  /** The type of the field. Required with alias, since placeholders have no type, and with config. */
  type?: TFieldType;
  /** If true, the field will be required */
  required?: boolean;
  /** If true, the participant can't edit the field, and it isn't required. */
  readonly?: boolean;
  /** If set, the placeholder/label for the field. */
  label?: string;
  /** The default value for the field. */
  default?: TFieldDefault;
  /** The placeholder to show in the field. */
  placeholder?: string;
  /** For text boxes, allows more than one line of text to be entered. */
  multiline?: boolean;
  /** For fields that support grouping (radio buttons and check boxes) the value selected will be stored under this name. */
  group?: string;
  /** For dropdowns, the options that are selectable. */
  options?: IDropdownOption[] | null;
  /** Your key for this field's value, such as "applicant.full_name". Text, date, checkbox, radio, and dropdown fields only. */
  data_key?: string;
  /** Settings for this field's type, such as {"type": "timestamp", "include_time": false}. */
  config?: TFieldConfig | null;
}

export interface ICreateEnvelopeFromTemplateRequest {
  template_id: string;
  /** Override the name of the envelope to create. */
  name?: string;
  /** Override the description of the envelope to create. */
  description?: string;
  /** Override the sender name recipients see in the messages Verdocs sends them, such as email template bodies. (NOTE: This does not control the "From" address on emails. Those must be configured via Brands.) */
  sender_name?: string;
  /** Override the sender email, which controls where notifications (e.g. "completed") and "Ask a Question" requests are delivered. (NOTE: This does not control the "From" address on emails. Those must be configured via Brands.) */
  sender_email?: string;
  /** If set, Verdocs will not attempt to contact the recipient via email or SMS. */
  no_contact?: boolean;
  /** If set, the envelope will automatically expire at the specified date/time (ISO8601, UTC). Must be at least 1 day in the future. */
  expires_at?: string;
  /** Environment in which to execute the envelope. Do not set this unless instructed to do so by Verdocs support. */
  environment?: string;
  /** Visibility of the envelope. If set to 'shared', the envelope will be visible to all users in the organization. If set to 'private', only the creator and recipients will see it. */
  visibility?: 'private' | 'shared';
  /** Delay (in seconds) before the first reminder is sent (min: 4hrs). Set to 0 or null to disable. */
  initial_reminder?: number;
  /** Delay (in seconds) before subsequent remidners are sent (min: 12hrs). Set to 0 or null to disable. */
  followup_reminders?: number;
  /** Maximum number of days (after envelope creation) for which reminders will be sent. Defaults to 14. */
  max_reminder_days?: number;
  /** List of recipients to configure. */
  recipients: ICreateEnvelopeRecipientFromTemplate[];
  /** Optional metadata to attach to the envelope. This is not used by Verdocs, but may be used for internal tracking purposes by the caller. This is not shown to recipients, but is not private and should not be used to store sensitive data. */
  data?: any;
  /** Template fields to override in this envelope, matched by name. */
  fields?: ICreateEnvelopeFieldFromTemplate[];
  /** The long-form timezone. */
  locale?: string | null;
  /** The locale code */
  timezone?: string | null;
  /** Set the "Brand" used when the signing experience is rendered. If not set, the Organization's default Brand will be used, if any. */
  brand_key?: string;
  /** The data catalog the field data_keys come from. Defaults to the template's catalog, then the organization default. */
  data_catalog_id?: string;
  /** Values for fields that have a data_key, keyed by data_key. Nested objects and dotted keys mean the same key, so {"applicant": {"full_name": "Jordan"}} and {"applicant.full_name": "Jordan"} both fill fields keyed "applicant.full_name". A fields entry for the same field wins. */
  prefill_data?: Record<string, unknown>;
  prefill_options?: IPrefillOptions;
}

/** What previewEnvelope returns: the value each field would get, without anything being created. */
export interface IEnvelopeDryRun {
  /** Always true, so a preview is easy to tell from an envelope. */
  dry_run: true;
  /** What happened to prefill_data, when it was sent. */
  prefill_result?: IPrefillResult;
  /** Optional roles the request left out, which the envelope would not include. */
  omitted_roles: string[];
  /** Every field the envelope would include, with the value it would start with (name, role_name, type, data_key, and value). */
  fields: {name: string; role_name: string; type: TFieldType; data_key: string | null; value: string | null}[];
}

export interface IPrefillOptions {
  /** Reject the request, creating nothing, when a key goes unused, a value doesn't fit its field or its field's format, or the key for a read-only field is missing. */
  strict?: boolean;
  /** With strict, keys that no field uses are still listed in unused_keys but don't reject the request. Useful when prefill_data is a larger record than the template needs. */
  ignore_unused?: boolean;
}

export interface IPrefillError {
  /** The data key whose value didn't fit. */
  key: string;
  /** The field the value didn't fit, when there is one. */
  field?: string;
  /** What was wrong, such as "Expected an ISO 8601 date". */
  message: string;
}

export interface IPrefillHint {
  /** A key you sent that no field uses. */
  key: string;
  /** The template's key it most likely meant. */
  did_you_mean: string;
}

/** What happened to a request's prefill_data. Keys are reported by name only. */
export interface IPrefillResult {
  /** How many fields got a value. */
  placements_filled: number;
  /** Keys you sent that no field uses. */
  unused_keys: string[];
  /** Keys on the fields that you didn't send. */
  missing_keys: string[];
  /** Values that couldn't go in their field, such as "maybe" for a checkbox. Those fields keep their default. */
  errors: IPrefillError[];
  /** Values that went in their field but don't fit its format, range, mask, pattern, or character limit. */
  format_problems: IPrefillError[];
  /** Likely corrections for unused keys. */
  hints: IPrefillHint[];
}

export interface ICreateEnvelopeDirectlyRequest {
  /** The name of the envelope to create. */
  name: string;
  /** The description of the envelope to create. */
  description?: string;
  /** Override the sender name recipients see in the messages Verdocs sends them, such as email template bodies. (NOTE: This does not control the "From" address on emails. Those must be configured via Brands.) */
  sender_name?: string;
  /** Override the sender email, which controls where notifications (e.g. "completed") and "Ask a Question" requests are delivered. (NOTE: This does not control the "From" address on emails. Those must be configured via Brands.) */
  sender_email?: string;
  /** If set, Verdocs will not attempt to contact the recipient via email or SMS. */
  no_contact?: boolean;
  /** If set, the envelope will automatically expire at the specified date/time (ISO8601, UTC) */
  expires_at?: string;
  /** Environment in which to execute the envelope. Do not set this unless instructed to do so by Verdocs support. */
  environment?: string;
  /** Visibility of the envelope. If set to 'shared', the envelope will be visible to all users in the organization. If set to 'private', only the creator and recipients will see it. */
  visibility?: 'private' | 'shared';
  /** Delay (in seconds) before the first reminder is sent (min: 4hrs). Set to 0 or null to disable. */
  initial_reminder: number;
  /** Delay (in seconds) before subsequent remidners are sent (min: 12hrs). Set to 0 or null to disable. */
  followup_reminders: number;
  /** Maximum number of days (after envelope creation) for which reminders will be sent. Defaults to 14. */
  max_reminder_days?: number;
  /** Optional metadata to attach to the envelope. This is not used by Verdocs, but may be used for internal tracking purposes by the caller. This is not shown to recipients, but is not private and should not be used to store sensitive data. */
  data?: any;
  /** List of recipients to configure. */
  recipients: ICreateEnvelopeRecipientDirectly[];
  /** Documents to attach to the envelope. */
  documents: (ICreateEnvelopeDocumentFromData | ICreateEnvelopeDocumentFromUri | ICreateEnvelopeDocumentFromFile)[];
  /** Fields to create in the envelope, or settings for the documents' text tags. Note that document_id is a number in this call and should match the index of the document in the documents array. */
  fields: (ICreateEnvelopeFieldDirectly | ICreateFieldFromTextTag)[];
  /** The long-form timezone. */
  locale?: string | null;
  /** The locale code */
  timezone?: string | null;
  /** Set the "Brand" used when the signing experience is rendered. If not set, the Organization's default Brand will be used, if any. */
  brand_key?: string;
  /** The data catalog the field data_keys come from. Defaults to the organization default. */
  data_catalog_id?: string;
  /** Values for fields that have a data_key, set in fields or in the documents' text tags, keyed by data_key. A field that already has a default keeps it. */
  prefill_data?: Record<string, unknown>;
  prefill_options?: IPrefillOptions;
}

export type TCreateEnvelopeRequest = ICreateEnvelopeFromTemplateRequest | ICreateEnvelopeDirectlyRequest;

export interface IAuthenticateRecipientViaPasscodeRequest {
  auth_method: 'passcode';
  code: string;
}

export interface IAuthenticateRecipientViaEmailRequest {
  auth_method: 'email';
  code: string;
  resend?: boolean;
}

export interface IAuthenticateRecipientViaSMSRequest {
  auth_method: 'sms';
  code: string;
  resend?: boolean;
}

export interface IKBAResponse {
  type: string;
  answer: string | number;
}

export interface IAuthenticateRecipientViaKBARequest {
  auth_method: 'kba';
  first_name?: string;
  last_name?: string;
  address?: string;
  city?: string;
  state?: string;
  zip?: string;
  ssn_last_4?: string;
  dob?: string;
  /** For organizations in the KBA sandbox, whether to pass, fail, or ask the sandbox questions (the default). */
  sandbox_test_type?: 'pass' | 'fail' | 'questions';
  /** Send true with every KBA request if your signing UI can show challenge questions and let the signer try again. Without it, the signer gets one attempt and no challenge questions. */
  supports_retries?: boolean;
  responses?: IKBAResponse[];
}

/** The kinds of government ID a signer can photograph for ID verification. */
export type TIdDocumentType = 'driverLicense' | 'idCard' | 'passport';

export interface IAuthenticateRecipientViaIdRequest {
  auth_method: 'id';
  /** ISO 3166-1 alpha-3 code of the country that issued the ID, e.g. "USA". */
  country_code: string;
  document_type: TIdDocumentType;
  /** Photo of the front of the ID, or the photo page of a passport. */
  front_image: Blob;
  /** Photo of the back of the ID. Required for driver's licenses. */
  back_image?: Blob;
  /** A selfie of the signer, compared against the photo on the ID and checked for liveness. */
  face_image: Blob;
}

export type TAuthenticateRecipientRequest =
  | IAuthenticateRecipientViaPasscodeRequest
  | IAuthenticateRecipientViaEmailRequest
  | IAuthenticateRecipientViaSMSRequest
  | IAuthenticateRecipientViaKBARequest
  | IAuthenticateRecipientViaIdRequest;

/** The photos sent for ID verification. */
export type TIdImageField = 'front_image' | 'back_image' | 'face_image';

/** Why a photo needs to be retaken. Most come straight from GBG's image checks. */
export type TIdImageError =
  | 'Image Too Small'
  | 'Image Too Large'
  | 'Document Missing Four Corners'
  | 'Document Too Small'
  | 'Document Border Too Small'
  | 'Document is Skewed'
  | 'Face Image Not Detected'
  | 'Barcode Not Detected'
  | 'Image same as Document Image'
  | 'Image Error'
  | 'ID Not Readable'
  | 'Poor Quality Selfie';

export interface IIdImageErrors {
  image: TIdImageField;
  errors: TIdImageError[];
}

/** The 400 body returned by `verifySigner` when the signer needs to retake one or more ID photos. */
export interface IIdRetakeResponse {
  status: 'ERROR';
  code: 'id_retake';
  /** A one-line summary for the signer. */
  error: string;
  /** One entry per photo to retake. Never empty. */
  images: IIdImageErrors[];
}

export interface IIdRetakeAxiosError {
  response: {
    status: 400;
    data: IIdRetakeResponse;
  };
}

/**
 * These disclosures will be used if no overrides are supplied by the caller. Overrides must
 * be applied at the Organization level before creating an envelope.
 */
export const DEFAULT_DISCLOSURES = `
<ul>
  <li>
    Agree to use electronic records and signatures, and confirm you have read the
    <a href="https://verdocs.com/en/electronic-record-signature-disclosure/" target="_blank">
      Electronic Record and Signatures Disclosure</a>.</li>
  <li>
    Agree to Verdocs'
    <a href="https://verdocs.com/en/eula" target="_blank">
      End User License Agreement</a>
    and confirm you have read Verdocs'
    <a href="https://verdocs.com/en/privacy-policy/" target="_blank">
      Privacy Policy</a>.
  </li>
</ul>`;
