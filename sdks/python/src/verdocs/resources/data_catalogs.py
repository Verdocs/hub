"""Data catalog operations (js-sdk: Organizations/DataCatalog.ts).

A data catalog lists the keys template fields can be bound to with data_key
and filled from an envelope create's prefill_data. Members can read catalogs
and propose entries; creating, changing, releasing, and deleting catalogs
takes an admin or owner. Catalogs shared by an organization above this one,
and those Verdocs approved for the public marketplace, can be imported.
"""

from __future__ import annotations

from typing import TYPE_CHECKING, Any, Literal
from urllib.parse import quote

from ..models.organizations import (
    DataCatalog,
    DataCatalogCreateParams,
    DataCatalogEntry,
    DataCatalogEntrySaveParams,
    DataCatalogEntryUpdateParams,
    DataCatalogListing,
    DataCatalogListingPreview,
    DataCatalogSubmission,
    DataCatalogUpdate,
    DataCatalogUpdateParams,
    DataCatalogVersion,
)

if TYPE_CHECKING:
    from .._endpoint import AsyncVerdocsEndpoint, VerdocsEndpoint

# How to settle one key when applying an imported catalog's update.
DataCatalogResolution = Literal["source", "local"]


def _catalog_path(organization_id: str, catalog_id: str | None = None) -> str:
    base = f"/v2/organizations/{organization_id}/data-catalogs"
    return f"{base}/{catalog_id}" if catalog_id else base


def _entry_path(organization_id: str, catalog_id: str, key: str) -> str:
    # Keys hold dots and dashes, which pass through; we still encode them the
    # way the js-sdk's encodeURIComponent does so nothing odd reaches the path.
    return f"{_catalog_path(organization_id, catalog_id)}/entries/{quote(key, safe='')}"


def _marketplace_path(organization_id: str) -> str:
    return f"/v2/organizations/{organization_id}/data-catalog-marketplace"


def _write_body(params: DataCatalogCreateParams | DataCatalogUpdateParams | DataCatalogEntryUpdateParams) -> Any:
    # exclude_unset keeps an explicit None on the wire, which clears nullable
    # fields like description. by_alias sends DataCatalogCreateParams.import_ as "import".
    return params.model_dump(mode="json", exclude_unset=True, by_alias=True)


def _entries_body(entries: list[DataCatalogEntrySaveParams]) -> dict[str, Any]:
    return {"entries": [entry.model_dump(mode="json", exclude_unset=True) for entry in entries]}


def _notes_body(notes: str | None) -> dict[str, Any]:
    # The js-sdk sends {notes} and JSON drops an undefined value, so no notes means an empty body.
    return {"notes": notes} if notes is not None else {}


def _marketplace_query(q: str | None) -> dict[str, Any] | None:
    return {"q": q} if q is not None else None


