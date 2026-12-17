"""Template operations (js-sdk: Templates/Templates.ts).

The js-sdk applies some client-side legacy upgrades in getTemplate (copying
template_documents into documents, patching field settings). Those shims are
marked temporary in the js-sdk, so this SDK stays a faithful wire mirror and
returns responses exactly as the API sends them.

Template create speaks two encodings: JSON, or multipart when files are
attached. The js-sdk's own multipart encoding is broken (roles and fields
serialize to "[object Object]" and draw a 400), so the multipart path here
follows sdks/WIRE-NOTES.md instead: file parts all named "documents", string
fields only as text parts.
"""

from __future__ import annotations

import mimetypes
import os
from collections.abc import Sequence
from pathlib import Path
from typing import IO, TYPE_CHECKING, Any

import httpx

from ..errors import VerdocsConnectionError, api_error_from_response
from ..models import Template, TemplateCreateParams, TemplateList, TemplateListParams, TemplateUpdateParams
from ..models.templates import (
    DataContract,
    TemplateAnalysis,
    TemplateCreateFromSharepointParams,
    TemplateFeedbackParams,
)

if TYPE_CHECKING:
    from .._endpoint import AsyncVerdocsEndpoint, VerdocsEndpoint

_TEMPLATES_PATH = "/v2/templates"

# One attachment for a multipart create: a filesystem path, raw PDF bytes, an
# open binary file, or an httpx-style (filename, content[, content_type]) tuple.
TemplateFile = (
    str
    | os.PathLike[str]
    | bytes
    | bytearray
    | IO[bytes]
    | tuple[str, bytes | IO[bytes]]
    | tuple[str, bytes | IO[bytes], str]
)

# The create handler parses multipart text parts with the same zod schema as
# JSON bodies, and zod does not coerce strings, so only these string-typed
# fields survive the trip. Everything else must go via JSON or follow-up calls.
_MULTIPART_TEXT_FIELDS = ("name", "description", "visibility", "sender")

# The API gates uploads on each part's declared content type (PDF and DOCX
# only), and mimetypes does not know .docx on every platform, so we pin the
# two accepted types ourselves.
_MIME_BY_SUFFIX = {
    ".pdf": "application/pdf",
    ".docx": "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
}


def _guess_mime(filename: str) -> str:
    suffix = Path(filename).suffix.lower()
    if suffix in _MIME_BY_SUFFIX:
        return _MIME_BY_SUFFIX[suffix]
    guessed, _ = mimetypes.guess_type(filename)
    return guessed or "application/octet-stream"


def _file_part(entry: TemplateFile) -> Any:
    """Normalize one file input into something httpx can send as a file part.

    The server takes the document name from the part filename and gates the
    upload on the declared content type, so we fill in both wherever they can
    be derived. Tuples pass through untouched; the caller owns them.
    """
    if isinstance(entry, tuple):
        return entry
    if isinstance(entry, (str, os.PathLike)):
        path = Path(entry)
        return (path.name, path.read_bytes(), _guess_mime(path.name))
    if isinstance(entry, (bytes, bytearray)):
        # Bare bytes carry no filename, so we assume the common case. Pass a
        # (filename, content) tuple to control the name or to send DOCX.
        return ("document.pdf", bytes(entry), "application/pdf")
    name = getattr(entry, "name", None)
    if isinstance(name, str) and name:
        return (Path(name).name, entry, _guess_mime(name))
    return entry


def _document_parts(files: Sequence[TemplateFile]) -> list[tuple[str, Any]]:
    # The handler reads every file part from the one repeatable "documents" name.
    return [("documents", _file_part(entry)) for entry in files]


def _split_multipart_text(params: TemplateCreateParams) -> dict[str, str]:
    """Extract the text parts a multipart create can carry, or raise on fields that cannot ride."""
    body = params.model_dump(mode="json", exclude_unset=True)
    text: dict[str, str] = {}
    for key in _MULTIPART_TEXT_FIELDS:
        value = body.pop(key, None)
        if value is not None:
            text[key] = value
    if body:
        raise ValueError(
            "these create fields cannot be sent with file uploads: "
            + ", ".join(sorted(body))
            + ". Multipart text parts are string-only: send uri/data documents via a JSON create "
            "(no files argument), set reminders with update() after creating, and add roles with "
            "template_roles.create()."
        )
    return text


