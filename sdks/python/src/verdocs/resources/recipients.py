"""Recipient and signing-session operations (js-sdk: Envelopes/Recipients.ts).

The signing-side calls here (agree, decline, submit, verify_signer, and the
QES calls) expect a signing session on the endpoint, minted by
start_signing_session or taken from get_in_person_link; the endpoint sends
signing tokens under the header the deployed API expects. The creator-side
calls (update, remind, reset, get_in_person_link) expect a user session.

The js-sdk's getQesReturnUrl and consumeQesResult read and rewrite the
browser's address bar. There is no address bar here, so get_qes_return_url and
consume_qes_result take the URL as an argument and return the cleaned one.
"""

from __future__ import annotations

from typing import TYPE_CHECKING, Any, TypeGuard, get_args
from urllib.parse import parse_qsl, quote, quote_plus, urlsplit, urlunsplit

from ..errors import VerdocsAPIError
from ..models.base import QesResult
from ..models.core import Recipient
from ..models.envelopes import (
    InPersonLinkResponse,
    QesSessionStartParams,
    QesSessionStartResponse,
    QesStateResponse,
    RecipientAgreeParams,
    RecipientDelegateParams,
    RecipientSubmitParams,
    RecipientUpdateParams,
    RecipientVerifyIdParams,
    RecipientVerifyParams,
    SignerTokenResponse,
)
from .envelopes import _async_multipart_request, _file_part, _multipart_request

if TYPE_CHECKING:
    from .._endpoint import AsyncVerdocsEndpoint, VerdocsEndpoint

_SIGN_PATH = "/v2/sign"


def _recipient_path(envelope_id: str, role_name: str) -> str:
    # Role names routinely contain spaces ("Recipient 1"), so we encode them
    # the way the js-sdk's encodeURIComponent does.
    return f"/v2/envelopes/{envelope_id}/recipients/{quote(role_name, safe='')}"


def _agree_body(disclosures: str | None, params: RecipientAgreeParams | None) -> dict[str, Any]:
    body: dict[str, Any] = params.model_dump(mode="json", exclude_unset=True) if params is not None else {}
    if disclosures is not None:
        body["disclosures"] = disclosures
    return body


def _verify_body(params: RecipientVerifyParams) -> dict[str, Any]:
    # exclude_none rather than exclude_unset: the auth_method tag has a
    # default, and dropping unset fields would drop the tag with them.
    return params.model_dump(mode="json", exclude_none=True)


# GBG checks the photos while the request waits, which regularly takes close
# to a minute, so ID verification gets at least three minutes like the js-sdk
# gives it. An endpoint already configured for longer keeps its own timeout.
_ID_VERIFY_TIMEOUT = 180.0


def _id_verify_parts(params: RecipientVerifyIdParams) -> tuple[dict[str, Any], list[tuple[str, Any]]]:
    data = {"auth_method": "id", "country_code": params.country_code, "document_type": params.document_type}
    files = [("front_image", _file_part(params.front_image))]
    if params.back_image is not None:
        files.append(("back_image", _file_part(params.back_image)))
    files.append(("face_image", _file_part(params.face_image)))
    return data, files


def is_id_retake_required(error: object) -> TypeGuard[VerdocsAPIError]:
    """Check whether an exception is an ID verification attempt whose photos need retaking.

    verify_signer raises a 400 VerdocsAPIError whose body lists each photo to
    retake and why, so the signer can be shown exactly what to fix. Parse the
    body with IdRetakeResponse to read it.

    Example:
        from verdocs import IdRetakeResponse, RecipientVerifyIdParams, VerdocsError, is_id_retake_required

        try:
            endpoint.recipients.verify_signer(
                RecipientVerifyIdParams(
                    country_code="USA",
                    document_type="driverLicense",
                    front_image="front.jpg",
                    back_image="back.jpg",
                    face_image="selfie.jpg",
                )
            )
        except VerdocsError as error:
            if is_id_retake_required(error):
                retake = IdRetakeResponse.model_validate(error.body)
                # e.g. [IdImageErrors(image="face_image", errors=["Poor Quality Selfie"])]
                show_retake_prompts(retake.images)

    Args:
        error: Any object, usually a caught exception.

    Returns:
        True if error is a 400 with code "id_retake" and an images list,
        narrowing its type to VerdocsAPIError for checkers.

    @sdkOperation recipient.isIdRetakeRequired
    @sdkGroup Recipient
    @sdkPage Helpers
    """
    if not isinstance(error, VerdocsAPIError) or error.status_code != 400:
        return False
    body = error.body
    return isinstance(body, dict) and body.get("code") == "id_retake" and isinstance(body.get("images"), list)