class DataCatalogs:
    """Data catalog calls for a sync endpoint."""

    def __init__(self, endpoint: VerdocsEndpoint) -> None:
        self._endpoint = endpoint

    def list(self, organization_id: str) -> list[DataCatalog]:
        """List an organization's data catalogs via GET /v2/organizations/{organization_id}/data-catalogs.

        Each one shows whether it's the default and whether an imported
        catalog has an update waiting. Mirrors js-sdk getDataCatalogs.

        Example:
            catalogs = endpoint.data_catalogs.list(organization_id)

        Args:
            organization_id: The organization whose catalogs to list.

        Returns:
            The organization's catalogs, without their entries.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.getDataCatalogs
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", _catalog_path(organization_id))
        return [DataCatalog.model_validate(item) for item in response.json()]

    def get(self, organization_id: str, catalog_id: str) -> DataCatalog:
        """Get one data catalog with its entries via GET .../data-catalogs/{catalog_id}.

        Members see live entries and their own proposals; admins see every
        proposal. Mirrors js-sdk getDataCatalog.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to get.

        Returns:
            The catalog, its entries, and its newest marketplace submission.

        Raises:
            NotFoundError: No such catalog in the organization.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.getDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", _catalog_path(organization_id, catalog_id))
        return DataCatalog.model_validate(response.json())

    def create(self, organization_id: str, params: DataCatalogCreateParams) -> DataCatalog:
        """Create a data catalog via POST /v2/organizations/{organization_id}/data-catalogs.

        Start from scratch, from a JSON sample, JSON Schema, or CSV header
        row, from a list of entries, or as a copy of a marketplace catalog.
        The organization's first catalog becomes its default. Admins and
        owners only. Mirrors js-sdk createDataCatalog.

        Example:
            catalog = endpoint.data_catalogs.create(
                organization_id,
                DataCatalogCreateParams(
                    name="Applicants",
                    import_=DataCatalogImport(
                        format="json_sample", content={"applicant": {"full_name": "Jordan Rivera"}}
                    ),
                ),
            )

        Args:
            organization_id: The organization to create the catalog in.
            params: The name and at most one of import_, entries, or from_catalog_id.

        Returns:
            The new catalog.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.createDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("POST", _catalog_path(organization_id), json=_write_body(params))
        return DataCatalog.model_validate(response.json())

    def update(self, organization_id: str, catalog_id: str, params: DataCatalogUpdateParams) -> DataCatalog:
        """Rename a catalog, change its description, or share it via PATCH .../data-catalogs/{catalog_id}.

        To make a catalog the default, set default_data_catalog_id with
        organizations.update(). Admins and owners only. Mirrors js-sdk
        updateDataCatalog.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to change.
            params: The changes; unset fields are left alone.

        Returns:
            The updated catalog.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.updateDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "PATCH", _catalog_path(organization_id, catalog_id), json=_write_body(params)
        )
        return DataCatalog.model_validate(response.json())

    def delete(self, organization_id: str, catalog_id: str) -> None:
        """Delete a data catalog via DELETE .../data-catalogs/{catalog_id}.

        A catalog that templates use can't be deleted; the refusal lists the
        templates. Deleting the default leaves the organization without one
        until an admin picks another. Admins and owners only. Mirrors js-sdk
        deleteDataCatalog, whose status marker nothing reads, so this returns
        None and relies on exceptions for failure.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to delete.

        Raises:
            VerdocsAPIError: The API refused, for example because templates use the catalog.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.deleteDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        self._endpoint._request("DELETE", _catalog_path(organization_id, catalog_id))

    def save_entries(
        self, organization_id: str, catalog_id: str, entries: list[DataCatalogEntrySaveParams]
    ) -> list[DataCatalogEntry]:
        """Add or change catalog entries, matched by key, via POST .../data-catalogs/{catalog_id}/entries.

        Entries saved by an admin or owner go live and approve a matching
        proposal. Entries saved by a member become proposals for an admin to
        approve, and can't change a live entry. Mirrors js-sdk
        saveDataCatalogEntries.

        Example:
            saved = endpoint.data_catalogs.save_entries(
                organization_id,
                catalog_id,
                [DataCatalogEntrySaveParams(key="applicant.full_name", label="Applicant name")],
            )

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to save into.
            entries: Up to 500 entries. Each key may appear only once.

        Returns:
            The saved entries.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.saveDataCatalogEntries
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/entries", json=_entries_body(entries)
        )
        return [DataCatalogEntry.model_validate(item) for item in response.json()]

    def update_entry(
        self, organization_id: str, catalog_id: str, key: str, params: DataCatalogEntryUpdateParams
    ) -> DataCatalogEntry:
        """Change a catalog entry, or approve a proposal, via PATCH .../data-catalogs/{catalog_id}/entries/{key}.

        Set status to "active" to approve a member's proposal. Admins and
        owners only. Mirrors js-sdk updateDataCatalogEntry.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog the entry is in.
            key: The entry's data key, such as "applicant.full_name".
            params: The changes; unset fields are left alone.

        Returns:
            The updated entry.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.updateDataCatalogEntry
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "PATCH", _entry_path(organization_id, catalog_id, key), json=_write_body(params)
        )
        return DataCatalogEntry.model_validate(response.json())

    def delete_entry(self, organization_id: str, catalog_id: str, key: str) -> None:
        """Remove an entry from a catalog via DELETE .../data-catalogs/{catalog_id}/entries/{key}.

        Members can only withdraw their own proposals. Fields bound to the key
        keep it. Mirrors js-sdk deleteDataCatalogEntry.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog the entry is in.
            key: The entry's data key.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.deleteDataCatalogEntry
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        self._endpoint._request("DELETE", _entry_path(organization_id, catalog_id, key))

    def release_version(self, organization_id: str, catalog_id: str, notes: str | None = None) -> DataCatalogVersion:
        """Release a frozen version of a catalog's live entries via POST .../data-catalogs/{catalog_id}/versions.

        Organizations the catalog is shared with can then import it or update
        to it. Proposals aren't included. Admins and owners only. Mirrors
        js-sdk releaseDataCatalogVersion.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to release.
            notes: What changed in this version.

        Returns:
            The released version.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.releaseDataCatalogVersion
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/versions", json=_notes_body(notes)
        )
        return DataCatalogVersion.model_validate(response.json())

    def submit(self, organization_id: str, catalog_id: str, notes: str | None = None) -> DataCatalogSubmission:
        """Ask Verdocs to list a catalog in the public marketplace via POST .../data-catalogs/{catalog_id}/submissions.

        The newest released version is what gets reviewed. Nothing goes
        public until Verdocs approves it, and later releases stay private
        until they're submitted and approved too; get() shows the
        submission's status and any rejection reason. Admins and owners only.
        Mirrors js-sdk submitDataCatalog.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to submit.
            notes: What reviewers should know about this catalog.

        Returns:
            The submission, in review.

        Raises:
            VerdocsAPIError: The API rejected the request.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.submitDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/submissions", json=_notes_body(notes)
        )
        return DataCatalogSubmission.model_validate(response.json())

    def withdraw_submission(self, organization_id: str, catalog_id: str) -> DataCatalogSubmission:
        """Withdraw a marketplace submission still in review via DELETE .../data-catalogs/{catalog_id}/submission.

        Admins and owners only. Mirrors js-sdk withdrawDataCatalogSubmission.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog whose submission to withdraw.

        Returns:
            The withdrawn submission.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.withdrawDataCatalogSubmission
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("DELETE", f"{_catalog_path(organization_id, catalog_id)}/submission")
        return DataCatalogSubmission.model_validate(response.json())

    def list_versions(self, organization_id: str, catalog_id: str) -> list[DataCatalogVersion]:
        """List a catalog's released versions via GET .../data-catalogs/{catalog_id}/versions.

        Mirrors js-sdk getDataCatalogVersions.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog whose versions to list.

        Returns:
            The versions, newest first.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.getDataCatalogVersions
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_catalog_path(organization_id, catalog_id)}/versions")
        return [DataCatalogVersion.model_validate(item) for item in response.json()]

    def list_marketplace(self, organization_id: str, q: str | None = None) -> list[DataCatalogListing]:
        """Find catalogs to import via GET /v2/organizations/{organization_id}/data-catalog-marketplace.

        That's every released catalog shared by an organization above this
        one, plus those in the public marketplace. Mirrors js-sdk
        getDataCatalogMarketplace.

        Args:
            organization_id: The organization that would import.
            q: Text to search catalog names, descriptions, publishers, and keys for.

        Returns:
            The catalogs available to import.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.getDataCatalogMarketplace
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", _marketplace_path(organization_id), params=_marketplace_query(q))
        return [DataCatalogListing.model_validate(item) for item in response.json()]

    def get_listing(self, organization_id: str, catalog_id: str) -> DataCatalogListingPreview:
        """Preview one marketplace catalog via GET .../data-catalog-marketplace/{catalog_id}.

        Shows the keys of its newest released version, before importing it.
        Mirrors js-sdk getDataCatalogListing.

        Args:
            organization_id: The organization that would import.
            catalog_id: The marketplace catalog's ID.

        Returns:
            The catalog and its keys.

        Raises:
            NotFoundError: The catalog isn't available to this organization.
            VerdocsAPIError: The API returned another non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.getDataCatalogListing
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_marketplace_path(organization_id)}/{catalog_id}")
        return DataCatalogListingPreview.model_validate(response.json())

    def get_update(self, organization_id: str, catalog_id: str) -> DataCatalogUpdate:
        """Review what an imported catalog's waiting update would change via GET .../data-catalogs/{catalog_id}/update.

        Changes come key by key; removed and conflicting keys list the
        templates that use them. Mirrors js-sdk getDataCatalogUpdate.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The imported catalog to check.

        Returns:
            The changes, empty when there's nothing to apply.

        Raises:
            VerdocsAPIError: The API returned a non-2xx status.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.getDataCatalogUpdate
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request("GET", f"{_catalog_path(organization_id, catalog_id)}/update")
        return DataCatalogUpdate.model_validate(response.json())

    def apply_update(
        self,
        organization_id: str,
        catalog_id: str,
        resolutions: dict[str, DataCatalogResolution] | None = None,
    ) -> DataCatalog:
        """Apply an imported catalog's waiting update via POST .../data-catalogs/{catalog_id}/update.

        Every conflict needs a resolution, "source" or "local". Other changes
        take the source unless resolved "local", which keeps your entry,
        skips an addition, or keeps a removed key as your own. Admins and
        owners only. Mirrors js-sdk applyDataCatalogUpdate.

        Example:
            catalog = endpoint.data_catalogs.apply_update(
                organization_id, catalog_id, {"applicant.full_name": "local"}
            )

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The imported catalog to update.
            resolutions: By key, "source" or "local". Omit when nothing conflicts.

        Returns:
            The updated catalog and its entries.

        Raises:
            VerdocsAPIError: The API rejected the request, for example an unresolved conflict.
            VerdocsConnectionError: The request never reached the API.

        @sdkOperation dataCatalog.applyDataCatalogUpdate
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/update", json={"resolutions": resolutions or {}}
        )
        return DataCatalog.model_validate(response.json())


