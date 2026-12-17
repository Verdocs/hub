"""Organization request and response models (js-sdk: Organizations module).

The wire models for organizations themselves (Organization, Profile, Group,
Brand, Webhook, and friends) live in core.py with the rest of the Models.ts
shapes; this module holds the Organizations module's request-parameter and
response shapes: every Organizations/Types.ts export plus the parameter
objects the js-sdk declares inline.

Field lists follow the deployed API handler schemas (platform api
validations/), which win wherever the js-sdk types drifted. The notable
divergences are called out on each model.
"""

from __future__ import annotations

from datetime import datetime
from typing import Annotated, Any, Literal

from pydantic import Field

from .base import EventName, NotificationType, OrganizationEnvironment, WebhookAuthMethod, WebhookEvent
from .core import Entitlement, Organization, Profile, Recipient, VerdocsModel, WebhookEvents
from .users import AuthenticateResponse

# Roles assignable when creating a member directly (CreateOrganizationMemberSchema).
# "contact" profiles are created through the contacts namespace instead.
MemberCreateRole = Literal["basic_user", "member", "admin", "owner"]

# Roles assignable when updating a member (UpdateOrganizationMemberSchema).
MemberUpdateRole = Literal["contact", "basic_user", "member", "admin", "owner"]

# Roles assignable through an invitation (CreateOrganizationInvitationSchema).
InvitationRole = Literal["contact", "basic_user", "member", "admin", "owner"]

# The result shape of organizations.get_active_entitlements: feature name to
# the entitlement record currently granting it. Known keys: EntitlementFeature
# in base.py, kept open so a new server feature still fits.
ActiveEntitlements = dict[str, Entitlement]


class OrganizationCreateParams(VerdocsModel):
    """Fields for creating an organization (CreateOrganizationSchema; unknown keys are a 400).

    Only name, parent_id, timezone, and locale are consumed by the deployed
    handler; contact_email is taken from the caller's own email. The other
    fields are validated and then discarded, so set branding and similar
    values with organizations.update() after creation.
    """

    name: str
    # Creates the new organization as a child of this one. The caller must belong to the parent.
    parent_id: str | None = None
    address: str | None = None
    address2: str | None = None
    phone: str | None = None
    contact_email: str | None = None
    url: str | None = None
    full_logo_url: str | None = None
    thumbnail_url: str | None = None
    primary_color: str | None = None
    secondary_color: str | None = None
    disclaimer: str | None = None
    terms_use_url: str | None = None
    privacy_policy_url: str | None = None
    powered_by_url: str | None = None
    powered_by_label: str | None = None
    data: dict[str, Any] | None = None
    style_overrides: str | None = None
    deletion_protected: bool | None = None
    timezone: str | None = None
    locale: str | None = None


class OrganizationCreateResponse(AuthenticateResponse):
    """Session tokens plus the new profile and organization from a top-level create.

    Returned only when creating an organization without a parent_id; child
    creates return the Organization itself (with api_key populated) instead.
    """

    profile: Profile
    organization: Organization


class OrganizationUpdateParams(VerdocsModel):
    """Fields for updating an organization (UpdateOrganizationSchema; unknown keys are a 400).

    Unset fields stay off the wire and are left unchanged. An explicit None
    clears the value, but only for the fields the server accepts null on:
    disclaimer, terms_use_url, privacy_policy_url, powered_by_url,
    powered_by_label, style_overrides, and default_brand_id. Everything else
    must be sent as a value.

    The js-sdk types this as Partial<IOrganization>, but the deployed schema
    is strict: read-only columns like id or created_at draw a 400.
    """

    name: str | None = None
    address: str | None = None
    address2: str | None = None
    phone: str | None = None
    contact_email: str | None = None
    url: str | None = None
    full_logo_url: str | None = None
    thumbnail_url: str | None = None
    primary_color: str | None = None
    secondary_color: str | None = None
    disclaimer: str | None = None
    terms_use_url: str | None = None
    privacy_policy_url: str | None = None
    powered_by_url: str | None = None
    powered_by_label: str | None = None
    data: dict[str, Any] | None = None
    style_overrides: str | None = None
    default_brand_id: str | None = None
    # The data catalog new templates start with. An explicit None clears it.
    default_data_catalog_id: str | None = None
    # Owners set this once; clearing it takes a request to support@verdocs.com.
    environment: OrganizationEnvironment | None = None
    deletion_protected: bool | None = None
    timezone: str | None = None
    locale: str | None = None