def _multipart_request(
    endpoint: VerdocsEndpoint, method: str, path: str, *, data: dict[str, str], files: list[tuple[str, Any]]
) -> httpx.Response:
    # endpoint._request only speaks query params and JSON bodies, so multipart
    # goes through the shared client with the same error mapping. Fold this
    # into _request if it ever grows files= support.
    try:
        response = endpoint._client.request(method, path, data=data, files=files)
    except httpx.TransportError as exc:
        raise VerdocsConnectionError(f"{method} {path} failed: {exc}") from exc

    if response.status_code >= 400:
        raise api_error_from_response(response)

    return response


async def _multipart_request_async(
    endpoint: AsyncVerdocsEndpoint, method: str, path: str, *, data: dict[str, str], files: list[tuple[str, Any]]
) -> httpx.Response:
    try:
        response = await endpoint._client.request(method, path, data=data, files=files)
    except httpx.TransportError as exc:
        raise VerdocsConnectionError(f"{method} {path} failed: {exc}") from exc

    if response.status_code >= 400:
        raise api_error_from_response(response)

    return response


def _list_query(params: TemplateListParams | None) -> dict[str, Any] | None:
    if params is None:
        return None
    return params.model_dump(mode="json", exclude_none=True)


def _write_body(
    params: TemplateCreateParams | TemplateCreateFromSharepointParams | TemplateUpdateParams,
) -> dict[str, Any]:
    # exclude_unset rather than exclude_none: an explicit None must reach the
    # wire (null disables reminders) while untouched fields stay off it.
    return params.model_dump(mode="json", exclude_unset=True)


