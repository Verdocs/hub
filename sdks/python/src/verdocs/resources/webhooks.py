"""Webhook operations (js-sdk: Organizations/Webhooks.ts).

An organization has at most one webhook configuration. It cannot be deleted;
disable it by setting active to False or the URL to an empty string. Every
call here requires an admin or owner. Deliveries (each attempt to send an
event, with its retries) are kept for 90 days.
"""

from __future__ import annotations

from typing import TYPE_CHECKING, Any

from ..models.core import Webhook
from ..models.organizations import (
    WebhookDelivery,
    WebhookDeliveryDetail,
    WebhookDeliveryList,
    WebhookDeliveryListParams,
    WebhookDeliveryStats,
    WebhookSetParams,
)

if TYPE_CHECKING:
    from .._endpoint import AsyncVerdocsEndpoint, VerdocsEndpoint

_WEBHOOKS_PATH = "/v2/webhooks"


def _write_body(params: WebhookSetParams) -> dict[str, Any]:
    return params.model_dump(mode="json", exclude_unset=True)


def _deliveries_query(params: WebhookDeliveryListParams | None) -> dict[str, Any] | None:
    return params.model_dump(mode="json", exclude_none=True) if params is not None else None


def _stats_query(days: int | None) -> dict[str, Any]:
    # The js-sdk only sends days when it's truthy, so 0 falls back to the server's 30 too.
    return {"days": days} if days else {}


