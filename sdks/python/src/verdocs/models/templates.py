"""Template request, response, and list models (js-sdk: Templates module).

The wire models for templates themselves (Template, TemplateDocument,
TemplateField, Role) live in core.py with the rest of the Models.ts shapes;
this module holds the Templates module's own request-parameter and list
shapes plus the Templates/Types.ts wire models.
"""

from __future__ import annotations

from datetime import datetime
from typing import Any, Literal

from .base import (
    FieldDefault,
    FieldType,
    RecipientType,
    RequestableSignatureLevel,
    TemplateSender,
    TemplateSortBy,
    TemplateVisibility,
)
from .core import DropdownOption, FieldConfig, Number, Template, VerdocsModel
from .envelopes import FieldFromTextTag

# The visibility QUERY filter accepts private_shared (private + shared), a
# server-side filter value that is not a storable TemplateVisibility.
TemplateVisibilityFilter = Literal["private_shared", "private", "shared", "public"]


class TemplateList(VerdocsModel):
    """One page of template results from GET /v2/templates."""

    # Total number of records matching the query, for pagination.
    count: int
    # Number of rows in this page.
    rows: int
    # The 0-based page number of this response.
    page: int
    templates: list[Template]


class TemplateListParams(VerdocsModel):
    """Query filters for listing templates. Only the fields you set are sent."""

    # Match templates whose names, descriptions, etc contain this search term.
    q: str | None = None
    # Only templates with at least one star.
    is_starred: bool | None = None
    # Only templates created by the caller.
    is_creator: bool | None = None
    # Visibility of templates to include. The server default is private_shared (private + shared).
    visibility: TemplateVisibilityFilter | None = None
    sort_by: TemplateSortBy | None = None
    # Set True or False to override the sort direction. Date sorts default to descending, names ascending.
    ascending: bool | None = None
    # Number of rows to retrieve.
    rows: int | None = None
    # Page to retrieve (0-based).
    page: int | None = None


class DocumentFromUri(VerdocsModel):
    """A document to attach at creation time by URI (js-sdk IDocumentFromUri).

    The server downloads a copy from the URI without sending auth headers, so
    the URI itself must encode any token or key needed to fetch the file.
    """

    uri: str
    # A name for the attachment.
    name: str
    # Declared mime type. Accepted by the server schema although the js-sdk shape omits it.
    mime: str | None = None


class DocumentFromData(VerdocsModel):
    """A document to attach at creation time as base64 data (js-sdk IDocumentFromData).

    The 15 MB JSON body cap applies to the whole request, so base64 payloads
    top out around 10-11 MB of raw file data. Attach bigger files by uri, or
    with template_documents.create() after creating the template.
    """

    # Base64-encoded file data, raw or as a data: URI.
    data: str
    # A name for the attachment.
    name: str
    # Declared mime type. Accepted by the server schema although the js-sdk shape omits it.
    mime: str | None = None


class RoleCreateParams(VerdocsModel):
    """Fields for creating a role, standalone or inline in a template create.

    The js-sdk types this as a full IRole; the deployed CreateRoleSchema
    consumes exactly these fields (message, notably, is stripped). Only name
    is required. Provide either full_name or first_name/last_name; the server
    derives whichever is missing.
    """

    # Unique within the template. Spaces are allowed but must be URL-quoted in later calls, so keep names simple.
    name: str
    # Defaults server-side to signer.
    type: RecipientType | None = None
    full_name: str | None = None
    first_name: str | None = None
    last_name: str | None = None
    # Default contact details; may be completed or overridden when envelopes are created.
    email: str | None = None
    phone: str | None = None
    # 1-based sequence number. Roles sharing a sequence act in parallel. Defaults server-side to 1.
    sequence: int | None = None
    # 1-based display order within a sequence. Defaults server-side to 1.
    order: int | None = None
    # If true, the role may delegate its signing responsibility to another party.
    delegator: bool | None = None
    # If true, recipients made from this role may not change their legal name.
    name_locked: bool | None = None
    # The default for recipients made from this role. 'qualified' needs the
    # organization's qes or qes_sandbox entitlement.
    signature_level: RequestableSignatureLevel | None = None
    # False makes the role optional, so a send from the template may leave it out. Defaults to true.
    required: bool | None = None


class RoleUpdateParams(VerdocsModel):
    """Fields for updating a role. Everything is optional and only the fields you set are sent.

    Set name to rename the role; renames fail when the new name is already
    used within the template. The js-sdk doc comments also advertise
    kba_method here, but the deployed update schema does not consume it.
    """

    name: str | None = None
    type: RecipientType | None = None
    full_name: str | None = None
    first_name: str | None = None
    last_name: str | None = None
    email: str | None = None
    phone: str | None = None
    sequence: int | None = None
    order: int | None = None
    delegator: bool | None = None
    name_locked: bool | None = None
    signature_level: RequestableSignatureLevel | None = None
    # False makes the role optional, so a send from the template may leave it out.
    required: bool | None = None


