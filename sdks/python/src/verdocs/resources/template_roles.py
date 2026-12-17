"""Template role operations (js-sdk: Templates/Roles.ts).

Roles are always enumerated under template objects, so there are no list or
get calls here; fetch the template for the latest role list. Role names may
contain spaces and other URL-hostile characters, so update and delete quote
the name into the path. renumber_roles is the js-sdk's client-side
renumbering helper, so it lives here as a module-level function.
"""

from __future__ import annotations

from collections.abc import Sequence
from typing import TYPE_CHECKING, Any, Protocol, TypeVar, cast
from urllib.parse import quote

from ..models import Role, VerdocsModel
from ..models.templates import RoleCreateParams, RolePosition, RoleUpdateParams

if TYPE_CHECKING:
    from .._endpoint import AsyncVerdocsEndpoint, VerdocsEndpoint

_ROLES_PATH = "/v2/roles"


def _write_body(params: RoleCreateParams | RoleUpdateParams) -> dict[str, Any]:
    # exclude_unset keeps untouched fields off the wire so the server defaults
    # (type signer, sequence 1, order 1) apply.
    return params.model_dump(mode="json", exclude_unset=True)


class TemplateRoles:
    """Template role calls for a sync endpoint."""

    def __init__(self, endpoint: VerdocsEndpoint) -> None:
        self._endpoint = endpoint

    def create(self, template_id: str, params: RoleCreateParams) -> Role:
        """Add a role to a template via POST /v2/roles/{template_id}. Mirrors js-sdk createTemplateRole.

        Example:
            role = template_roles.create(template.id, RoleCreateParams(name="Tenant 1", type="signer"))

        Args:
            template_id: ID of the template to add the role to.
            params: The role definition; only name is required.

        Returns:
            The newly created role.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation role.createTemplateRole
        @sdkGroup Role
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", f"{_ROLES_PATH}/{template_id}", json=_write_body(params))
        return Role.model_validate(response.json())

    def update(self, template_id: str, name: str, params: RoleUpdateParams) -> Role:
        """Update a role via PATCH /v2/roles/{template_id}/{name}. Mirrors js-sdk updateTemplateRole.

        The current role name rides in the path (quoted, so spaces are fine).
        Set params.name to rename; renames fail when the new name is already
        used within the template.

        Args:
            template_id: ID of the template the role belongs to.
            name: The role's current name.
            params: The fields to change; unset fields are left alone.

        Returns:
            The updated role.

        Raises:
            NotFoundError: The template or role does not exist.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation role.updateTemplateRole
        @sdkGroup Role
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "PATCH", f"{_ROLES_PATH}/{template_id}/{quote(name, safe='')}", json=_write_body(params)
        )
        return Role.model_validate(response.json())

    def delete(self, template_id: str, name: str) -> None:
        """Delete a role via DELETE /v2/roles/{template_id}/{name}. Mirrors js-sdk deleteTemplateRole.

        The role's fields are deleted with it. The server answers with a
        status object that nothing consumes, so this returns None and relies
        on exceptions for failure.

        Args:
            template_id: ID of the template the role belongs to.
            name: Name of the role to delete.

        Raises:
            NotFoundError: The template or role does not exist.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation role.deleteTemplateRole
        @sdkGroup Role
        @sdkPage Endpoints
        """
        self._endpoint._request("DELETE", f"{_ROLES_PATH}/{template_id}/{quote(name, safe='')}")

    def arrange(self, template_id: str, roles: list[RolePosition]) -> list[Role]:
        """Move several roles between steps in one call via PATCH /v2/roles/{template_id}.

        Handy for swapping two steps. Roles you leave out keep their places.
        The template's roles come back with steps numbered 1..N and each
        step's roles numbered 1..M. Mirrors js-sdk arrangeTemplateRoles.

        Example:
            roles = endpoint.template_roles.arrange(
                template_id, [RolePosition(name="Seller", sequence=1), RolePosition(name="Buyer", sequence=2)]
            )

        Args:
            template_id: The template whose roles to move.
            roles: The roles to move, each with its new step (sequence) and
                optionally its place within the step (order).

        Returns:
            All of the template's roles, in workflow order.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation role.arrangeTemplateRoles
        @sdkGroup Role
        @sdkPage Endpoints
        """
        body = {"roles": [role.model_dump(mode="json", exclude_none=True) for role in roles]}
        response = self._endpoint._request("PATCH", f"{_ROLES_PATH}/{template_id}", json=body)
        return [Role.model_validate(item) for item in response.json()]