_QES_RESULTS: tuple[QesResult, ...] = get_args(QesResult)


def _form_encode(value: str) -> str:
    # URLSearchParams writes application/x-www-form-urlencoded: spaces become
    # "+", and everything but letters, digits, and *-._ is escaped. Python's
    # quote_plus leaves "~" alone and escapes "*", so we patch both.
    return quote_plus(value, safe="*").replace("~", "%7E")


def _without_qes_result(url: str) -> tuple[str | None, str]:
    # Like the js-sdk's searchParams.delete, this rewrites the whole query
    # string even when there was no qes_result, so "?a=b%20c" comes back as
    # "?a=b+c", and an emptied query loses its "?".
    parts = urlsplit(url)
    pairs = parse_qsl(parts.query, keep_blank_values=True)
    found = next((value for key, value in pairs if key == "qes_result"), None)
    query = "&".join(f"{_form_encode(key)}={_form_encode(value)}" for key, value in pairs if key != "qes_result")
    return found, urlunsplit((parts.scheme, parts.netloc, parts.path, query, parts.fragment))


def get_qes_return_url(current_url: str) -> str:
    """Get the return_url to pass to start_qes_session: the signer's current page minus any old qes_result.

    Adapts js-sdk getQesReturnUrl, which reads the browser's address bar.
    Pass the URL of the signing page the signer is on, so eID Easy sends
    them back to the same session.

    Example:
        return_url = get_qes_return_url(request.url)
        start = endpoint.recipients.start_qes_session(QesSessionStartParams(return_url=return_url))

    Args:
        current_url: The page the signer is on, as an absolute URL.

    Returns:
        The same URL with qes_result removed from its query string.

    @sdkOperation recipient.getQesReturnUrl
    @sdkGroup Recipient
    @sdkPage Helpers
    """
    return _without_qes_result(current_url)[1]


def consume_qes_result(url: str) -> tuple[QesResult | None, str]:
    """Read the qes_result a signer came back from eID Easy with, and get the URL without it.

    Adapts js-sdk consumeQesResult, which reads the browser's address bar and
    rewrites it so a reload doesn't act on the result twice. Redirect the
    signer to the returned URL to get the same effect. A "signed" result
    still needs get_qes_state to confirm the signature.

    Example:
        result, clean_url = consume_qes_result(request.url)
        if result == "signed":
            state = endpoint.recipients.get_qes_state()

    Args:
        url: The URL the signer landed on, as an absolute URL.

    Returns:
        The result ("signed", "fail", or "cancel"), or None when there isn't
        a recognized one, plus the URL with qes_result removed. With no
        qes_result at all, the URL comes back unchanged.

    @sdkOperation recipient.consumeQesResult
    @sdkGroup Recipient
    @sdkPage Helpers
    """
    found, cleaned = _without_qes_result(url)
    if not found:
        return None, url
    result = next((known for known in _QES_RESULTS if known == found), None)
    return result, cleaned