class FieldCreateParams(VerdocsModel):
    """Fields for creating a template field (js-sdk: ITemplateFieldRequest).

    The js-sdk types this as ITemplateField with a widened default; the
    deployed CreateTemplateFieldSchema consumes these fields. A field cannot
    be both required and readonly.
    """

    # ID of the document to place the field on.
    document_id: str
    # Unique within the template. URL-hostile characters must be quoted in later calls, so keep names simple.
    name: str
    # Must match an existing role name, so create roles before fields.
    role_name: str
    type: FieldType
    # 0-based page number to place the field on.
    page: int
    # X position for the field (left to right).
    x: Number
    # Y position for the field (bottom to top).
    y: Number
    # Every field type has a built-in default size; set width and height on text fields only.
    width: Number | None = None
    height: Number | None = None
    required: bool | None = None
    readonly: bool | None = None
    # Optional label displayed above the field.
    label: str | None = None
    # Optional default value for the field. The API stores it as text:
    # booleans become "true" or "false" and numbers get thousands separators.
    default: FieldDefault | None = None
    # Optional placeholder shown in empty text fields.
    placeholder: str | None = None
    # For text boxes, allow more than one line of text.
    multiline: bool | None = None
    # Radio buttons and check boxes store their selected value under this name.
    group: str | None = None
    # For dropdown fields, the options to display.
    options: list[DropdownOption] | None = None
    # Deprecated grab-bag settings object; prefer the top-level fields.
    settings: dict[str, Any] | None = None
    validator: str | None = None
    # Your key for this field's value, such as "applicant.full_name". Fields that show the same value can share a key.
    data_key: str | None = None
    # Settings for this field's type; config.type has to match type.
    config: FieldConfig | None = None


class FieldUpdateParams(VerdocsModel):
    """Fields for updating a template field. Everything is optional and only the fields you set are sent.

    Set name to rename the field. There is no type here on purpose: the
    deployed update schema does not consume type changes (despite the js-sdk
    doc comments), so add a new field and delete the old one instead.
    """

    name: str | None = None
    role_name: str | None = None
    # Move the field to another document in the same template.
    document_id: str | None = None
    page: int | None = None
    x: Number | None = None
    y: Number | None = None
    width: Number | None = None
    height: Number | None = None
    required: bool | None = None
    readonly: bool | None = None
    label: str | None = None
    default: FieldDefault | None = None
    placeholder: str | None = None
    multiline: bool | None = None
    group: str | None = None
    options: list[DropdownOption] | None = None
    settings: dict[str, Any] | None = None
    validator: str | None = None
    # An explicit None unbinds the field from its data key.
    data_key: str | None = None
    # An explicit None clears the field's settings.
    config: FieldConfig | None = None


class TemplateCreateParams(VerdocsModel):
    """Fields for creating a template. Only name is required.

    Documents may be attached inline here (uri or base64 data entries) on the
    JSON path, or as real file uploads via the files argument to
    templates.create(); the two cannot be combined. Roles may be created
    inline on the JSON path. The fields list only carries settings for the
    documents' text tags (FieldFromTextTag); place other fields with
    template_fields.create() after creating the template.
    """

    name: str
    description: str | None = None
    visibility: TemplateVisibility | None = None
    # Who will own envelopes created from this template. Defaults server-side to envelope_creator.
    sender: TemplateSender | None = None
    # Delay in milliseconds before the first reminder (server range: 1 to 30
    # days). The js-sdk doc comments say seconds; the deployed validator
    # counts milliseconds. An explicit None disables reminders.
    initial_reminder: int | None = None
    # Delay in milliseconds between follow-up reminders (same 1 to 30 day
    # range, also milliseconds despite the js-sdk doc comments). An explicit
    # None disables them.
    followup_reminders: int | None = None
    # Maximum days after envelope creation for which reminders are sent (1-90). Defaults server-side to 14.
    max_reminder_days: int | None = None
    # JSON-path attachments; each entry carries a uri or base64 data.
    documents: list[DocumentFromUri | DocumentFromData] | None = None
    # Roles to create along with the template.
    roles: list[RoleCreateParams] | None = None
    # Settings for the documents' text tags, matched by alias or by role_name
    # and name. Entries that match no tag are skipped.
    fields: list[FieldFromTextTag] | None = None


