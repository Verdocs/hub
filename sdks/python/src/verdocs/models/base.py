"""Enum-like vocabulary for the Verdocs wire format (js-sdk: BaseTypes.ts).

Each alias is a Literal naming the values the API is known to use. Request
models type their fields with these aliases so mistakes are caught before
they reach the wire. Response models deliberately keep plain str for the same
fields and point here for the known values, so a new server value never
breaks an installed client (see core.py).
"""

from __future__ import annotations

from typing import Literal

RequestStatus = Literal["OK", "ERROR"]

# Who will own envelopes created from a template.
TemplateSender = Literal["envelope_creator", "template_owner"]

TemplateAction = Literal[
    "create_personal",
    "create_org",
    "create_public",
    "read",
    "write",
    "delete",
    "change_visibility_personal",
    "change_visibility_org",
    "change_visibility_public",
]

RecipientAction = Literal["submit", "decline", "prepare", "update"]

# 'complete', 'declined', and 'canceled' are permanent end states. 'complete'
# means all required data was submitted, not "fully signed" (envelope.signed
# covers that).
EnvelopeStatus = Literal["complete", "pending", "in progress", "declined", "canceled"]

RecipientStatus = Literal[
    "invited",
    "opened",
    "signed",
    "submitted",
    "canceled",
    "pending",
    "declined",
    "failed",
]

RecipientType = Literal["signer", "cc", "approver"]

# js-sdk names this TSortTemplateBy; the seed established TemplateSortBy and
# we keep that name so existing imports stay valid.
TemplateSortBy = Literal["created_at", "updated_at", "name", "last_used_at", "counter", "star_counter"]

AccessKeyType = Literal["email", "in_app", "in_person_link", "sms"]

# Deprecated upstream: see envelope.created_at, .updated_at, and .canceled_at.
DeprecatedHistoryEvent = Literal["envelope:created", "envelope:completed"]

HistoryEvent = (
    Literal[
        "recipient:signed",
        "recipient:opened",
        "recipient:submitted",
        "recipient:prepared",
        "recipient:claimed",
        "recipient:agreed",
        "recipient:invited",
        "recipient:reminder",
        "recipient:delegated",
        "recipient:updated_info",
        "recipient:declined",
        "recipient:kba_verified",
        "recipient:kba_failed",
        "recipient:id_verified",
        "recipient:id_failed",
        "recipient:pin_verified",
        "recipient:pin_failed",
        "recipient:qes_invited",
        "recipient:qes_started",
        "recipient:qes_signed",
        "recipient:qes_error",
        "recipient:aes_invited",
        "recipient:aes_started",
        "recipient:aes_signed",
        "recipient:aes_error",
        "invitation:resent",
        "envelope:cc",
        "envelope:canceled",
        "envelope:expired",
        "owner:updated_recipient_info",
        "owner:get_in_person_link",
    ]
    | DeprecatedHistoryEvent
)

# The js-sdk unions the known channel names with plain string because
# modification events carry a free-text description, so the type collapses
# to str. Known values: in_app, mail, signer, sms, reminder, preparer,
# manual, in_person_link, guest, email, and the empty string.
EventDetail = str

EnvelopeDocumentType = Literal["attachment", "certificate"]

FieldType = Literal[
    "signature",
    "initial",
    "checkbox",
    "radio",
    "textbox",
    "timestamp",
    "date",
    "dropdown",
    "textarea",
    "attachment",
    "payment",
]

WebhookEvent = Literal[
    "envelope_created",
    "envelope_completed",
    "envelope_canceled",
    "envelope_updated",
    "envelope_expired",
    "template_created",
    "template_updated",
    "template_deleted",
    "template_used",
    "recipient_submitted",
    "recipient_updated",
    "recipient_delegated",
    "kba_event",
    "entitlement_used",
    "recipient_invited",
    "recipient_reminded",
    "recipient_opened",
    "recipient_auth_fail",
    "recipient_disclosure_accepted",
    "recipient_docs_downloaded",
    "recipient_invite_failed",
    "recipient_declined",
    "organization_deleted",
    "clickwrap_accepted",
    "clickwrap_declined",
]