class Recipients:
    """Recipient calls for a sync endpoint."""

    def __init__(self, endpoint: VerdocsEndpoint) -> None:
        self._endpoint = endpoint

    def agree(
        self,
        envelope_id: str,
        role_name: str,
        disclosures: str | None = None,
        params: RecipientAgreeParams | None = None,
    ) -> Recipient:
        """Agree to the electronic signing disclosures, the first step of every signing session.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/agree.
        Requires a signing session for this role, or a user session that can
        act for it (the envelope owner). Mirrors js-sdk envelopeRecipientAgree.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role agreeing to the disclosures.
            disclosures: The disclosure text the recipient accepted.
                DEFAULT_DISCLOSURES in verdocs.models.envelopes carries the
                stock text used when the organization has no override.
            params: Optional locale and timezone to record for the recipient.

        Returns:
            The updated recipient.

        Raises:
            VerdocsAPIError: The session cannot act for this role.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.envelopeRecipientAgree
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "POST", f"{_recipient_path(envelope_id, role_name)}/agree", json=_agree_body(disclosures, params)
        )
        return Recipient.model_validate(response.json())

    def decline(self, envelope_id: str, role_name: str) -> Recipient:
        """Decline to sign, ending the envelope for everyone.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/decline
        with a signing session for this role (or a user session that can act
        for it). Once any recipient declines, the envelope becomes non-viable
        and later recipients may no longer act; the creator is notified.
        Mirrors js-sdk envelopeRecipientDecline.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role declining.

        Returns:
            The updated recipient.

        Raises:
            VerdocsAPIError: The session cannot act for this role.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.envelopeRecipientDecline
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", f"{_recipient_path(envelope_id, role_name)}/decline")
        return Recipient.model_validate(response.json())

    def submit(self, envelope_id: str, role_name: str, params: RecipientSubmitParams | None = None) -> Recipient:
        """Submit the envelope: this recipient's signing is finished.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/submit
        with a signing session for this role (or a user session that can act
        for it). Every required field must be valid and completed for this to
        succeed. Mirrors js-sdk envelopeRecipientSubmit.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role submitting.
            params: Optional locale and timezone to record for the recipient.

        Returns:
            The updated recipient.

        Raises:
            VerdocsAPIError: Fields are incomplete, or the recipient already
                declined or was canceled.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.envelopeRecipientSubmit
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        body = params.model_dump(mode="json", exclude_unset=True) if params is not None else None
        response = self._endpoint._request("POST", f"{_recipient_path(envelope_id, role_name)}/submit", json=body)
        return Recipient.model_validate(response.json())

    def start_signing_session(self, envelope_id: str, role_name: str, key: str) -> SignerTokenResponse:
        """Begin a signing session for an envelope using an invite access key.

        Calls POST /v2/sign/unauth/{envelope_id}/{role_name}/{key}; no prior
        session is needed. The returned signing token is applied to this
        endpoint (mirroring the js-sdk), so signing calls work immediately;
        use a dedicated endpoint rather than one holding an active user
        session. For in-person signing by an authenticated user, call
        get_in_person_link instead; its access_key.key works here too.
        Mirrors js-sdk startSigningSession.

        Example:
            signing = VerdocsEndpoint(session_type="signing")
            session = signing.recipients.start_signing_session(envelope_id, "Recipient 1", key)
            signing.recipients.agree(envelope_id, "Recipient 1", DEFAULT_DISCLOSURES)

        Args:
            envelope_id: The envelope to sign.
            role_name: The role to sign as.
            key: Access key from the email/SMS invite or the envelope creator.

        Returns:
            The signing session: token, envelope, recipient, and any stored
            signature/initial blocks.

        Raises:
            VerdocsAPIError: The key is invalid, expired, or already used up.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.startSigningSession
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "POST", f"{_SIGN_PATH}/unauth/{envelope_id}/{quote(role_name, safe='')}/{key}"
        )
        result = SignerTokenResponse.model_validate(response.json())
        self._endpoint.set_token(result.access_token, "signing")
        return result

    def get_in_person_link(self, envelope_id: str, role_name: str) -> InPersonLinkResponse:
        """Get an in-person signing link for a recipient.

        Calls POST /v2/sign/in-person/{envelope_id}/{role_name} with a user
        session; only the envelope owner/creator may call it. The response
        carries a Web link, the raw access key for later session starts (see
        start_signing_session), and an access token that is already a valid
        signing session for immediate embedding. In-person signing is
        considered lower-security than authenticated signing and the envelope
        certificate reflects that. Mirrors js-sdk getInPersonLink.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to generate the link for.

        Returns:
            The link, access key, signing token, envelope, and recipient.

        Raises:
            AuthenticationError: The endpoint has no valid user session.
            VerdocsAPIError: The caller does not own the envelope.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.getInPersonLink
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", f"{_SIGN_PATH}/in-person/{envelope_id}/{quote(role_name, safe='')}")
        return InPersonLinkResponse.model_validate(response.json())

    def verify_signer(self, params: RecipientVerifyParams) -> SignerTokenResponse:
        """Complete one recipient verification step within a signing session.

        Calls POST /v2/sign/verify with a signing session. When a recipient
        has auth_methods configured, each must be completed (after agreeing
        to disclosures) before documents can be viewed, fields filled, or the
        envelope submitted. This is also the real KBA flow: the endpoint.kba
        stubs target routes the deployed API no longer has. Mirrors js-sdk
        verifySigner.

        Example:
            session = endpoint.recipients.verify_signer(
                RecipientVerifyPasscodeParams(code="1234")
            )

        ID verification sends the photos as multipart/form-data and can take
        up to a minute while GBG checks them, so it allows at least three
        minutes.
        When a photo can't be used it raises a 400 that is_id_retake_required()
        recognizes.

        Args:
            params: The verification step being completed: passcode, email,
                sms, kba, or id.

        Returns:
            The updated signing session.

        Raises:
            VerdocsAPIError: The verification failed, or ID photos need
                retaking (see is_id_retake_required).
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.verifySigner
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        if isinstance(params, RecipientVerifyIdParams):
            data, files = _id_verify_parts(params)
            response = _multipart_request(
                self._endpoint,
                "POST",
                f"{_SIGN_PATH}/verify",
                data=data,
                files=files,
                timeout=max(_ID_VERIFY_TIMEOUT, self._endpoint.timeout),
            )
        else:
            response = self._endpoint._request("POST", f"{_SIGN_PATH}/verify", json=_verify_body(params))
        return SignerTokenResponse.model_validate(response.json())

    def delegate(self, envelope_id: str, role_name: str, params: RecipientDelegateParams) -> Recipient:
        """Delegate this recipient's signing responsibility to someone else.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/delegate
        with a signing session for this role; the envelope sender must have
        enabled delegation for the recipient, and only the recipient may call
        it. The original role is renamed to record the hand-off and a new
        recipient with the same role_name, order, and sequence is added.
        Unless no_contact is set, the new recipient and the creator are
        notified. Mirrors js-sdk delegateRecipient.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role delegating their tasks.
            params: Name and contact details of the new recipient.

        Returns:
            The newly added recipient. (The js-sdk types this response as a
            status object, but the server returns the new recipient row.)

        Raises:
            VerdocsAPIError: Delegation is not enabled or the caller is not
                the recipient.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.delegateRecipient
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "POST",
            f"{_recipient_path(envelope_id, role_name)}/delegate",
            json=params.model_dump(mode="json", exclude_unset=True),
        )
        return Recipient.model_validate(response.json())

    def update(self, envelope_id: str, role_name: str, params: RecipientUpdateParams) -> Recipient:
        """Update a recipient's details, or trigger a remind/reset action.

        Calls PATCH /v2/envelopes/{envelope_id}/recipients/{role_name} with a
        user session; the caller must own the envelope, and the envelope must
        still be active. Changing the email or phone sends a new invite, so
        rate-limit this in user interfaces; excessive use may draw
        rate-limiting to prevent abuse. The call returns 200 even when the
        envelope's no_contact flag suppresses the messages. Mirrors js-sdk
        updateRecipient.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to update.
            params: The fields to change; unset fields are left alone.

        Returns:
            The updated recipient, with freshly generated access keys under
            the access_keys extra field.

        Raises:
            NotFoundError: No such envelope or recipient.
            VerdocsAPIError: The envelope is inactive, or a changed auth
                field was already completed by the recipient.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.updateRecipient
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "PATCH",
            _recipient_path(envelope_id, role_name),
            json=params.model_dump(mode="json", exclude_unset=True),
        )
        return Recipient.model_validate(response.json())

    def remind(self, envelope_id: str, role_name: str) -> Recipient:
        """Send a reminder invite to a recipient.

        Calls PATCH /v2/envelopes/{envelope_id}/recipients/{role_name} with
        action=remind and a user session. The recipient must still be an
        active member of the flow (not declined, already submitted, etc).
        Mirrors js-sdk remindRecipient. (The js-sdk types this response as a
        status object, but the server returns the recipient row.)

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to remind.

        Returns:
            The recipient that was reminded.

        Raises:
            NotFoundError: No such envelope or recipient.
            VerdocsAPIError: The recipient can no longer act.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.remindRecipient
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request("PATCH", _recipient_path(envelope_id, role_name), json={"action": "remind"})
        return Recipient.model_validate(response.json())

    def reset(self, envelope_id: str, role_name: str) -> Recipient:
        """Fully reset a recipient so they can restart failed KBA flows or refill fields.

        Calls PATCH /v2/envelopes/{envelope_id}/recipients/{role_name} with
        action=reset and a user session. Cannot be used on a canceled or
        completed envelope, but does reactivate an envelope marked declined.
        Mirrors js-sdk resetRecipient. (The js-sdk types this response as a
        status object, but the server returns the recipient row.)

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to reset.

        Returns:
            The reset recipient.

        Raises:
            NotFoundError: No such envelope or recipient.
            VerdocsAPIError: The envelope is canceled or complete.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.resetRecipient
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request("PATCH", _recipient_path(envelope_id, role_name), json={"action": "reset"})
        return Recipient.model_validate(response.json())

    def ask_question(self, envelope_id: str, role_name: str, question: str) -> None:
        """Email the envelope's sender a question from the recipient.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/ask-question
        with a signing session for this role (or a user session that can act
        for it). The sender decides how to reply. Envelopes with no_contact
        set skip the email but still answer 200. Mirrors js-sdk askQuestion.
        The API answers with a status object that carries no other data (the
        js-sdk response type says otherwise, a known drift), so this returns
        None and relies on exceptions for failure.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role asking the question.
            question: The question to send.

        Raises:
            VerdocsAPIError: The session cannot act for this role.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.askQuestion
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        self._endpoint._request(
            "POST", f"{_recipient_path(envelope_id, role_name)}/ask-question", json={"question": question}
        )

    def request_fresh_signing_link(self, envelope_id: str, role_name: str, key: str) -> None:
        """Ask for a new signing link via POST /v2/sign/unauth/{envelope_id}/{role_name}/{key}/fresh-link.

        When a link has expired, start_signing_session fails with a 410 whose
        error is invite_expired. This issues a new link if the recipient is
        still eligible (not declined, envelope still active, and so on), or
        fails with a 400. It's rate-limited to once a minute; the 429 body
        carries retry_after in seconds, handy for a countdown on a disabled
        button. No session is needed. Mirrors js-sdk requestFreshSigningLink,
        whose status marker nothing reads, so this returns None.

        Args:
            envelope_id: The envelope the link was for.
            role_name: The role requesting the link.
            key: The access key from the link the signer followed, even if it expired.

        Raises:
            RateLimitError: A link was requested less than a minute ago.
            VerdocsAPIError: The recipient isn't eligible for a new link.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.requestFreshSigningLink
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        self._endpoint._request(
            "POST", f"{_SIGN_PATH}/unauth/{envelope_id}/{quote(role_name, safe='')}/{key}/fresh-link"
        )

    def start_qes_session(self, params: QesSessionStartParams | None = None) -> QesSessionStartResponse:
        """Start a QES signing session for a 'qualified' recipient via POST /v2/sign/qes/start.

        A qualified electronic signature only holds once every Verdocs field
        is done, so this is for after every recipient has submitted. Check
        get_qes_state first: this is rejected unless the signer's qes_state
        is "ready" or "in_progress". eID Easy sends the signer back to
        params.return_url (or their signing link) with qes_result set to
        "signed", "fail", or "cancel"; read it with consume_qes_result. A
        "signed" return still needs get_qes_state to confirm the signature.
        Needs a signing session. Mirrors js-sdk startQesSession.

        Example:
            start = endpoint.recipients.start_qes_session(
                QesSessionStartParams(return_url="https://example.com/sign/return")
            )
            # send the signer's whole window to start.signing_page_url

        Args:
            params: Where eID Easy sends the signer back to. Omit to use their signing link.

        Returns:
            The eID Easy page to send the signer to.

        Raises:
            VerdocsAPIError: The signer isn't ready for QES, or the API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.startQesSession
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        body = params.model_dump(mode="json", exclude_none=True) if params is not None else {}
        response = self._endpoint._request("POST", f"{_SIGN_PATH}/qes/start", json=body)
        return QesSessionStartResponse.model_validate(response.json())

    def get_qes_state(self) -> QesStateResponse:
        """Get where the signer stands in the envelope's QES phase via GET /v2/sign/qes/state.

        Poll this after the signer submits (to see "waiting" become "ready")
        and after they come back from eID Easy (to see "in_progress" become
        "signed" once the signature is processed). Needs a signing session.
        Mirrors js-sdk getQesState.

        Returns:
            The signer's QES state, None for recipients who aren't 'qualified'.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.getQesState
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_SIGN_PATH}/qes/state")
        return QesStateResponse.model_validate(response.json())