class Webhooks:
    """Webhook calls for a sync endpoint."""

    def __init__(self, endpoint: VerdocsEndpoint) -> None:
        self._endpoint = endpoint

    def get(self) -> Webhook:
        """Get the webhook configuration for the caller's organization via GET /v2/webhooks.

        The secret_key and client_secret come back masked to their last four
        characters; the full secret_key is only shown by rotate_secret().
        Mirrors js-sdk getWebhooks.

        Returns:
            The organization's webhook configuration.

        Raises:
            NotFoundError: The organization has never configured a webhook.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation webhook.getWebhooks
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", _WEBHOOKS_PATH)
        return Webhook.model_validate(response.json())

    def set(self, params: WebhookSetParams) -> Webhook:
        """Update (or first configure) the organization's webhook via PATCH /v2/webhooks.

        Mirrors js-sdk setWebhooks.

        Example:
            webhook = endpoint.webhooks.set(
                WebhookSetParams(
                    url="https://example.com/hooks/verdocs",
                    active=True,
                    events={"envelope_created": True, "envelope_completed": True},
                )
            )

        Args:
            params: The full configuration to apply. The URL must be HTTPS,
                or "" to disable deliveries.

        Returns:
            The updated webhook configuration.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation webhook.setWebhooks
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = self._endpoint._request("PATCH", _WEBHOOKS_PATH, json=_write_body(params))
        return Webhook.model_validate(response.json())

    def rotate_secret(self) -> Webhook:
        """Rotate (or first create) the webhook signing secret via PUT /v2/webhooks/rotate-secret.

        Until a secret exists, webhook calls carry no signature header. To
        authenticate a delivery, HMAC-SHA256 the JSON of the payload's inner
        "body" field with the secret and compare against the
        x-webhook-signature header. Pending deliveries keep the old secret
        until the next webhook fires. Mirrors js-sdk rotateWebhookSecret.

        Example:
            webhook = endpoint.webhooks.rotate_secret()
            signing_secret = webhook.secret_key  # unmasked only in this response

        Returns:
            The webhook configuration including the new secret_key.

        Raises:
            NotFoundError: The organization has never configured a webhook.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation webhook.rotateWebhookSecret
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = self._endpoint._request("PUT", f"{_WEBHOOKS_PATH}/rotate-secret")
        return Webhook.model_validate(response.json())

    def list_deliveries(self, params: WebhookDeliveryListParams | None = None) -> WebhookDeliveryList:
        """List the organization's webhook deliveries, newest first, via GET /v2/webhooks/deliveries.

        Mirrors js-sdk getWebhookDeliveries.

        Example:
            page = endpoint.webhooks.list_deliveries(WebhookDeliveryListParams(status="failed", rows=50))

        Args:
            params: Filters and paging. Omit for the newest 25.

        Returns:
            One page of deliveries plus the total count.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation webhook.getWebhookDeliveries
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_WEBHOOKS_PATH}/deliveries", params=_deliveries_query(params))
        return WebhookDeliveryList.model_validate(response.json())

    def get_delivery_stats(self, days: int | None = None) -> list[WebhookDeliveryStats]:
        """Get daily delivery counts by status via GET /v2/webhooks/deliveries/stats.

        Days are UTC, oldest first, and days with no deliveries are included
        with zero counts. Mirrors js-sdk getWebhookDeliveryStats.

        Args:
            days: How many days to include, up to 90. The server defaults to 30.

        Returns:
            One entry per day.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation webhook.getWebhookDeliveryStats
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_WEBHOOKS_PATH}/deliveries/stats", params=_stats_query(days))
        return [WebhookDeliveryStats.model_validate(item) for item in response.json()]

    def get_delivery(self, delivery_id: str) -> WebhookDeliveryDetail:
        """Get one webhook delivery with its payload via GET /v2/webhooks/deliveries/{delivery_id}.

        Mirrors js-sdk getWebhookDelivery.

        Args:
            delivery_id: The delivery to get.

        Returns:
            The delivery with its payload (body) and the receiver's last answer.

        Raises:
            NotFoundError: No such delivery for the organization.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation webhook.getWebhookDelivery
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_WEBHOOKS_PATH}/deliveries/{delivery_id}")
        return WebhookDeliveryDetail.model_validate(response.json())

    def resend_delivery(self, delivery_id: str) -> WebhookDelivery:
        """Send a webhook delivery again via POST /v2/webhooks/deliveries/{delivery_id}/resend.

        Mirrors js-sdk resendWebhookDelivery.

        Args:
            delivery_id: The delivery to send again.

        Returns:
            The delivery after the attempt.

        Raises:
            NotFoundError: No such delivery for the organization.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation webhook.resendWebhookDelivery
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", f"{_WEBHOOKS_PATH}/deliveries/{delivery_id}/resend")
        return WebhookDelivery.model_validate(response.json())


class AsyncWebhooks:
    """Webhook calls for an async endpoint."""

    def __init__(self, endpoint: AsyncVerdocsEndpoint) -> None:
        self._endpoint = endpoint

    async def get(self) -> Webhook:
        """Get the webhook configuration for the caller's organization via GET /v2/webhooks.

        The secret_key and client_secret come back masked to their last four
        characters; the full secret_key is only shown by rotate_secret().
        Mirrors js-sdk getWebhooks.

        Returns:
            The organization's webhook configuration.

        Raises:
            NotFoundError: The organization has never configured a webhook.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("GET", _WEBHOOKS_PATH)
        return Webhook.model_validate(response.json())

    async def set(self, params: WebhookSetParams) -> Webhook:
        """Update (or first configure) the organization's webhook via PATCH /v2/webhooks.

        Mirrors js-sdk setWebhooks.

        Example:
            webhook = await endpoint.webhooks.set(
                WebhookSetParams(
                    url="https://example.com/hooks/verdocs",
                    active=True,
                    events={"envelope_created": True, "envelope_completed": True},
                )
            )

        Args:
            params: The full configuration to apply. The URL must be HTTPS,
                or "" to disable deliveries.

        Returns:
            The updated webhook configuration.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("PATCH", _WEBHOOKS_PATH, json=_write_body(params))
        return Webhook.model_validate(response.json())

    async def rotate_secret(self) -> Webhook:
        """Rotate (or first create) the webhook signing secret via PUT /v2/webhooks/rotate-secret.

        Until a secret exists, webhook calls carry no signature header. To
        authenticate a delivery, HMAC-SHA256 the JSON of the payload's inner
        "body" field with the secret and compare against the
        x-webhook-signature header. Pending deliveries keep the old secret
        until the next webhook fires. Mirrors js-sdk rotateWebhookSecret.

        Example:
            webhook = await endpoint.webhooks.rotate_secret()
            signing_secret = webhook.secret_key  # unmasked only in this response

        Returns:
            The webhook configuration including the new secret_key.

        Raises:
            NotFoundError: The organization has never configured a webhook.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("PUT", f"{_WEBHOOKS_PATH}/rotate-secret")
        return Webhook.model_validate(response.json())

    async def list_deliveries(self, params: WebhookDeliveryListParams | None = None) -> WebhookDeliveryList:
        """List the organization's webhook deliveries, newest first, via GET /v2/webhooks/deliveries.

        Args:
            params: Filters and paging. Omit for the newest 25.

        Returns:
            One page of deliveries plus the total count.

        @sdkOperation webhook.getWebhookDeliveries
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "GET", f"{_WEBHOOKS_PATH}/deliveries", params=_deliveries_query(params)
        )
        return WebhookDeliveryList.model_validate(response.json())

    async def get_delivery_stats(self, days: int | None = None) -> list[WebhookDeliveryStats]:
        """Get daily delivery counts by status via GET /v2/webhooks/deliveries/stats.

        Args:
            days: How many days to include, up to 90. The server defaults to 30.

        Returns:
            One entry per UTC day, oldest first.

        @sdkOperation webhook.getWebhookDeliveryStats
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_WEBHOOKS_PATH}/deliveries/stats", params=_stats_query(days))
        return [WebhookDeliveryStats.model_validate(item) for item in response.json()]

    async def get_delivery(self, delivery_id: str) -> WebhookDeliveryDetail:
        """Get one webhook delivery with its payload via GET /v2/webhooks/deliveries/{delivery_id}.

        Args:
            delivery_id: The delivery to get.

        Returns:
            The delivery with its payload (body) and the receiver's last answer.

        @sdkOperation webhook.getWebhookDelivery
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_WEBHOOKS_PATH}/deliveries/{delivery_id}")
        return WebhookDeliveryDetail.model_validate(response.json())

    async def resend_delivery(self, delivery_id: str) -> WebhookDelivery:
        """Send a webhook delivery again via POST /v2/webhooks/deliveries/{delivery_id}/resend.

        Args:
            delivery_id: The delivery to send again.

        Returns:
            The delivery after the attempt.

        @sdkOperation webhook.resendWebhookDelivery
        @sdkGroup Webhook
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("POST", f"{_WEBHOOKS_PATH}/deliveries/{delivery_id}/resend")
        return WebhookDelivery.model_validate(response.json())