class PipelineSettingsUpdateParams(VerdocsModel):
    """Document-pipeline flags to change; omitted flags are left unchanged.

    Mirrors the server's PipelineSettingsSchema, which accepts one flag the
    js-sdk type does not know yet (redaction_v2).
    """

    # Auto-detect AcroForm (fillable PDF) fields when a document has no text tags.
    process_acroforms: bool | None = None
    # Process {{...}} text tags in uploaded documents.
    process_tags: bool | None = None
    # Skip (vs. reject) document tags whose role name is empty or invalid.
    ignore_invalid_roles: bool | None = None
    # Skip (vs. reject) document tags that do not form a valid field.
    ignore_invalid_fields: bool | None = None
    # Server-side flag not yet in the js-sdk type; accepted by the deployed schema.
    redaction_v2: bool | None = None


class MemberCreateParams(VerdocsModel):
    """Fields for creating a member directly, bypassing the invite flow."""

    email: str
    first_name: str
    last_name: str
    # Initial password (8-128 chars). Omit to have the server generate one and
    # return it in the response.
    password: str | None = None
    # Roles for the new member. The server defaults to ["member"].
    roles: list[MemberCreateRole] | None = None


class MemberCreateUser(VerdocsModel):
    """Summary of the user record behind a directly-created member."""

    email: str
    # True when the email already had a Verdocs user account; no password is
    # generated in that case.
    existed: bool


class MemberCreateResponse(VerdocsModel):
    """The result of creating a member directly.

    The js-sdk types this call as returning a bare profile, but the wire
    wraps it: the profile, a user summary, and the generated password when
    the server created the account.
    """

    profile: Profile
    user: MemberCreateUser
    # Only present when the server generated a password for a brand-new user.
    password: str | None = None


class MemberUpdateParams(VerdocsModel):
    """Fields for updating a member (UpdateOrganizationMemberSchema; unknown keys are a 400).

    The deployed schema also accepts first_name and last_name, which this SDK
    doesn't send yet; update names through the profile endpoints for now.
    """

    roles: list[MemberUpdateRole] | None = None


class GroupCreateParams(VerdocsModel):
    """Fields for creating a group. "everyone" is reserved and rejected."""

    # Group name; the server lowercases it.
    name: str
    # Permission strings granted to every group member; see ALL_PERMISSIONS in models.lists.
    permissions: list[str]


class GroupUpdateParams(VerdocsModel):
    """Fields for updating a group; both fields are required by the server."""

    name: str
    permissions: list[str]


class InvitationCreateParams(VerdocsModel):
    """Fields for inviting a new user to join the organization (js-sdk: ICreateInvitationRequest)."""

    email: str
    # The invitee may override the names after accepting.
    first_name: str
    last_name: str
    # Role assigned once the invitee accepts.
    role: InvitationRole


class InvitationUpdateParams(VerdocsModel):
    """Fields for updating a pending invitation (UpdateOrganizationInvitationSchema).

    The deployed schema accepts role only. The js-sdk also offers first_name
    and last_name, but the strict server schema rejects them.
    """

    role: InvitationRole


class InvitationAcceptParams(VerdocsModel):
    """Fields for accepting an invitation (js-sdk: IAcceptOrganizationInvitationRequest)."""

    email: str
    # The invite token from the invitation email.
    token: str
    first_name: str
    last_name: str
    # Password for the new user account.
    password: str


class ContactCreateParams(VerdocsModel):
    """Fields for creating a contact (CreateOrganizationContactSchema; unknown keys are a 400)."""

    first_name: str
    last_name: str
    email: str
    phone: str | None = None


class ContactUpdateParams(VerdocsModel):
    """Fields for updating a contact; the server requires the full name and email each time."""

    first_name: str
    last_name: str
    email: str
    phone: str | None = None


class ApiKeyCreateParams(VerdocsModel):
    """Fields for creating an API key (js-sdk: ICreateApiKeyRequest)."""

    # Display name used to identify the key in the Verdocs web app.
    name: str
    # The profile calls made with this key will act as.
    profile_id: str
    # If true, the key has full access to the organization, overriding the
    # permissions of its assigned profile. The server defaults to False.
    global_admin: bool | None = None