class AsyncTemplateRoles:
    """Template role calls for an async endpoint."""

    def __init__(self, endpoint: AsyncVerdocsEndpoint) -> None:
        self._endpoint = endpoint

    async def create(self, template_id: str, params: RoleCreateParams) -> Role:
        """Add a role to a template via POST /v2/roles/{template_id}. Mirrors js-sdk createTemplateRole.

        Example:
            role = await template_roles.create(template.id, RoleCreateParams(name="Tenant 1", type="signer"))

        Args:
            template_id: ID of the template to add the role to.
            params: The role definition; only name is required.

        Returns:
            The newly created role.

        Raises:
            NotFoundError: No visible template has that ID.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request("POST", f"{_ROLES_PATH}/{template_id}", json=_write_body(params))
        return Role.model_validate(response.json())

    async def update(self, template_id: str, name: str, params: RoleUpdateParams) -> Role:
        """Update a role via PATCH /v2/roles/{template_id}/{name}. Mirrors js-sdk updateTemplateRole.

        The current role name rides in the path (quoted, so spaces are fine).
        Set params.name to rename; renames fail when the new name is already
        used within the template.

        Args:
            template_id: ID of the template the role belongs to.
            name: The role's current name.
            params: The fields to change; unset fields are left alone.

        Returns:
            The updated role.

        Raises:
            NotFoundError: The template or role does not exist.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        response = await self._endpoint._request(
            "PATCH", f"{_ROLES_PATH}/{template_id}/{quote(name, safe='')}", json=_write_body(params)
        )
        return Role.model_validate(response.json())

    async def delete(self, template_id: str, name: str) -> None:
        """Delete a role via DELETE /v2/roles/{template_id}/{name}. Mirrors js-sdk deleteTemplateRole.

        The role's fields are deleted with it. The server answers with a
        status object that nothing consumes, so this returns None and relies
        on exceptions for failure.

        Args:
            template_id: ID of the template the role belongs to.
            name: Name of the role to delete.

        Raises:
            NotFoundError: The template or role does not exist.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.
        """
        await self._endpoint._request("DELETE", f"{_ROLES_PATH}/{template_id}/{quote(name, safe='')}")

    async def arrange(self, template_id: str, roles: list[RolePosition]) -> list[Role]:
        """Move several roles between steps in one call via PATCH /v2/roles/{template_id}.

        Handy for swapping two steps. Roles you leave out keep their places.
        The template's roles come back with steps numbered 1..N and each
        step's roles numbered 1..M. Mirrors js-sdk arrangeTemplateRoles.

        Example:
            roles = await endpoint.template_roles.arrange(
                template_id, [RolePosition(name="Seller", sequence=1), RolePosition(name="Buyer", sequence=2)]
            )

        Args:
            template_id: The template whose roles to move.
            roles: The roles to move, each with its new step (sequence) and
                optionally its place within the step (order).

        Returns:
            All of the template's roles, in workflow order.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation role.arrangeTemplateRoles
        @sdkGroup Role
        @sdkPage Endpoints
        """
        body = {"roles": [role.model_dump(mode="json", exclude_none=True) for role in roles]}
        response = await self._endpoint._request("PATCH", f"{_ROLES_PATH}/{template_id}", json=body)
        return [Role.model_validate(item) for item in response.json()]


class _PositionedRole(Protocol):
    name: str
    sequence: int
    order: int


_RoleT = TypeVar("_RoleT", bound=VerdocsModel)


def renumber_roles(roles: Sequence[_RoleT], first: Sequence[str] = ()) -> list[_RoleT]:
    """Number a template's steps 1..N and each step's roles 1..M, the way the API stores them.

    Roles named in first win ties for a spot, in that order, so a role just
    placed at an occupied spot takes it. Use it to show a move before the API
    replies. Ports js-sdk Templates/Roles.ts renumberRoles: the input is left
    alone and renumbered copies come back.

    Example:
        # Seller was just dropped onto step 1, which Buyer already holds
        roles = renumber_roles(template.roles or [], first=["Seller"])

    Args:
        roles: Roles (or any models with name, sequence, and order) to renumber.
        first: Role names that win ties, in priority order.

    Returns:
        Copies of the roles in workflow order with sequence and order renumbered.

    @sdkOperation role.renumberRoles
    @sdkGroup Role
    @sdkPage Helpers
    """
    priority = list(first)

    def rank(name: str) -> int:
        return priority.index(name) if name in priority else len(priority)

    def key(role: _RoleT) -> tuple[int, int, int, str]:
        positioned = cast(_PositionedRole, role)
        return (positioned.sequence, positioned.order, rank(positioned.name), positioned.name)

    ordered = sorted(roles, key=key)
    steps: list[int] = []
    for role in ordered:
        sequence = cast(_PositionedRole, role).sequence
        if sequence not in steps:
            steps.append(sequence)

    counts: dict[int, int] = {}
    renumbered: list[_RoleT] = []
    for role in ordered:
        sequence = steps.index(cast(_PositionedRole, role).sequence) + 1
        counts[sequence] = counts.get(sequence, 0) + 1
        renumbered.append(role.model_copy(update={"sequence": sequence, "order": counts[sequence]}))
    return renumbered