class Templates:
    """Template calls for a sync endpoint."""

    def __init__(self, endpoint: VerdocsEndpoint) -> None:
        self._endpoint = endpoint

    def list(self, params: TemplateListParams | None = None) -> TemplateList:
        """Get the templates accessible to the caller, with optional filters.

        Calls GET /v2/templates. Mirrors js-sdk getTemplates.

        Example:
            page = endpoint.templates.list(TemplateListParams(visibility="private_shared", rows=10, page=0))

        Args:
            params: Optional filters, sorting, and pagination.

        Returns:
            One page of templates plus pagination counts.

        Raises:
            AuthenticationError: The endpoint has no valid user session.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplates
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", _TEMPLATES_PATH, params=_list_query(params))
        return TemplateList.model_validate(response.json())

    def get(self, template_id: str) -> Template:
        """Get one template by ID via GET /v2/templates/{template_id}.

        The caller needs at least View access to the template. Mirrors js-sdk getTemplate.

        Args:
            template_id: ID of the template to fetch.

        Returns:
            The requested template.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplate
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}")
        return Template.model_validate(response.json())

    def create(self, params: TemplateCreateParams, files: Sequence[TemplateFile] | None = None) -> Template:
        """Create a template via POST /v2/templates. Mirrors js-sdk createTemplate.

        Two encodings, chosen by the files argument. Without files the request
        is JSON and params may carry documents entries (uri or base64 data)
        plus inline roles. With files the request is multipart/form-data:
        every file rides as a part named "documents", only the string fields
        (name, description, visibility, sender) ride along as text parts, and
        setting anything else raises ValueError before a request is made. The
        API accepts PDF and DOCX only, judged by each part's declared content
        type.

        On the JSON path, params.fields carries settings for the documents'
        text tags (FieldFromTextTag); place other fields with
        endpoint.template_fields.create() afterwards.

        Example:
            template = endpoint.templates.create(
                TemplateCreateParams(name="NDA", visibility="shared"),
                files=["/contracts/nda.pdf"],
            )

        Args:
            params: Fields for the new template; only name is required.
            files: Optional documents to attach. Each entry may be a path, raw
                PDF bytes, an open binary file, or an httpx-style
                (filename, content[, content_type]) tuple. Bare bytes are sent
                as "document.pdf" with an application/pdf content type; use a
                tuple to control the name or to send DOCX bytes.

        Returns:
            The newly created template, with documents, fields, and roles.

        Raises:
            ValueError: files was given together with fields that cannot ride multipart.
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.createTemplate
        @sdkGroup Template
        @sdkPage Endpoints
        @sdkGettingStarted
        """
        if files:
            response = _multipart_request(
                self._endpoint,
                "POST",
                _TEMPLATES_PATH,
                data=_split_multipart_text(params),
                files=_document_parts(files),
            )
        else:
            response = self._endpoint._request("POST", _TEMPLATES_PATH, json=_write_body(params))
        return Template.model_validate(response.json())

    def duplicate(self, template_id: str, name: str) -> Template:
        """Duplicate a template via PUT /v2/templates/{template_id}. Mirrors js-sdk duplicateTemplate.

        Creates a complete clone, including settings (reminders and friends),
        fields, roles, and documents.

        Args:
            template_id: ID of the template to copy.
            name: Name for the new copy.

        Returns:
            The newly copied template.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.duplicateTemplate
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "PUT", f"{_TEMPLATES_PATH}/{template_id}", json={"action": "duplicate", "name": name}
        )
        return Template.model_validate(response.json())

    def create_from_sharepoint(self, params: TemplateCreateFromSharepointParams) -> Template:
        """Create a template from a Sharepoint asset. Mirrors js-sdk createTemplateFromSharepoint.

        Dead on the deployed API: POST /v2/templates/from-sharepoint has no
        handler anywhere in the API, so every call fails. Ported for js-sdk
        shape parity only; keep it out of examples until the API ships the
        route.

        Args:
            params: Sharepoint site/item coordinates and the On-Behalf-Of token.

        Returns:
            The newly created template, if the API ever ships the route.

        Raises:
            VerdocsAPIError: Always today; the deployed API has no such route.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.createTemplateFromSharepoint
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", f"{_TEMPLATES_PATH}/from-sharepoint", json=_write_body(params))
        return Template.model_validate(response.json())

    def update(self, template_id: str, params: TemplateUpdateParams) -> Template:
        """Update a template via PATCH /v2/templates/{template_id}. Mirrors js-sdk updateTemplate.

        Args:
            template_id: ID of the template to update.
            params: The fields to change; unset fields are left alone.

        Returns:
            The updated template.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.updateTemplate
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("PATCH", f"{_TEMPLATES_PATH}/{template_id}", json=_write_body(params))
        return Template.model_validate(response.json())

    def delete(self, template_id: str) -> None:
        """Delete a template via DELETE /v2/templates/{template_id}. Mirrors js-sdk deleteTemplate.

        The API answers with a bare success string that nothing consumes, so
        this returns None and relies on exceptions for failure.

        Args:
            template_id: ID of the template to delete.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.deleteTemplate
        @sdkGroup Template
        @sdkPage Endpoints
        """
        self._endpoint._request("DELETE", f"{_TEMPLATES_PATH}/{template_id}")

    def toggle_star(self, template_id: str) -> Template:
        """Toggle the caller's star on a template. Mirrors js-sdk toggleTemplateStar.

        Broken on both sides today: this posts the js-sdk's
        /v2/templates/{template_id}/stars/toggle path, which has no server
        route, and the server's own star route is a GET whose handler cannot
        be satisfied by any client. The deployed API rejects every call;
        retirement is pending. Ported for shape parity and excluded from
        conformance.

        Args:
            template_id: ID of the template to star or unstar.

        Returns:
            The updated template, if the API ever repairs the route.

        Raises:
            VerdocsAPIError: Always today; the deployed API has no such route.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.toggleTemplateStar
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", f"{_TEMPLATES_PATH}/{template_id}/stars/toggle")
        return Template.model_validate(response.json())

    def get_data_contract(self, template_id: str) -> DataContract:
        """Get the data a template's fields can be filled with via GET /v2/templates/{template_id}/data-contract.

        Each data key comes with its type, how many fields use it, whether
        it's needed, and its options. json_schema describes the prefill_data
        envelopes.create() accepts for this template, and contract_hash
        changes only when the contract does, so a CI check can store it and
        fail when it changes. Mirrors js-sdk getTemplateDataContract.

        Example:
            contract = endpoint.templates.get_data_contract(template_id)
            keys = [entry.key for entry in contract.keys]

        Args:
            template_id: The template to describe.

        Returns:
            The data keys the template reads.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplateDataContract
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}/data-contract")
        return DataContract.model_validate(response.json())

    def create_analysis(self, template_id: str) -> TemplateAnalysis:
        """Ask a model to suggest a cleanup of a template's fields via POST /v2/templates/{template_id}/analyses.

        It suggests cleaner field names, labels, types, and formats, radio
        groups, conditional rules, and each page's signer; on a template with
        no fields yet, it suggests fields to place instead. It runs in the
        background, about a minute for every five pages, and changes nothing
        on the template, so poll get_analysis until its status is "complete"
        or "failed". The organization needs an active envelope plan and its
        ai_field_suggestions pipeline setting turned on, and only people who
        can edit the template can ask. While one analysis is running, asking
        again returns it. Mirrors js-sdk createTemplateAnalysis.

        Example:
            analysis = endpoint.templates.create_analysis(template_id)

        Args:
            template_id: The template to analyze.

        Returns:
            The new analysis, queued, or the one already running.

        Raises:
            VerdocsAPIError: The API refused, for example without the pipeline setting.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.createTemplateAnalysis
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", f"{_TEMPLATES_PATH}/{template_id}/analyses")
        return TemplateAnalysis.model_validate(response.json())

    def list_analyses(self, template_id: str) -> list[TemplateAnalysis]:
        """List a template's ten newest analyses via GET /v2/templates/{template_id}/analyses.

        The list leaves out each analysis's suggestions; get_analysis has
        them. Mirrors js-sdk getTemplateAnalyses.

        Args:
            template_id: The template whose analyses to list.

        Returns:
            The newest analyses first, without their results.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplateAnalyses
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}/analyses")
        return [TemplateAnalysis.model_validate(item) for item in response.json()]

    def get_analysis(self, template_id: str, analysis_id: str) -> TemplateAnalysis:
        """Get one template analysis via GET /v2/templates/{template_id}/analyses/{analysis_id}.

        Once it's complete, result holds the suggestions page by page.
        Mirrors js-sdk getTemplateAnalysis.

        Args:
            template_id: The template that was analyzed.
            analysis_id: The analysis to get.

        Returns:
            The analysis and, once complete, its suggestions.

        Raises:
            NotFoundError: No such analysis for the template.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplateAnalysis
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}/analyses/{analysis_id}")
        return TemplateAnalysis.model_validate(response.json())

    def send_feedback(self, template_id: str, params: TemplateFeedbackParams) -> None:
        """Send feedback about a template to the Verdocs team via POST /v2/templates/{template_id}/feedback.

        Meant for template maintainers reporting field auto-detection and
        formatting issues, not for signers. Verdocs makes no response or
        routing commitment for these. Mirrors js-sdk sendTemplateFeedback,
        whose status marker nothing reads, so this returns None.

        Example:
            endpoint.templates.send_feedback(
                template_id, TemplateFeedbackParams(comments="The date fields on page 2 were missed.", page=2)
            )

        Args:
            template_id: The template the feedback is about.
            params: The feedback and where it came from.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.sendTemplateFeedback
        @sdkGroup Template
        @sdkPage Endpoints
        """
        self._endpoint._request(
            "POST",
            f"{_TEMPLATES_PATH}/{template_id}/feedback",
            json=params.model_dump(mode="json", exclude_none=True),
        )