class ApiKeyUpdateParams(VerdocsModel):
    """Fields for updating an API key (js-sdk: IUpdateApiKeyRequest). Only the fields you set are sent."""

    name: str | None = None
    # New profile that calls made with the key will act as.
    profile_id: str | None = None
    # If true, the key has full access to the organization, overriding the
    # permissions of its assigned profile.
    global_admin: bool | None = None


class BrandCreateParams(VerdocsModel):
    """Fields for creating a brand (js-sdk: ICreateBrandRequest)."""

    # Unique key for the brand: lowercase alphanumeric plus hyphens, 1-63 chars.
    key: str
    name: str | None = None
    full_logo_url: str | None = None
    thumbnail_url: str | None = None
    favicon_url: str | None = None
    page_title: str | None = None
    primary_color: str | None = None
    secondary_color: str | None = None
    powered_by_label: str | None = None
    powered_by_url: str | None = None
    style_overrides: str | None = None
    disclaimer: str | None = None
    terms_use_url: str | None = None
    privacy_policy_url: str | None = None
    support_contact: str | None = None
    pdf_signature_reason: str | None = None
    pdf_signature_location: str | None = None
    # The server rejects an explicit null for timezone and locale; send a string or leave unset.
    timezone: str | None = None
    locale: str | None = None


class BrandUpdateParams(VerdocsModel):
    """Fields for updating a brand (js-sdk: IUpdateBrandRequest).

    Unset fields stay off the wire. An explicit None clears the value for
    every field except timezone and locale, which the server requires as
    strings when present.
    """

    name: str | None = None
    full_logo_url: str | None = None
    thumbnail_url: str | None = None
    favicon_url: str | None = None
    page_title: str | None = None
    primary_color: str | None = None
    secondary_color: str | None = None
    powered_by_label: str | None = None
    powered_by_url: str | None = None
    style_overrides: str | None = None
    disclaimer: str | None = None
    terms_use_url: str | None = None
    privacy_policy_url: str | None = None
    support_contact: str | None = None
    pdf_signature_reason: str | None = None
    pdf_signature_location: str | None = None
    timezone: str | None = None
    locale: str | None = None


class BrandEmailDomainAddParams(VerdocsModel):
    """Fields for adding a custom email domain to a brand (js-sdk: IAddBrandEmailDomainRequest)."""

    # The sending domain, e.g. "notify.acme.com". Lowercase, 3-253 chars.
    subdomain: str
    # The local part of the from address, e.g. "notifications".
    local_part: str
    # Friendly from-name shown in email clients.
    display_name: str | None = None
    # Reply-to address; must be a valid email.
    reply_to: str | None = None


class BrandAppDomainAddParams(VerdocsModel):
    """Fields for adding a custom app domain to a brand (js-sdk: IAddBrandAppDomainRequest)."""

    # The subdomain to serve signing links from, e.g. "sign.acme.com".
    subdomain: str


class WebhookSetParams(VerdocsModel):
    """Fields for updating the organization's webhook configuration (js-sdk: ISetWebhookRequest).

    Webhooks cannot be deleted; disable them by setting active to False or
    url to an empty string.
    """

    # Destination for webhook events. Must be an HTTPS URL, or "" to disable.
    url: str
    active: bool
    # Known values: WebhookAuthMethod in base.py. Required by the js-sdk type
    # but optional on the wire.
    auth_method: WebhookAuthMethod | None = None
    # client_id/client_secret/token_endpoint are required by the server logic
    # (not the schema) when auth_method is "client_credentials".
    client_id: str | None = None
    client_secret: str | None = None
    scope: str | None = None
    token_endpoint: str | None = None
    # Map of WebhookEvent name to enabled flag; unknown event names are stripped server-side.
    events: WebhookEvents


class NotificationTemplateCreateParams(VerdocsModel):
    """Fields for creating a notification template (js-sdk: ICreateNotificationTemplateRequest).

    At least one of html_template or text_template is required. Only one
    template may exist per combination of type, event_name, and template_id.
    """

    type: NotificationType
    event_name: EventName
    # Optional reference to an associated template.
    template_id: str | None = None
    html_template: str | None = None
    text_template: str | None = None


class NotificationTemplateUpdateParams(VerdocsModel):
    """Fields for updating a notification template; at least one body is required."""

    html_template: str | None = None
    text_template: str | None = None


# Webhook deliveries (Organizations/Webhooks.ts)