# Every webhook event the API can deliver, in the js-sdk's order. Useful for
# building a full Webhook.events map without spelling out each key.
WEBHOOK_EVENTS: tuple[WebhookEvent, ...] = (
    "envelope_created",
    "envelope_completed",
    "envelope_canceled",
    "envelope_updated",
    "envelope_expired",
    "template_created",
    "template_updated",
    "template_deleted",
    "template_used",
    "recipient_submitted",
    "recipient_updated",
    "recipient_delegated",
    "kba_event",
    "entitlement_used",
    "recipient_invited",
    "recipient_reminded",
    "recipient_opened",
    "recipient_auth_fail",
    "recipient_disclosure_accepted",
    "recipient_docs_downloaded",
    "recipient_invite_failed",
    "recipient_declined",
    "organization_deleted",
    "clickwrap_accepted",
    "clickwrap_declined",
)

TemplateVisibility = Literal["private", "shared", "public"]

# js-sdk names this TEntitlement; renamed here because Entitlement is the
# wire model for the entitlement record itself and this names its feature.
EntitlementFeature = Literal[
    "envelope",
    "kba_auth",
    "passcode_auth",
    "sms_auth",
    "kba_id_auth",
    "id_auth",
    "custom_disclaimer",
    "signature_level",
    "qes_sandbox",
]

# How a recipient proves who they are: a pre-shared passcode, a one-time code
# over SMS or email, knowledge-based questions (kba), or full ID verification.
RecipientAuthMethod = Literal["kba", "passcode", "sms", "email", "id"]

RecipientAuthStep = RecipientAuthMethod | None

UsageType = Literal[
    "envelope",
    "envelope_canceled",
    "envelope_completed",
    "envelope_expired",
    "sms_invite",
    "template",
    "auth_email",
    "auth_sms",
    "auth_kba",
    "auth_id",
    "auth_passcode",
    "qes_used",
    "aes_used",
]

# 'advanced' (AES) and 'qualified' (QES) recipients finish by signing every
# document through eID Easy once all recipients have submitted. 'advanced'
# needs the organization's signature_level entitlement, and 'qualified' needs
# signature_level or qes_sandbox.
RecipientSignatureLevel = Literal["simple", "advanced", "qualified"]

# The levels a recipient or role can be created with. The js-sdk keeps this
# as its own name; today it allows every level.
RequestableSignatureLevel = RecipientSignatureLevel

CertificateSignatureStatus = Literal["prepared", "signed", "failed", "canceled", "expired"]

# Where an 'advanced' or 'qualified' recipient stands in the envelope's
# certificate (AES/QES) phase, which starts once every recipient has
# submitted. All 'advanced' signers go first, then all 'qualified' signers.
CertificateState = Literal["waiting", "ready", "in_progress", "signed"]

# How a signer came back from eID Easy, in the certificate_result query
# parameter on the return_url. 'signed' means eID Easy finished, not that the
# signature is confirmed: check get_certificate_state for that.
CertificateResult = Literal["signed", "fail", "cancel"]

# Why an AES/QES attempt failed, in a recipient:aes_error or
# recipient:qes_error history entry. prepare_failed: eID Easy rejected the
# documents. not_qualified: the signer signed below the level the recipient
# requires. download_failed: the signed documents couldn't be retrieved.
CertificateErrorReason = Literal["prepare_failed", "not_qualified", "download_failed"]

# How webhook deliveries authenticate to the receiver.
WebhookAuthMethod = Literal["none", "hmac", "client_credentials"]

NotificationType = Literal["sms", "email", "app"]

EventName = Literal[
    "invitation:canceled",
    "transaction:completed",
    "envelope:failed",
    "envelope:expired",
    "envelope:declined",
    "envelope:cc",
    "recipient:reminder",
    "transaction:requested",
    "envelope:completed",
    "transaction:canceled",
    "user:invited",
    "recipient:invited",
    "recipient:qes_invited",
    "recipient:aes_invited",
    "envelope:canceled",
    "transaction:sent",
    "envelope:signed",
    "email:verify",
    "email:otp",
    "password:reset",
    "recipient:question",
    "delegate:requested",
    "delegate:send_confirmed",
]