class AsyncTemplates:
    """Template calls for an async endpoint."""

    def __init__(self, endpoint: AsyncVerdocsEndpoint) -> None:
        self._endpoint = endpoint

    async def list(self, params: TemplateListParams | None = None) -> TemplateList:
        """Get the templates accessible to the caller, with optional filters.

        Calls GET /v2/templates. Mirrors js-sdk getTemplates.

        Example:
            page = await endpoint.templates.list(TemplateListParams(visibility="private_shared", rows=10, page=0))

        Args:
            params: Optional filters, sorting, and pagination.

        Returns:
            One page of templates plus pagination counts.

        Raises:
            AuthenticationError: The endpoint has no valid user session.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("GET", _TEMPLATES_PATH, params=_list_query(params))
        return TemplateList.model_validate(response.json())

    async def get(self, template_id: str) -> Template:
        """Get one template by ID via GET /v2/templates/{template_id}.

        The caller needs at least View access to the template. Mirrors js-sdk getTemplate.

        Args:
            template_id: ID of the template to fetch.

        Returns:
            The requested template.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}")
        return Template.model_validate(response.json())

    async def create(self, params: TemplateCreateParams, files: Sequence[TemplateFile] | None = None) -> Template:
        """Create a template via POST /v2/templates. Mirrors js-sdk createTemplate.

        Two encodings, chosen by the files argument. Without files the request
        is JSON and params may carry documents entries (uri or base64 data)
        plus inline roles. With files the request is multipart/form-data:
        every file rides as a part named "documents", only the string fields
        (name, description, visibility, sender) ride along as text parts, and
        setting anything else raises ValueError before a request is made. The
        API accepts PDF and DOCX only, judged by each part's declared content
        type.

        On the JSON path, params.fields carries settings for the documents'
        text tags (FieldFromTextTag); place other fields with
        endpoint.template_fields.create() afterwards.

        Example:
            template = await endpoint.templates.create(
                TemplateCreateParams(name="NDA", visibility="shared"),
                files=["/contracts/nda.pdf"],
            )

        Args:
            params: Fields for the new template; only name is required.
            files: Optional documents to attach. Each entry may be a path, raw
                PDF bytes, an open binary file, or an httpx-style
                (filename, content[, content_type]) tuple. Bare bytes are sent
                as "document.pdf" with an application/pdf content type; use a
                tuple to control the name or to send DOCX bytes.

        Returns:
            The newly created template, with documents, fields, and roles.

        Raises:
            ValueError: files was given together with fields that cannot ride multipart.
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.
        """
        if files:
            response = await _multipart_request_async(
                self._endpoint,
                "POST",
                _TEMPLATES_PATH,
                data=_split_multipart_text(params),
                files=_document_parts(files),
            )
        else:
            response = await self._endpoint._request("POST", _TEMPLATES_PATH, json=_write_body(params))
        return Template.model_validate(response.json())

    async def duplicate(self, template_id: str, name: str) -> Template:
        """Duplicate a template via PUT /v2/templates/{template_id}. Mirrors js-sdk duplicateTemplate.

        Creates a complete clone, including settings (reminders and friends),
        fields, roles, and documents.

        Args:
            template_id: ID of the template to copy.
            name: Name for the new copy.

        Returns:
            The newly copied template.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "PUT", f"{_TEMPLATES_PATH}/{template_id}", json={"action": "duplicate", "name": name}
        )
        return Template.model_validate(response.json())

    async def create_from_sharepoint(self, params: TemplateCreateFromSharepointParams) -> Template:
        """Create a template from a Sharepoint asset. Mirrors js-sdk createTemplateFromSharepoint.

        Dead on the deployed API: POST /v2/templates/from-sharepoint has no
        handler anywhere in the API, so every call fails. Ported for js-sdk
        shape parity only; keep it out of examples until the API ships the
        route.

        Args:
            params: Sharepoint site/item coordinates and the On-Behalf-Of token.

        Returns:
            The newly created template, if the API ever ships the route.

        Raises:
            VerdocsAPIError: Always today; the deployed API has no such route.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("POST", f"{_TEMPLATES_PATH}/from-sharepoint", json=_write_body(params))
        return Template.model_validate(response.json())

    async def update(self, template_id: str, params: TemplateUpdateParams) -> Template:
        """Update a template via PATCH /v2/templates/{template_id}. Mirrors js-sdk updateTemplate.

        Args:
            template_id: ID of the template to update.
            params: The fields to change; unset fields are left alone.

        Returns:
            The updated template.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("PATCH", f"{_TEMPLATES_PATH}/{template_id}", json=_write_body(params))
        return Template.model_validate(response.json())

    async def delete(self, template_id: str) -> None:
        """Delete a template via DELETE /v2/templates/{template_id}. Mirrors js-sdk deleteTemplate.

        The API answers with a bare success string that nothing consumes, so
        this returns None and relies on exceptions for failure.

        Args:
            template_id: ID of the template to delete.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        await self._endpoint._request("DELETE", f"{_TEMPLATES_PATH}/{template_id}")

    async def toggle_star(self, template_id: str) -> Template:
        """Toggle the caller's star on a template. Mirrors js-sdk toggleTemplateStar.

        Broken on both sides today: this posts the js-sdk's
        /v2/templates/{template_id}/stars/toggle path, which has no server
        route, and the server's own star route is a GET whose handler cannot
        be satisfied by any client. The deployed API rejects every call;
        retirement is pending. Ported for shape parity and excluded from
        conformance.

        Args:
            template_id: ID of the template to star or unstar.

        Returns:
            The updated template, if the API ever repairs the route.

        Raises:
            VerdocsAPIError: Always today; the deployed API has no such route.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("POST", f"{_TEMPLATES_PATH}/{template_id}/stars/toggle")
        return Template.model_validate(response.json())

    async def get_data_contract(self, template_id: str) -> DataContract:
        """Get the data a template's fields can be filled with via GET /v2/templates/{template_id}/data-contract.

        Each data key comes with its type, how many fields use it, whether
        it's needed, and its options. json_schema describes the prefill_data
        envelopes.create() accepts for this template, and contract_hash
        changes only when the contract does, so a CI check can store it and
        fail when it changes. Mirrors js-sdk getTemplateDataContract.

        Example:
            contract = await endpoint.templates.get_data_contract(template_id)
            keys = [entry.key for entry in contract.keys]

        Args:
            template_id: The template to describe.

        Returns:
            The data keys the template reads.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplateDataContract
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}/data-contract")
        return DataContract.model_validate(response.json())

    async def create_analysis(self, template_id: str) -> TemplateAnalysis:
        """Ask a model to suggest a cleanup of a template's fields via POST /v2/templates/{template_id}/analyses.

        It suggests cleaner field names, labels, types, and formats, radio
        groups, conditional rules, and each page's signer; on a template with
        no fields yet, it suggests fields to place instead. It runs in the
        background, about a minute for every five pages, and changes nothing
        on the template, so poll get_analysis until its status is "complete"
        or "failed". The organization needs an active envelope plan and its
        ai_field_suggestions pipeline setting turned on, and only people who
        can edit the template can ask. While one analysis is running, asking
        again returns it. Mirrors js-sdk createTemplateAnalysis.

        Example:
            analysis = await endpoint.templates.create_analysis(template_id)

        Args:
            template_id: The template to analyze.

        Returns:
            The new analysis, queued, or the one already running.

        Raises:
            VerdocsAPIError: The API refused, for example without the pipeline setting.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.createTemplateAnalysis
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("POST", f"{_TEMPLATES_PATH}/{template_id}/analyses")
        return TemplateAnalysis.model_validate(response.json())

    async def list_analyses(self, template_id: str) -> list[TemplateAnalysis]:
        """List a template's ten newest analyses via GET /v2/templates/{template_id}/analyses.

        The list leaves out each analysis's suggestions; get_analysis has
        them. Mirrors js-sdk getTemplateAnalyses.

        Args:
            template_id: The template whose analyses to list.

        Returns:
            The newest analyses first, without their results.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplateAnalyses
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}/analyses")
        return [TemplateAnalysis.model_validate(item) for item in response.json()]

    async def get_analysis(self, template_id: str, analysis_id: str) -> TemplateAnalysis:
        """Get one template analysis via GET /v2/templates/{template_id}/analyses/{analysis_id}.

        Once it's complete, result holds the suggestions page by page.
        Mirrors js-sdk getTemplateAnalysis.

        Args:
            template_id: The template that was analyzed.
            analysis_id: The analysis to get.

        Returns:
            The analysis and, once complete, its suggestions.

        Raises:
            NotFoundError: No such analysis for the template.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.getTemplateAnalysis
        @sdkGroup Template
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_TEMPLATES_PATH}/{template_id}/analyses/{analysis_id}")
        return TemplateAnalysis.model_validate(response.json())

    async def send_feedback(self, template_id: str, params: TemplateFeedbackParams) -> None:
        """Send feedback about a template to the Verdocs team via POST /v2/templates/{template_id}/feedback.

        Meant for template maintainers reporting field auto-detection and
        formatting issues, not for signers. Verdocs makes no response or
        routing commitment for these. Mirrors js-sdk sendTemplateFeedback,
        whose status marker nothing reads, so this returns None.

        Example:
            await endpoint.templates.send_feedback(
                template_id, TemplateFeedbackParams(comments="The date fields on page 2 were missed.", page=2)
            )

        Args:
            template_id: The template the feedback is about.
            params: The feedback and where it came from.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation template.sendTemplateFeedback
        @sdkGroup Template
        @sdkPage Endpoints
        """
        await self._endpoint._request(
            "POST",
            f"{_TEMPLATES_PATH}/{template_id}/feedback",
            json=params.model_dump(mode="json", exclude_none=True),
        )