WebhookDeliveryStatus = Literal["delivered", "failed", "pending"]


class WebhookDeliveryListParams(VerdocsModel):
    """Filters for listing webhook deliveries (js-sdk: IListWebhookDeliveriesParams)."""

    event: WebhookEvent | None = None
    envelope_id: str | None = None
    status: WebhookDeliveryStatus | None = None
    # Only deliveries created at or after this date and time.
    created_after: datetime | None = None
    # Only deliveries created before this date and time.
    created_before: datetime | None = None
    # Page size, up to 100. The server defaults to 25.
    rows: int | None = None
    # Page to retrieve (0-based). Defaults to 0.
    page: int | None = None


class WebhookDelivery(VerdocsModel):
    """One attempt to deliver a webhook event, with its retry state (js-sdk: IWebhookDelivery)."""

    id: str
    webhook_id: str
    event: str  # Known values: WebhookEvent in base.py.
    envelope_id: str | None = None
    url: str
    created_at: datetime
    last_attempt_at: datetime | None = None
    delivered_at: datetime | None = None
    # The HTTP status the receiver last answered with.
    last_status: int | None = None
    attempts: int
    status: str  # Known values: WebhookDeliveryStatus.


class WebhookDeliveryDetail(WebhookDelivery):
    """A webhook delivery with its payload and the receiver's last answer (js-sdk: IWebhookDeliveryDetail).

    The js-sdk doc comment calls the payload data, but its type and the wire
    call it body; a data key, if one ever appears, lands in model_extra.
    """

    organization_id: str
    body: Any = None
    last_result: str | None = None


class WebhookDeliveryList(VerdocsModel):
    """A page of webhook deliveries, newest first (js-sdk: IWebhookDeliveriesResponse)."""

    # The total number of matching deliveries.
    count: int
    # The page size used.
    rows: int
    # The page returned (0-based).
    page: int
    deliveries: list[WebhookDelivery]


class WebhookDeliveryStats(VerdocsModel):
    """Delivery counts for one UTC day (js-sdk: IWebhookDeliveryStats)."""

    # In YYYY-MM-DD format.
    date: str
    delivered: int
    failed: int
    pending: int


# Why a signer failed ID verification, sent as reason in an id_failed webhook.
# document_not_approved: the ID didn't pass the document check.
# liveness_failed: the selfie wasn't of a live person.
# liveness_missing: no liveness result came back while one was required.
# face_mismatch: the selfie didn't match the photo on the ID.
# face_compare_missing: no face match score came back while one was required.
# recipient_mismatch: the date of birth on the ID didn't match the one the sender entered.
# expectid_unavailable: ID Verification Plus couldn't run its identity check.
# identity_not_verified: ID Verification Plus couldn't confirm the identity on the ID.
# too_many_attempts: the signer ran out of attempts.
IdFailedReason = Literal[
    "document_not_approved",
    "liveness_failed",
    "liveness_missing",
    "face_mismatch",
    "face_compare_missing",
    "recipient_mismatch",
    "expectid_unavailable",
    "identity_not_verified",
    "too_many_attempts",
]


class IdVerifiedWebhookBody(VerdocsModel):
    """The body of an id_event webhook when a signer passes ID verification."""

    event: Literal["id_verified"]
    organization_id: str
    # The recipient's date of birth, SSN, and ID check results are removed before delivery.
    recipient: Recipient


class IdFailedWebhookBody(VerdocsModel):
    """The body of an id_event webhook when a signer fails ID verification.

    A failure also sends recipient_auth_fail.
    """

    event: Literal["id_failed"]
    organization_id: str
    # The recipient's date of birth, SSN, and ID check results are removed before delivery.
    recipient: Recipient
    reason: str  # Known values: IdFailedReason.


# The body of an id_event webhook (js-sdk: TIdEventWebhookBody), told apart by
# event. Parse a received body with
# pydantic.TypeAdapter(IdEventWebhookBody).validate_python(payload["body"]).
IdEventWebhookBody = Annotated[IdVerifiedWebhookBody | IdFailedWebhookBody, Field(discriminator="event")]


# Data catalogs (Organizations/DataCatalog.ts)

# What a caller sends for a data catalog key: text, an ISO 8601 date, true or
# false, or one of a fixed set of choices.
DataCatalogEntryType = Literal["text", "date", "boolean", "choice"]

DataCatalogSubmissionStatus = Literal["submitted", "approved", "rejected", "withdrawn"]