class TemplateUpdateParams(VerdocsModel):
    """Fields for updating a template. Everything is optional and only the fields you set are sent."""

    name: str | None = None
    description: str | None = None
    visibility: TemplateVisibility | None = None
    sender: TemplateSender | None = None
    # Reminder delays in milliseconds (server range: 1 to 30 days, despite the
    # js-sdk doc comments saying seconds). An explicit None disables them.
    initial_reminder: int | None = None
    followup_reminders: int | None = None
    max_reminder_days: int | None = None


class TemplateCreateFromSharepointParams(VerdocsModel):
    """Params for creating a template from a Sharepoint asset (js-sdk ITemplateCreateFromSharepointParams).

    The endpoint this feeds is dead on the deployed API (no handler); see
    templates.create_from_sharepoint(). Field names are camelCase because the
    js-sdk sends them that way on the wire.
    """

    # Name for the template to create.
    name: str
    # The site ID the source file is in.
    siteId: str
    # The item ID of the source file.
    itemId: str
    # On-Behalf-Of access token with an audience of https://graph.microsoft.com
    # and Read access to the source file. Used once and discarded; generate it
    # with the minimal permissions possible.
    oboToken: str


# Templates/Types.ts wire models.


class TemplateTag(VerdocsModel):
    """A tag attached to a template (js-sdk ITemplateTag)."""

    tag_name: str
    template_id: str


class Tag(VerdocsModel):
    """A tag known to the organization (js-sdk ITag)."""

    name: str
    featured: bool | None = None
    organization_id: str | None = None
    created_at: datetime | None = None


class Star(VerdocsModel):
    """A profile's star on a template (js-sdk IStar)."""

    template_id: str
    profile_id: str


class TemplateSearchResult(VerdocsModel):
    """One page of template search results (js-sdk ITemplateSearchResult)."""

    page: int
    row: int
    total: int
    result: list[Template]


class TemplateDocumentUpdateParams(VerdocsModel):
    """Changes to a template document's name or position (js-sdk: updateTemplateDocument's params)."""

    name: str | None = None
    # New 1-based position. A position past the end moves it last, and moving one renumbers the rest.
    order: int | None = None


class RolePosition(VerdocsModel):
    """Where one role sits in a template's workflow, for template_roles.arrange() (js-sdk: IRolePosition)."""

    name: str
    # The step the role acts in. Roles that share a step are invited together.
    sequence: int
    # The role's place within its step, for display. Leave it out to keep the role's current order.
    order: int | None = None


class TemplateFeedbackParams(VerdocsModel):
    """Feedback about a template for the Verdocs team (js-sdk: ITemplateFeedbackRequest).

    Meant for template maintainers reporting field auto-detection and
    formatting issues, not for signers.
    """

    # Feedback body, max 4000 chars.
    comments: str
    # The part of the app the feedback came from, e.g. "field-suggestions". Max 64 characters.
    source: str | None = None
    # The page the sender was viewing (1-based).
    page: int | None = None
    # Total pages in the template's documents.
    page_count: int | None = None
    # How far down the document the sender had scrolled, from 0 to 100.
    scroll_percent: Number | None = None
    # Viewport size, e.g. "1440x900".
    viewport: str | None = None
    # Screen size, e.g. "2560x1440".
    screen: str | None = None
    # Zoom level of the document view, e.g. 1.25.
    zoom: Number | None = None
    # Language, e.g. "en-US".
    language: str | None = None
    # URL of the page the feedback came from.
    url: str | None = None


# What a caller sends for a data key: text, an ISO date, true or false, or one
# of a fixed set of choices. "mixed" means the key's fields disagree.
DataKeyType = Literal["text", "date", "boolean", "choice", "mixed"]


class DataContractOption(VerdocsModel):
    """One accepted value for a choice key (js-sdk: IDataContractOption)."""

    # What to send in prefill_data. The label is accepted too.
    value: str
    # What the signer sees for this choice.
    label: str


class DataContractKey(VerdocsModel):
    """One data key a template's fields read (js-sdk: IDataContractKey)."""

    # The data key, such as "applicant.full_name".
    key: str
    type: str  # Known values: DataKeyType.
    # How many fields on the template use this key.
    placements: int
    # True when one of its fields is read-only, so the signer can't supply the value.
    needed: bool
    # For choices, the values that are accepted.
    options: list[DataContractOption] | None = None
    # Whether the key is a live entry in the template organization's data catalog.
    in_catalog: bool | None = None


class DataContract(VerdocsModel):
    """The data a template's fields can be filled with (js-sdk: IDataContract)."""

    template_id: str
    # Changes only when the keys, their types, whether they're needed, or
    # their options change, so CI can store it and fail when it changes.
    contract_hash: str
    # Every data key the template's fields use, sorted by key.
    keys: list[DataContractKey]
    # A JSON Schema for the prefill_data this template accepts.
    json_schema: dict[str, Any]


