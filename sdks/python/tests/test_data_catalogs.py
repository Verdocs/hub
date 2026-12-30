"""data_catalogs resource: catalogs, entries, versions, submissions, marketplace, and updates, sync and async."""

from __future__ import annotations

from typing import Any

import pytest

from verdocs import (
    DataCatalog,
    DataCatalogCreateParams,
    DataCatalogEntry,
    DataCatalogEntrySaveParams,
    DataCatalogEntryUpdateParams,
    DataCatalogImport,
    DataCatalogListingPreview,
    DataCatalogUpdate,
    DataCatalogUpdateParams,
    NotFoundError,
)
from verdocs.resources.data_catalogs import AsyncDataCatalogs, DataCatalogs

CATALOGS_URL = "/v2/organizations/org-1234/data-catalogs"
CATALOG_URL = f"{CATALOGS_URL}/catalog-1"
MARKETPLACE_URL = "/v2/organizations/org-1234/data-catalog-marketplace"
CREATED = "2026-01-01T00:00:00.000Z"


def entry_payload(**overrides: Any) -> dict[str, Any]:
    payload: dict[str, Any] = {
        "id": "entry-1",
        "catalog_id": "catalog-1",
        "key": "applicant.full_name",
        "label": "Applicant name",
        "type": "text",
        "sensitive": False,
        "status": "active",
        "created_at": CREATED,
        "updated_at": CREATED,
    }
    payload.update(overrides)
    return payload


def catalog_payload(**overrides: Any) -> dict[str, Any]:
    payload: dict[str, Any] = {
        "id": "catalog-1",
        "organization_id": "org-1234",
        "name": "Lending",
        "description": None,
        "source": "local",
        "sharing": "private",
        "latest_version": 0,
        "created_at": CREATED,
        "updated_at": CREATED,
    }
    payload.update(overrides)
    return payload


def version_payload(**overrides: Any) -> dict[str, Any]:
    payload: dict[str, Any] = {
        "id": "version-1",
        "catalog_id": "catalog-1",
        "version": 1,
        "entries": [],
        "notes": None,
        "created_at": CREATED,
    }
    payload.update(overrides)
    return payload


def submission_payload(**overrides: Any) -> dict[str, Any]:
    payload: dict[str, Any] = {
        "id": "submission-1",
        "catalog_id": "catalog-1",
        "version": 1,
        "status": "pending",
        "created_at": CREATED,
        "updated_at": CREATED,
    }
    payload.update(overrides)
    return payload


def listing_payload(**overrides: Any) -> dict[str, Any]:
    payload: dict[str, Any] = {
        "id": "catalog-9",
        "name": "Mortgage basics",
        "listing": "verified",
        "publisher": {"id": "org-9", "name": "Verdocs", "logo_url": None},
        "version": 3,
        "key_count": 12,
        "imported": False,
    }
    payload.update(overrides)
    return payload


def test_list_and_get(endpoint, respx_mock, base_url):
    respx_mock.get(f"{base_url}{CATALOGS_URL}").respond(200, json=[catalog_payload(entry_count=3)])
    respx_mock.get(f"{base_url}{CATALOG_URL}").respond(200, json=catalog_payload(entries=[entry_payload()]))

    catalogs = DataCatalogs(endpoint).list("org-1234")
    catalog = DataCatalogs(endpoint).get("org-1234", "catalog-1")

    assert isinstance(catalogs[0], DataCatalog)
    assert catalogs[0].entry_count == 3
    assert isinstance(catalog.entries[0], DataCatalogEntry)
    assert catalog.entries[0].key == "applicant.full_name"


def test_create_sends_import_under_its_wire_name(endpoint, payloads, respx_mock, base_url):
    route = respx_mock.post(f"{base_url}{CATALOGS_URL}").respond(200, json=catalog_payload())

    DataCatalogs(endpoint).create(
        "org-1234",
        DataCatalogCreateParams(name="Lending", import_=DataCatalogImport(format="csv_header", content="key,label")),
    )

    # "import" is a Python keyword, so the model field is import_ but the wire key isn't.
    assert payloads.request_json(route) == {
        "name": "Lending",
        "import": {"format": "csv_header", "content": "key,label"},
    }


def test_update_keeps_an_explicit_null(endpoint, payloads, respx_mock, base_url):
    route = respx_mock.patch(f"{base_url}{CATALOG_URL}").respond(200, json=catalog_payload())

    DataCatalogs(endpoint).update("org-1234", "catalog-1", DataCatalogUpdateParams(description=None))

    assert payloads.request_json(route) == {"description": None}


def test_delete_returns_none(endpoint, respx_mock, base_url):
    route = respx_mock.delete(f"{base_url}{CATALOG_URL}").respond(204)

    assert DataCatalogs(endpoint).delete("org-1234", "catalog-1") is None
    assert route.called


def test_get_missing_catalog_raises_not_found(endpoint, respx_mock, base_url):
    respx_mock.get(f"{base_url}{CATALOG_URL}").respond(404, json={"error": "not found"})

    with pytest.raises(NotFoundError):
        DataCatalogs(endpoint).get("org-1234", "catalog-1")


def test_save_entries_wraps_them(endpoint, payloads, respx_mock, base_url):
    route = respx_mock.post(f"{base_url}{CATALOG_URL}/entries").respond(200, json=[entry_payload()])

    saved = DataCatalogs(endpoint).save_entries(
        "org-1234", "catalog-1", [DataCatalogEntrySaveParams(key="applicant.full_name", label="Applicant name")]
    )

    assert payloads.request_json(route) == {"entries": [{"key": "applicant.full_name", "label": "Applicant name"}]}
    assert saved[0].status == "active"