class AsyncRecipients:
    """Recipient calls for an async endpoint."""

    def __init__(self, endpoint: AsyncVerdocsEndpoint) -> None:
        self._endpoint = endpoint

    async def agree(
        self,
        envelope_id: str,
        role_name: str,
        disclosures: str | None = None,
        params: RecipientAgreeParams | None = None,
    ) -> Recipient:
        """Agree to the electronic signing disclosures, the first step of every signing session.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/agree.
        Requires a signing session for this role, or a user session that can
        act for it (the envelope owner). Mirrors js-sdk envelopeRecipientAgree.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role agreeing to the disclosures.
            disclosures: The disclosure text the recipient accepted.
                DEFAULT_DISCLOSURES in verdocs.models.envelopes carries the
                stock text used when the organization has no override.
            params: Optional locale and timezone to record for the recipient.

        Returns:
            The updated recipient.

        Raises:
            VerdocsAPIError: The session cannot act for this role.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "POST", f"{_recipient_path(envelope_id, role_name)}/agree", json=_agree_body(disclosures, params)
        )
        return Recipient.model_validate(response.json())

    async def decline(self, envelope_id: str, role_name: str) -> Recipient:
        """Decline to sign, ending the envelope for everyone.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/decline
        with a signing session for this role (or a user session that can act
        for it). Once any recipient declines, the envelope becomes non-viable
        and later recipients may no longer act; the creator is notified.
        Mirrors js-sdk envelopeRecipientDecline.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role declining.

        Returns:
            The updated recipient.

        Raises:
            VerdocsAPIError: The session cannot act for this role.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("POST", f"{_recipient_path(envelope_id, role_name)}/decline")
        return Recipient.model_validate(response.json())

    async def submit(self, envelope_id: str, role_name: str, params: RecipientSubmitParams | None = None) -> Recipient:
        """Submit the envelope: this recipient's signing is finished.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/submit
        with a signing session for this role (or a user session that can act
        for it). Every required field must be valid and completed for this to
        succeed. Mirrors js-sdk envelopeRecipientSubmit.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role submitting.
            params: Optional locale and timezone to record for the recipient.

        Returns:
            The updated recipient.

        Raises:
            VerdocsAPIError: Fields are incomplete, or the recipient already
                declined or was canceled.
            VerdocsConnectionError: The request never reached the API.
        """
        body = params.model_dump(mode="json", exclude_unset=True) if params is not None else None
        response = await self._endpoint._request("POST", f"{_recipient_path(envelope_id, role_name)}/submit", json=body)
        return Recipient.model_validate(response.json())

    async def start_signing_session(self, envelope_id: str, role_name: str, key: str) -> SignerTokenResponse:
        """Begin a signing session for an envelope using an invite access key.

        Calls POST /v2/sign/unauth/{envelope_id}/{role_name}/{key}; no prior
        session is needed. The returned signing token is applied to this
        endpoint (mirroring the js-sdk), so signing calls work immediately;
        use a dedicated endpoint rather than one holding an active user
        session. For in-person signing by an authenticated user, call
        get_in_person_link instead; its access_key.key works here too.
        Mirrors js-sdk startSigningSession.

        Example:
            signing = AsyncVerdocsEndpoint(session_type="signing")
            session = await signing.recipients.start_signing_session(envelope_id, "Recipient 1", key)
            await signing.recipients.agree(envelope_id, "Recipient 1", DEFAULT_DISCLOSURES)

        Args:
            envelope_id: The envelope to sign.
            role_name: The role to sign as.
            key: Access key from the email/SMS invite or the envelope creator.

        Returns:
            The signing session: token, envelope, recipient, and any stored
            signature/initial blocks.

        Raises:
            VerdocsAPIError: The key is invalid, expired, or already used up.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "POST", f"{_SIGN_PATH}/unauth/{envelope_id}/{quote(role_name, safe='')}/{key}"
        )
        result = SignerTokenResponse.model_validate(response.json())
        self._endpoint.set_token(result.access_token, "signing")
        return result

    async def get_in_person_link(self, envelope_id: str, role_name: str) -> InPersonLinkResponse:
        """Get an in-person signing link for a recipient.

        Calls POST /v2/sign/in-person/{envelope_id}/{role_name} with a user
        session; only the envelope owner/creator may call it. The response
        carries a Web link, the raw access key for later session starts (see
        start_signing_session), and an access token that is already a valid
        signing session for immediate embedding. In-person signing is
        considered lower-security than authenticated signing and the envelope
        certificate reflects that. Mirrors js-sdk getInPersonLink.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to generate the link for.

        Returns:
            The link, access key, signing token, envelope, and recipient.

        Raises:
            AuthenticationError: The endpoint has no valid user session.
            VerdocsAPIError: The caller does not own the envelope.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "POST", f"{_SIGN_PATH}/in-person/{envelope_id}/{quote(role_name, safe='')}"
        )
        return InPersonLinkResponse.model_validate(response.json())

    async def verify_signer(self, params: RecipientVerifyParams) -> SignerTokenResponse:
        """Complete one recipient verification step within a signing session.

        Calls POST /v2/sign/verify with a signing session. When a recipient
        has auth_methods configured, each must be completed (after agreeing
        to disclosures) before documents can be viewed, fields filled, or the
        envelope submitted. This is also the real KBA flow: the endpoint.kba
        stubs target routes the deployed API no longer has. Mirrors js-sdk
        verifySigner.

        Example:
            session = await endpoint.recipients.verify_signer(
                RecipientVerifyPasscodeParams(code="1234")
            )

        ID verification sends the photos as multipart/form-data and can take
        up to a minute while GBG checks them, so it allows at least three
        minutes.
        When a photo can't be used it raises a 400 that is_id_retake_required()
        recognizes.

        Args:
            params: The verification step being completed: passcode, email,
                sms, kba, or id.

        Returns:
            The updated signing session.

        Raises:
            VerdocsAPIError: The verification failed, or ID photos need
                retaking (see is_id_retake_required).
            VerdocsConnectionError: The request never reached the API.
        """
        if isinstance(params, RecipientVerifyIdParams):
            data, files = _id_verify_parts(params)
            response = await _async_multipart_request(
                self._endpoint,
                "POST",
                f"{_SIGN_PATH}/verify",
                data=data,
                files=files,
                timeout=max(_ID_VERIFY_TIMEOUT, self._endpoint.timeout),
            )
        else:
            response = await self._endpoint._request("POST", f"{_SIGN_PATH}/verify", json=_verify_body(params))
        return SignerTokenResponse.model_validate(response.json())

    async def delegate(self, envelope_id: str, role_name: str, params: RecipientDelegateParams) -> Recipient:
        """Delegate this recipient's signing responsibility to someone else.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/delegate
        with a signing session for this role; the envelope sender must have
        enabled delegation for the recipient, and only the recipient may call
        it. The original role is renamed to record the hand-off and a new
        recipient with the same role_name, order, and sequence is added.
        Unless no_contact is set, the new recipient and the creator are
        notified. Mirrors js-sdk delegateRecipient.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role delegating their tasks.
            params: Name and contact details of the new recipient.

        Returns:
            The newly added recipient. (The js-sdk types this response as a
            status object, but the server returns the new recipient row.)

        Raises:
            VerdocsAPIError: Delegation is not enabled or the caller is not
                the recipient.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "POST",
            f"{_recipient_path(envelope_id, role_name)}/delegate",
            json=params.model_dump(mode="json", exclude_unset=True),
        )
        return Recipient.model_validate(response.json())

    async def update(self, envelope_id: str, role_name: str, params: RecipientUpdateParams) -> Recipient:
        """Update a recipient's details, or trigger a remind/reset action.

        Calls PATCH /v2/envelopes/{envelope_id}/recipients/{role_name} with a
        user session; the caller must own the envelope, and the envelope must
        still be active. Changing the email or phone sends a new invite, so
        rate-limit this in user interfaces; excessive use may draw
        rate-limiting to prevent abuse. The call returns 200 even when the
        envelope's no_contact flag suppresses the messages. Mirrors js-sdk
        updateRecipient.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to update.
            params: The fields to change; unset fields are left alone.

        Returns:
            The updated recipient, with freshly generated access keys under
            the access_keys extra field.

        Raises:
            NotFoundError: No such envelope or recipient.
            VerdocsAPIError: The envelope is inactive, or a changed auth
                field was already completed by the recipient.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "PATCH",
            _recipient_path(envelope_id, role_name),
            json=params.model_dump(mode="json", exclude_unset=True),
        )
        return Recipient.model_validate(response.json())

    async def remind(self, envelope_id: str, role_name: str) -> Recipient:
        """Send a reminder invite to a recipient.

        Calls PATCH /v2/envelopes/{envelope_id}/recipients/{role_name} with
        action=remind and a user session. The recipient must still be an
        active member of the flow (not declined, already submitted, etc).
        Mirrors js-sdk remindRecipient. (The js-sdk types this response as a
        status object, but the server returns the recipient row.)

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to remind.

        Returns:
            The recipient that was reminded.

        Raises:
            NotFoundError: No such envelope or recipient.
            VerdocsAPIError: The recipient can no longer act.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "PATCH", _recipient_path(envelope_id, role_name), json={"action": "remind"}
        )
        return Recipient.model_validate(response.json())

    async def reset(self, envelope_id: str, role_name: str) -> Recipient:
        """Fully reset a recipient so they can restart failed KBA flows or refill fields.

        Calls PATCH /v2/envelopes/{envelope_id}/recipients/{role_name} with
        action=reset and a user session. Cannot be used on a canceled or
        completed envelope, but does reactivate an envelope marked declined.
        Mirrors js-sdk resetRecipient. (The js-sdk types this response as a
        status object, but the server returns the recipient row.)

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role to reset.

        Returns:
            The reset recipient.

        Raises:
            NotFoundError: No such envelope or recipient.
            VerdocsAPIError: The envelope is canceled or complete.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "PATCH", _recipient_path(envelope_id, role_name), json={"action": "reset"}
        )
        return Recipient.model_validate(response.json())

    async def ask_question(self, envelope_id: str, role_name: str, question: str) -> None:
        """Email the envelope's sender a question from the recipient.

        Calls POST /v2/envelopes/{envelope_id}/recipients/{role_name}/ask-question
        with a signing session for this role (or a user session that can act
        for it). The sender decides how to reply. Envelopes with no_contact
        set skip the email but still answer 200. Mirrors js-sdk askQuestion.
        The API answers with a status object that carries no other data (the
        js-sdk response type says otherwise, a known drift), so this returns
        None and relies on exceptions for failure.

        Args:
            envelope_id: The envelope to operate on.
            role_name: The role asking the question.
            question: The question to send.

        Raises:
            VerdocsAPIError: The session cannot act for this role.
            VerdocsConnectionError: The request never reached the API.
        """
        await self._endpoint._request(
            "POST", f"{_recipient_path(envelope_id, role_name)}/ask-question", json={"question": question}
        )

    async def request_fresh_signing_link(self, envelope_id: str, role_name: str, key: str) -> None:
        """Ask for a new signing link via POST /v2/sign/unauth/{envelope_id}/{role_name}/{key}/fresh-link.

        When a link has expired, start_signing_session fails with a 410 whose
        error is invite_expired. This issues a new link if the recipient is
        still eligible (not declined, envelope still active, and so on), or
        fails with a 400. It's rate-limited to once a minute; the 429 body
        carries retry_after in seconds, handy for a countdown on a disabled
        button. No session is needed. Mirrors js-sdk requestFreshSigningLink,
        whose status marker nothing reads, so this returns None.

        Args:
            envelope_id: The envelope the link was for.
            role_name: The role requesting the link.
            key: The access key from the link the signer followed, even if it expired.

        Raises:
            RateLimitError: A link was requested less than a minute ago.
            VerdocsAPIError: The recipient isn't eligible for a new link.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.requestFreshSigningLink
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        await self._endpoint._request(
            "POST", f"{_SIGN_PATH}/unauth/{envelope_id}/{quote(role_name, safe='')}/{key}/fresh-link"
        )

    async def start_qes_session(self, params: QesSessionStartParams | None = None) -> QesSessionStartResponse:
        """Start a QES signing session for a 'qualified' recipient via POST /v2/sign/qes/start.

        A qualified electronic signature only holds once every Verdocs field
        is done, so this is for after every recipient has submitted. Check
        get_qes_state first: this is rejected unless the signer's qes_state
        is "ready" or "in_progress". eID Easy sends the signer back to
        params.return_url (or their signing link) with qes_result set to
        "signed", "fail", or "cancel"; read it with consume_qes_result. A
        "signed" return still needs get_qes_state to confirm the signature.
        Needs a signing session. Mirrors js-sdk startQesSession.

        Example:
            start = await endpoint.recipients.start_qes_session(
                QesSessionStartParams(return_url="https://example.com/sign/return")
            )
            # send the signer's whole window to start.signing_page_url

        Args:
            params: Where eID Easy sends the signer back to. Omit to use their signing link.

        Returns:
            The eID Easy page to send the signer to.

        Raises:
            VerdocsAPIError: The signer isn't ready for QES, or the API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.startQesSession
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        body = params.model_dump(mode="json", exclude_none=True) if params is not None else {}
        response = await self._endpoint._request("POST", f"{_SIGN_PATH}/qes/start", json=body)
        return QesSessionStartResponse.model_validate(response.json())

    async def get_qes_state(self) -> QesStateResponse:
        """Get where the signer stands in the envelope's QES phase via GET /v2/sign/qes/state.

        Poll this after the signer submits (to see "waiting" become "ready")
        and after they come back from eID Easy (to see "in_progress" become
        "signed" once the signature is processed). Needs a signing session.
        Mirrors js-sdk getQesState.

        Returns:
            The signer's QES state, None for recipients who aren't 'qualified'.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation recipient.getQesState
        @sdkGroup Recipient
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_SIGN_PATH}/qes/state")
        return QesStateResponse.model_validate(response.json())