TemplateAnalysisStatus = Literal["queued", "running", "complete", "failed"]


class TemplateAnalysisField(VerdocsModel):
    """A suggested cleanup of one template field (js-sdk: ITemplateAnalysisField)."""

    # The template field this suggestion describes.
    name: str
    # A snake_case name suited to prefill data and webhook payloads.
    api_name: str
    # What the person filling the form would call it, in sentence case.
    label: str
    # The field type that best fits what the form asks for.
    type: str
    # A validator that clearly applies, or "none".
    format: str


class TemplateAnalysisGroupMember(VerdocsModel):
    """A field that answers a grouped question, with the value it stands for."""

    name: str
    value: str


class TemplateAnalysisGroup(VerdocsModel):
    """Fields that answer one question (js-sdk: ITemplateAnalysisGroup)."""

    # A snake_case name for the question.
    api_name: str
    # The question, as the form asks it.
    label: str
    # "radio" when one answer applies, "checkbox_set" for "check all that apply".
    kind: str
    members: list[TemplateAnalysisGroupMember]
    # Why the model grouped them, in a few words.
    reason: str


class TemplateAnalysisRule(VerdocsModel):
    """Fields the form only wants filled depending on another answer (js-sdk: ITemplateAnalysisRule)."""

    # The fields that depend on the answer.
    target_names: list[str]
    # The api_name of the controlling group, or of a single controlling checkbox.
    when_group: str
    # The member value that turns the fields on, or "checked".
    when_value: str
    # The form wording behind the rule, in a few words.
    reason: str


class TemplateAnalysisPlacement(VerdocsModel):
    """A field the model suggests placing on a page that has none (js-sdk: ITemplateAnalysisPlacement).

    Coordinates match template_fields.create(): PDF points from the bottom left.
    """

    type: str
    x: Number
    y: Number
    width: Number
    height: Number
    # What the person filling the form would call it, in sentence case.
    label: str
    # A snake_case name suited to prefill data and webhook payloads.
    api_name: str
    # For radio buttons, the name shared by every option of the same question.
    group: str | None = None
    # Who fills it: one of the template's roles when one fits, otherwise a name read from the page.
    role: str
    # How sure the model is that this is a real field, from 0 to 1.
    confidence: Number
    # What on the page suggested the field, in a few words.
    reason: str


class TemplateAnalysisPage(VerdocsModel):
    """Suggestions for one page of a template document (js-sdk: ITemplateAnalysisPage)."""

    document_id: str
    # The page number, starting at 1.
    page: int
    # "failed" when the model couldn't analyze this page.
    status: str
    # Who fills this page, as a short role name such as "Applicant".
    signer: str | None = None
    # One suggestion per field on the page.
    fields: list[TemplateAnalysisField] | None = None
    # Radio groups and check-all-that-apply sets.
    groups: list[TemplateAnalysisGroup] | None = None
    # Conditional fields.
    rules: list[TemplateAnalysisRule] | None = None
    # Fields on the page that have no suggestion.
    missing: list[str] | None = None
    # Fields to place, when the template had none.
    placements: list[TemplateAnalysisPlacement] | None = None
    # What went wrong, when the page failed.
    error: str | None = None


class TemplateAnalysisResult(VerdocsModel):
    """The suggestions in a complete template analysis, page by page."""

    pages: list[TemplateAnalysisPage]


class TemplateAnalysisUsage(VerdocsModel):
    """Token totals across every page of a template analysis."""

    input_tokens: int
    output_tokens: int
    cache_read_input_tokens: int
    cache_creation_input_tokens: int


class TemplateAnalysis(VerdocsModel):
    """A model's suggested cleanup of a template's fields (js-sdk: ITemplateAnalysis)."""

    id: str
    template_id: str
    organization_id: str
    # Who asked for the analysis.
    profile_id: str | None = None
    # Poll until this is "complete" or "failed". Known values: TemplateAnalysisStatus.
    status: str
    # The Bedrock model that ran it.
    model: str
    # The effort level it ran at.
    effort: str
    # Pages to analyze: those with fields, or every page when the template has none.
    pages_total: int
    # Pages finished so far, including any that failed.
    pages_done: int
    # The suggestions per page, once complete. Only templates.get_analysis() includes them.
    result: TemplateAnalysisResult | None = None
    usage: TemplateAnalysisUsage | None = None
    # What went wrong, when any page failed.
    error: str | None = None
    completed_at: datetime | None = None
    created_at: datetime
    updated_at: datetime