class DataCatalogOption(VerdocsModel):
    """One accepted value for a choice key (js-sdk: IDataCatalogOption)."""

    # What to send in prefill_data. The label is accepted too.
    value: str
    # What the signer sees for this choice.
    label: str


class DataCatalogEntryFields(VerdocsModel):
    """An entry's content, as versions freeze it and update reviews compare it (js-sdk: IDataCatalogEntryFields)."""

    # Matches the data_key on template and envelope fields, such as "applicant.full_name".
    key: str
    # What template owners see for this key, such as "Applicant name".
    label: str
    type: str  # Known values: DataCatalogEntryType.
    description: str | None = None
    # An example value, real or made up, as the organization chose.
    example: str | None = None
    # For a choice, the accepted values.
    options: list[DataCatalogOption] | None = None
    # Keeps the example out of MCP answers and AI prompts.
    sensitive: bool


class DataCatalogEntry(DataCatalogEntryFields):
    """A key in a data catalog (js-sdk: IDataCatalogEntry)."""

    id: str
    catalog_id: str
    # "active" entries can be used; "proposed" entries wait for an admin to approve them.
    status: str
    # The profile that proposed the entry, if a member did.
    proposed_by: str | None = None
    # For an entry imported from the marketplace, the source's version of it, used to review updates.
    source_entry: DataCatalogEntryFields | None = None
    created_at: datetime
    updated_at: datetime


class DataCatalogSubmission(VerdocsModel):
    """A request to list a released catalog version in the public marketplace (js-sdk: IDataCatalogSubmission)."""

    id: str
    catalog_id: str
    # The released version under review.
    version: int
    status: str  # Known values: DataCatalogSubmissionStatus.
    # What the submitter wanted reviewers to know.
    notes: str | None = None
    submitted_by: str | None = None
    # When Verdocs decided.
    reviewed_at: datetime | None = None
    # The reason for a rejection.
    review_notes: str | None = None
    created_at: datetime
    updated_at: datetime


class DataCatalog(VerdocsModel):
    """The keys template fields can be bound to with data_key and filled from prefill_data (js-sdk: IDataCatalog)."""

    id: str
    organization_id: str
    name: str
    description: str | None = None
    # How it started: scratch, import, or marketplace.
    source: str
    # For a catalog imported from the marketplace, the catalog it came from.
    source_catalog_id: str | None = None
    # The source version this catalog was imported or last updated from.
    source_version: int | None = None
    # "shared" makes released versions available to every organization below this one.
    sharing: str
    # The newest released version, 0 until the first release.
    latest_version: int
    # The version Verdocs approved for the public marketplace, None when it isn't listed there.
    public_version: int | None = None
    # The newest marketplace submission (when getting one catalog), None if there's never been one.
    submission: DataCatalogSubmission | None = None
    is_default: bool | None = None
    # For an imported catalog, whether its source has released a newer version.
    update_available: bool | None = None
    # For a shared or released catalog, whether its live entries differ from its latest release.
    has_unreleased_changes: bool | None = None
    # How many live entries it has (in lists).
    entry_count: int | None = None
    # The entries (when getting one catalog). Members see live entries and
    # their own proposals; admins see every proposal.
    entries: list[DataCatalogEntry] | None = None
    created_at: datetime
    updated_at: datetime


class DataCatalogEntrySaveParams(VerdocsModel):
    """An entry to add or change in a catalog, matched by key (js-sdk: ISaveDataCatalogEntry)."""

    # Letters, digits, "_", and "-", with "." between levels.
    key: str
    label: str
    # Defaults to text. A choice needs options.
    type: DataCatalogEntryType | None = None
    description: str | None = None
    example: str | None = None
    options: list[DataCatalogOption] | None = None
    # Keeps the example out of MCP answers and AI prompts. Defaults to false.
    sensitive: bool | None = None


class DataCatalogEntryUpdateParams(VerdocsModel):
    """Changes to one catalog entry (js-sdk: IUpdateDataCatalogEntryRequest). Only the fields you set are sent."""

    label: str | None = None
    type: DataCatalogEntryType | None = None
    # An explicit None clears it.
    description: str | None = None
    # An explicit None clears it.
    example: str | None = None
    # An explicit None clears them.
    options: list[DataCatalogOption] | None = None
    sensitive: bool | None = None
    # Set to "active" to approve a member's proposal.
    status: Literal["active"] | None = None