class AsyncDataCatalogs:
    """Data catalog calls for an async endpoint. Each method matches its DataCatalogs twin."""

    def __init__(self, endpoint: AsyncVerdocsEndpoint) -> None:
        self._endpoint = endpoint

    async def list(self, organization_id: str) -> list[DataCatalog]:
        """List an organization's data catalogs via GET /v2/organizations/{organization_id}/data-catalogs.

        Args:
            organization_id: The organization whose catalogs to list.

        Returns:
            The organization's catalogs, without their entries.

        @sdkOperation dataCatalog.getDataCatalogs
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", _catalog_path(organization_id))
        return [DataCatalog.model_validate(item) for item in response.json()]

    async def get(self, organization_id: str, catalog_id: str) -> DataCatalog:
        """Get one data catalog with its entries via GET .../data-catalogs/{catalog_id}.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to get.

        Returns:
            The catalog, its entries, and its newest marketplace submission.

        @sdkOperation dataCatalog.getDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", _catalog_path(organization_id, catalog_id))
        return DataCatalog.model_validate(response.json())

    async def create(self, organization_id: str, params: DataCatalogCreateParams) -> DataCatalog:
        """Create a data catalog via POST /v2/organizations/{organization_id}/data-catalogs.

        Args:
            organization_id: The organization to create the catalog in.
            params: The name and at most one of import_, entries, or from_catalog_id.

        Returns:
            The new catalog.

        @sdkOperation dataCatalog.createDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("POST", _catalog_path(organization_id), json=_write_body(params))
        return DataCatalog.model_validate(response.json())

    async def update(self, organization_id: str, catalog_id: str, params: DataCatalogUpdateParams) -> DataCatalog:
        """Rename a catalog, change its description, or share it via PATCH .../data-catalogs/{catalog_id}.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to change.
            params: The changes; unset fields are left alone.

        Returns:
            The updated catalog.

        @sdkOperation dataCatalog.updateDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "PATCH", _catalog_path(organization_id, catalog_id), json=_write_body(params)
        )
        return DataCatalog.model_validate(response.json())

    async def delete(self, organization_id: str, catalog_id: str) -> None:
        """Delete a data catalog via DELETE .../data-catalogs/{catalog_id}.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to delete.

        @sdkOperation dataCatalog.deleteDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        await self._endpoint._request("DELETE", _catalog_path(organization_id, catalog_id))

    async def save_entries(
        self, organization_id: str, catalog_id: str, entries: list[DataCatalogEntrySaveParams]
    ) -> list[DataCatalogEntry]:
        """Add or change catalog entries, matched by key, via POST .../data-catalogs/{catalog_id}/entries.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to save into.
            entries: Up to 500 entries. Each key may appear only once.

        Returns:
            The saved entries.

        @sdkOperation dataCatalog.saveDataCatalogEntries
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/entries", json=_entries_body(entries)
        )
        return [DataCatalogEntry.model_validate(item) for item in response.json()]

    async def update_entry(
        self, organization_id: str, catalog_id: str, key: str, params: DataCatalogEntryUpdateParams
    ) -> DataCatalogEntry:
        """Change a catalog entry, or approve a proposal, via PATCH .../data-catalogs/{catalog_id}/entries/{key}.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog the entry is in.
            key: The entry's data key, such as "applicant.full_name".
            params: The changes; unset fields are left alone.

        Returns:
            The updated entry.

        @sdkOperation dataCatalog.updateDataCatalogEntry
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "PATCH", _entry_path(organization_id, catalog_id, key), json=_write_body(params)
        )
        return DataCatalogEntry.model_validate(response.json())

    async def delete_entry(self, organization_id: str, catalog_id: str, key: str) -> None:
        """Remove an entry from a catalog via DELETE .../data-catalogs/{catalog_id}/entries/{key}.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog the entry is in.
            key: The entry's data key.

        @sdkOperation dataCatalog.deleteDataCatalogEntry
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        await self._endpoint._request("DELETE", _entry_path(organization_id, catalog_id, key))

    async def release_version(
        self, organization_id: str, catalog_id: str, notes: str | None = None
    ) -> DataCatalogVersion:
        """Release a frozen version of a catalog's live entries via POST .../data-catalogs/{catalog_id}/versions.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to release.
            notes: What changed in this version.

        Returns:
            The released version.

        @sdkOperation dataCatalog.releaseDataCatalogVersion
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/versions", json=_notes_body(notes)
        )
        return DataCatalogVersion.model_validate(response.json())

    async def submit(self, organization_id: str, catalog_id: str, notes: str | None = None) -> DataCatalogSubmission:
        """Ask Verdocs to list a catalog in the public marketplace via POST .../data-catalogs/{catalog_id}/submissions.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog to submit.
            notes: What reviewers should know about this catalog.

        Returns:
            The submission, in review.

        @sdkOperation dataCatalog.submitDataCatalog
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/submissions", json=_notes_body(notes)
        )
        return DataCatalogSubmission.model_validate(response.json())

    async def withdraw_submission(self, organization_id: str, catalog_id: str) -> DataCatalogSubmission:
        """Withdraw a marketplace submission still in review via DELETE .../data-catalogs/{catalog_id}/submission.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog whose submission to withdraw.

        Returns:
            The withdrawn submission.

        @sdkOperation dataCatalog.withdrawDataCatalogSubmission
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("DELETE", f"{_catalog_path(organization_id, catalog_id)}/submission")
        return DataCatalogSubmission.model_validate(response.json())

    async def list_versions(self, organization_id: str, catalog_id: str) -> list[DataCatalogVersion]:
        """List a catalog's released versions via GET .../data-catalogs/{catalog_id}/versions.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The catalog whose versions to list.

        Returns:
            The versions, newest first.

        @sdkOperation dataCatalog.getDataCatalogVersions
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_catalog_path(organization_id, catalog_id)}/versions")
        return [DataCatalogVersion.model_validate(item) for item in response.json()]

    async def list_marketplace(self, organization_id: str, q: str | None = None) -> list[DataCatalogListing]:
        """Find catalogs to import via GET /v2/organizations/{organization_id}/data-catalog-marketplace.

        Args:
            organization_id: The organization that would import.
            q: Text to search catalog names, descriptions, publishers, and keys for.

        Returns:
            The catalogs available to import.

        @sdkOperation dataCatalog.getDataCatalogMarketplace
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "GET", _marketplace_path(organization_id), params=_marketplace_query(q)
        )
        return [DataCatalogListing.model_validate(item) for item in response.json()]

    async def get_listing(self, organization_id: str, catalog_id: str) -> DataCatalogListingPreview:
        """Preview one marketplace catalog via GET .../data-catalog-marketplace/{catalog_id}.

        Args:
            organization_id: The organization that would import.
            catalog_id: The marketplace catalog's ID.

        Returns:
            The catalog and its keys.

        @sdkOperation dataCatalog.getDataCatalogListing
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_marketplace_path(organization_id)}/{catalog_id}")
        return DataCatalogListingPreview.model_validate(response.json())

    async def get_update(self, organization_id: str, catalog_id: str) -> DataCatalogUpdate:
        """Review what an imported catalog's waiting update would change via GET .../data-catalogs/{catalog_id}/update.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The imported catalog to check.

        Returns:
            The changes, empty when there's nothing to apply.

        @sdkOperation dataCatalog.getDataCatalogUpdate
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request("GET", f"{_catalog_path(organization_id, catalog_id)}/update")
        return DataCatalogUpdate.model_validate(response.json())

    async def apply_update(
        self,
        organization_id: str,
        catalog_id: str,
        resolutions: dict[str, DataCatalogResolution] | None = None,
    ) -> DataCatalog:
        """Apply an imported catalog's waiting update via POST .../data-catalogs/{catalog_id}/update.

        Args:
            organization_id: The organization that owns the catalog.
            catalog_id: The imported catalog to update.
            resolutions: By key, "source" or "local". Omit when nothing conflicts.

        Returns:
            The updated catalog and its entries.

        @sdkOperation dataCatalog.applyDataCatalogUpdate
        @sdkGroup DataCatalog
        @sdkPage Endpoints
        """
        response = await self._endpoint._request(
            "POST", f"{_catalog_path(organization_id, catalog_id)}/update", json={"resolutions": resolutions or {}}
        )
        return DataCatalog.model_validate(response.json())