def test_entry_paths_encode_the_key(endpoint, payloads, respx_mock, base_url):
    patch = respx_mock.patch(f"{base_url}{CATALOG_URL}/entries/a%2Fb").respond(200, json=entry_payload(key="a/b"))
    delete = respx_mock.delete(f"{base_url}{CATALOG_URL}/entries/a%2Fb").respond(204)

    DataCatalogs(endpoint).update_entry("org-1234", "catalog-1", "a/b", DataCatalogEntryUpdateParams(status="active"))
    DataCatalogs(endpoint).delete_entry("org-1234", "catalog-1", "a/b")

    assert payloads.request_json(patch) == {"status": "active"}
    assert delete.called


def test_release_and_submit_send_notes_only_when_given(endpoint, payloads, respx_mock, base_url):
    versions = respx_mock.post(f"{base_url}{CATALOG_URL}/versions").respond(200, json=version_payload())
    submissions = respx_mock.post(f"{base_url}{CATALOG_URL}/submissions").respond(200, json=submission_payload())

    DataCatalogs(endpoint).release_version("org-1234", "catalog-1")
    assert payloads.request_json(versions) == {}
    DataCatalogs(endpoint).release_version("org-1234", "catalog-1", notes="First cut")
    assert payloads.request_json(versions) == {"notes": "First cut"}

    submission = DataCatalogs(endpoint).submit("org-1234", "catalog-1", notes="Please list it")
    assert payloads.request_json(submissions) == {"notes": "Please list it"}
    assert submission.status == "pending"


def test_withdraw_and_list_versions(endpoint, respx_mock, base_url):
    respx_mock.delete(f"{base_url}{CATALOG_URL}/submission").respond(200, json=submission_payload(status="withdrawn"))
    respx_mock.get(f"{base_url}{CATALOG_URL}/versions").respond(200, json=[version_payload(), version_payload()])

    assert DataCatalogs(endpoint).withdraw_submission("org-1234", "catalog-1").status == "withdrawn"
    assert len(DataCatalogs(endpoint).list_versions("org-1234", "catalog-1")) == 2


def test_marketplace_search_and_preview(endpoint, respx_mock, base_url):
    search = respx_mock.get(f"{base_url}{MARKETPLACE_URL}").respond(200, json=[listing_payload()])
    respx_mock.get(f"{base_url}{MARKETPLACE_URL}/catalog-9").respond(
        200, json=listing_payload(entries=[entry_payload(catalog_id="catalog-9")])
    )

    DataCatalogs(endpoint).list_marketplace("org-1234")
    assert search.calls.last.request.url.query == b""
    listings = DataCatalogs(endpoint).list_marketplace("org-1234", q="mortgage")
    assert search.calls.last.request.url.params["q"] == "mortgage"
    assert listings[0].publisher.name == "Verdocs"

    preview = DataCatalogs(endpoint).get_listing("org-1234", "catalog-9")
    assert isinstance(preview, DataCatalogListingPreview)
    assert preview.entries[0].catalog_id == "catalog-9"


def test_get_and_apply_update(endpoint, payloads, respx_mock, base_url):
    update = {"from_version": 1, "to_version": 2, "changes": [{"key": "loan.amount", "kind": "changed"}]}
    respx_mock.get(f"{base_url}{CATALOG_URL}/update").respond(200, json=update)
    apply = respx_mock.post(f"{base_url}{CATALOG_URL}/update").respond(200, json=catalog_payload(source_version=2))

    pending = DataCatalogs(endpoint).get_update("org-1234", "catalog-1")
    assert isinstance(pending, DataCatalogUpdate)
    assert pending.changes[0].kind == "changed"

    DataCatalogs(endpoint).apply_update("org-1234", "catalog-1")
    assert payloads.request_json(apply) == {"resolutions": {}}
    DataCatalogs(endpoint).apply_update("org-1234", "catalog-1", {"loan.amount": "local"})
    assert payloads.request_json(apply) == {"resolutions": {"loan.amount": "local"}}


def test_endpoint_exposes_data_catalogs(endpoint):
    assert isinstance(endpoint.data_catalogs, DataCatalogs)


async def test_async_catalog_calls(async_endpoint, payloads, respx_mock, base_url):
    respx_mock.get(f"{base_url}{CATALOGS_URL}").respond(200, json=[catalog_payload()])
    save = respx_mock.post(f"{base_url}{CATALOG_URL}/entries").respond(200, json=[entry_payload()])
    apply = respx_mock.post(f"{base_url}{CATALOG_URL}/update").respond(200, json=catalog_payload())

    catalogs = AsyncDataCatalogs(async_endpoint)
    assert isinstance(async_endpoint.data_catalogs, AsyncDataCatalogs)
    assert (await catalogs.list("org-1234"))[0].name == "Lending"
    await catalogs.save_entries("org-1234", "catalog-1", [DataCatalogEntrySaveParams(key="k", label="K")])
    await catalogs.apply_update("org-1234", "catalog-1", {"k": "source"})

    assert payloads.request_json(save) == {"entries": [{"key": "k", "label": "K"}]}
    assert payloads.request_json(apply) == {"resolutions": {"k": "source"}}