class DataCatalogImport(VerdocsModel):
    """Entries to parse out of a sample, schema, or CSV header row (js-sdk: IDataCatalogImport)."""

    # json_sample (nested objects become dotted keys), json_schema, or
    # csv_header (each column becomes a text key).
    format: Literal["json_sample", "json_schema", "csv_header"]
    # The sample or schema, as an object or a JSON string. A CSV header row is
    # a string, and only its first line is read.
    content: dict[str, Any] | str
    # Use the sample's values (or the schema's examples) as entry examples. Defaults to true.
    keep_examples: bool | None = None


class DataCatalogCreateParams(VerdocsModel):
    """Fields for creating a data catalog (js-sdk: ICreateDataCatalogRequest).

    Send at most one of import_, entries, or from_catalog_id. import is a
    Python keyword, so the field is import_ here and goes out as "import".
    """

    # Required unless importing from the marketplace, where it defaults to the source's name.
    name: str | None = None
    description: str | None = None
    import_: DataCatalogImport | None = Field(default=None, serialization_alias="import")
    # The entries to start with, such as keys reviewed after parsing an import yourself.
    entries: list[DataCatalogEntrySaveParams] | None = None
    # Import a copy of a marketplace catalog's newest version.
    from_catalog_id: str | None = None


class DataCatalogUpdateParams(VerdocsModel):
    """Changes to a catalog's name, description, or sharing (js-sdk: IUpdateDataCatalogRequest).

    Not to be confused with DataCatalogUpdate, the review of an imported
    catalog's waiting update.
    """

    name: str | None = None
    # An explicit None clears it.
    description: str | None = None
    # "shared" makes released versions available to every organization below this one.
    sharing: Literal["private", "shared"] | None = None


class DataCatalogVersion(VerdocsModel):
    """A frozen release of a catalog's live entries (js-sdk: IDataCatalogVersion)."""

    id: str
    catalog_id: str
    # The version number, starting at 1.
    version: int
    # The catalog's live entries when the version was released.
    entries: list[DataCatalogEntryFields]
    notes: str | None = None
    # The profile that released it.
    released_by: str | None = None
    created_at: datetime


class DataCatalogPublisher(VerdocsModel):
    """The organization that publishes a marketplace catalog."""

    id: str
    name: str
    logo_url: str | None = None


class DataCatalogListing(VerdocsModel):
    """A catalog this organization can import (js-sdk: IDataCatalogListing)."""

    # The catalog's ID, for DataCatalogCreateParams.from_catalog_id.
    id: str
    name: str
    description: str | None = None
    # "shared" by an organization above this one, or "public" in the marketplace Verdocs reviews.
    listing: str
    publisher: DataCatalogPublisher
    # The version this organization can import: the newest release when
    # shared, the approved version when public.
    version: int
    # When that version was released.
    released_at: datetime | None = None
    # How many keys that version has.
    key_count: int
    # Whether this organization already imported it.
    imported: bool


class DataCatalogListingPreview(DataCatalogListing):
    """A marketplace catalog with the keys of its newest released version (js-sdk: IDataCatalogListingPreview)."""

    # The keys an import would copy.
    entries: list[DataCatalogEntryFields]


class DataCatalogTemplateRef(VerdocsModel):
    """A template that uses a data key, named in an update review."""

    id: str
    name: str


class DataCatalogChange(VerdocsModel):
    """What applying an imported catalog's update would do to one key (js-sdk: IDataCatalogChange)."""

    key: str
    # added (new upstream), removed (gone upstream), updated (changed
    # upstream, untouched here), or conflict (changed in both).
    kind: str
    # This organization's version of the entry.
    local: DataCatalogEntryFields | None = None
    # The source's new version of the entry.
    source: DataCatalogEntryFields | None = None
    # For removed and conflicting keys, the templates that use the key.
    templates: list[DataCatalogTemplateRef] | None = None


class DataCatalogUpdate(VerdocsModel):
    """The review of an imported catalog's waiting update, key by key (js-sdk: IDataCatalogUpdate).

    Not to be confused with DataCatalogUpdateParams, which renames a catalog.
    """

    # The source version this catalog is on.
    from_version: int | None = None
    # The source's newest version.
    to_version: int | None = None
    # What applying the update would change. Empty when there's nothing to apply.
    changes: list[DataCatalogChange]
