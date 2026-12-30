using System.Net;
using System.Text.Json.Nodes;
using Verdocs.Models;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>Request shapes and response handling for the DataCatalogs resource.</summary>
public sealed class DataCatalogsTests
{
    private const string TestBaseUrl = "https://api.test";

    private const string EntryJson = """
        {"id": "e-1", "catalog_id": "cat-1", "key": "policy.number", "label": "Policy number", "type": "text",
         "description": null, "example": "HO-1234", "options": null, "sensitive": false, "status": "active",
         "proposed_by": null, "source_entry": null,
         "created_at": "2026-11-12T15:00:00.000Z", "updated_at": "2026-11-12T15:00:00.000Z"}
        """;

    private const string CatalogJson = """
        {"id": "cat-1", "organization_id": "org-1", "name": "Insurance", "description": null, "source": "local",
         "source_catalog_id": null, "source_version": null, "sharing": "private", "latest_version": 2,
         "public_version": null, "submission": null, "is_default": true, "update_available": false,
         "has_unreleased_changes": true, "entry_count": 1,
         "created_at": "2026-11-12T15:00:00.000Z", "updated_at": "2026-11-12T15:00:00.000Z"}
        """;

    private const string VersionJson = """
        {"id": "v-2", "catalog_id": "cat-1", "version": 2, "entries": [{"key": "policy.number", "label": "Policy number", "type": "text"}],
         "notes": "Adds policy number", "released_by": "profile-1", "created_at": "2026-11-12T15:00:00.000Z"}
        """;

    private const string SubmissionJson = """
        {"id": "s-1", "catalog_id": "cat-1", "version": 2, "status": "submitted", "notes": "Please list it",
         "submitted_by": "profile-1", "reviewed_at": null, "review_notes": null,
         "created_at": "2026-11-12T15:00:00.000Z", "updated_at": "2026-11-12T15:00:00.000Z"}
        """;

    private static (VerdocsEndpoint Endpoint, FakeHttpMessageHandler Handler) CreateEndpoint()
    {
        var handler = new FakeHttpMessageHandler();
        var endpoint = new VerdocsEndpoint(new VerdocsEndpointOptions { BaseUrl = TestBaseUrl }, new HttpClient(handler));
        return (endpoint, handler);
    }

    private static JsonObject BodyOf(CapturedRequest request) => Assert.IsType<JsonObject>(JsonNode.Parse(request.Body!));

    [Fact]
    public async Task CatalogCalls_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        var ct = TestContext.Current.CancellationToken;
        handler.Enqueue(HttpStatusCode.OK, "[" + CatalogJson + "]");
        handler.Enqueue(HttpStatusCode.OK, CatalogJson.Replace("\"entry_count\": 1,", "\"entry_count\": 1, \"entries\": [" + EntryJson + "],", StringComparison.Ordinal));
        handler.Enqueue(HttpStatusCode.OK, CatalogJson);
        handler.Enqueue(HttpStatusCode.OK, CatalogJson);
        handler.Enqueue(HttpStatusCode.OK, "{\"status\": \"OK\"}");

        var list = await endpoint.DataCatalogs.ListAsync("org 1", ct);
        var detail = await endpoint.DataCatalogs.GetAsync("org 1", "cat-1", ct);
        await endpoint.DataCatalogs.CreateAsync("org 1", new CreateDataCatalogRequest
        {
            Name = "Insurance",
            Import = new DataCatalogImport { Format = "csv", Content = "key,label\npolicy.number,Policy number" },
        }, ct);
        await endpoint.DataCatalogs.UpdateAsync("org 1", "cat-1", new UpdateDataCatalogRequest { Name = "Home insurance" }, ct);
        await endpoint.DataCatalogs.DeleteAsync("org 1", "cat-1", ct);

        Assert.True(Assert.Single(list).IsDefault);
        Assert.Equal("policy.number", Assert.Single(detail.Entries!).Key);

        Assert.Equal(
            [
                "GET /v2/organizations/org%201/data-catalogs",
                "GET /v2/organizations/org%201/data-catalogs/cat-1",
                "POST /v2/organizations/org%201/data-catalogs",
                "PATCH /v2/organizations/org%201/data-catalogs/cat-1",
                "DELETE /v2/organizations/org%201/data-catalogs/cat-1",
            ],
            handler.Requests.Select(r => r.Method + " " + r.Uri!.PathAndQuery));

        var created = BodyOf(handler.Requests[2]);
        Assert.Equal("Insurance", (string?)created["name"]);
        Assert.Equal("csv", (string?)created["import"]!["format"]);
        Assert.False(created.ContainsKey("description"));
        Assert.Equal("Home insurance", (string?)BodyOf(handler.Requests[3])["name"]);
    }

    [Fact]
    public async Task EntryCalls_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        var ct = TestContext.Current.CancellationToken;
        handler.Enqueue(HttpStatusCode.OK, "[" + EntryJson + "]");
        handler.Enqueue(HttpStatusCode.OK, EntryJson);
        handler.Enqueue(HttpStatusCode.OK, "{\"status\": \"OK\"}");

        var saved = await endpoint.DataCatalogs.SaveEntriesAsync("org-1", "cat-1",
            [new SaveDataCatalogEntry { Key = "policy.number", Label = "Policy number", Type = DataKeyType.Text }], ct);
        await endpoint.DataCatalogs.UpdateEntryAsync("org-1", "cat-1", "policy.number",
            new UpdateDataCatalogEntryRequest { Status = "deprecated" }, ct);
        await endpoint.DataCatalogs.DeleteEntryAsync("org-1", "cat-1", "policy/number", ct);

        Assert.Single(saved);
        Assert.Equal("POST", handler.Requests[0].Method.Method);
        Assert.Equal("/v2/organizations/org-1/data-catalogs/cat-1/entries", handler.Requests[0].Uri!.PathAndQuery);
        var entry = Assert.IsType<JsonObject>(Assert.Single(BodyOf(handler.Requests[0])["entries"]!.AsArray()));
        Assert.Equal("policy.number", (string?)entry["key"]);
        Assert.False(entry.ContainsKey("sensitive"));

        Assert.Equal("PATCH", handler.Requests[1].Method.Method);
        Assert.Equal("/v2/organizations/org-1/data-catalogs/cat-1/entries/policy.number", handler.Requests[1].Uri!.PathAndQuery);
        Assert.Equal("""{"status":"deprecated"}""", handler.Requests[1].Body);

        Assert.Equal("DELETE", handler.Requests[2].Method.Method);
        Assert.Equal("/v2/organizations/org-1/data-catalogs/cat-1/entries/policy%2Fnumber", handler.Requests[2].Uri!.OriginalString[TestBaseUrl.Length..]);
    }

    [Fact]
    public async Task VersionAndMarketplaceCalls_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        var ct = TestContext.Current.CancellationToken;
        handler.Enqueue(HttpStatusCode.OK, VersionJson);
        handler.Enqueue(HttpStatusCode.OK, VersionJson);
        handler.Enqueue(HttpStatusCode.OK, SubmissionJson);
        handler.Enqueue(HttpStatusCode.OK, SubmissionJson.Replace("submitted", "withdrawn", StringComparison.Ordinal));
        handler.Enqueue(HttpStatusCode.OK, "[" + VersionJson + "]");
        handler.Enqueue(HttpStatusCode.OK, """
            [{"id": "cat-9", "name": "Real estate", "description": null, "listing": "official",
              "publisher": {"id": "org-9", "name": "Verdocs"}, "version": 3, "released_at": "2026-11-12T15:00:00.000Z",
              "key_count": 12, "imported": false}]
            """);
        handler.Enqueue(HttpStatusCode.OK, "[]");

        var version = await endpoint.DataCatalogs.ReleaseVersionAsync("org-1", "cat-1", "Adds policy number", ct);
        await endpoint.DataCatalogs.ReleaseVersionAsync("org-1", "cat-1", null, ct);
        var submission = await endpoint.DataCatalogs.SubmitAsync("org-1", "cat-1", "Please list it", ct);
        await endpoint.DataCatalogs.WithdrawSubmissionAsync("org-1", "cat-1", ct);
        var versions = await endpoint.DataCatalogs.ListVersionsAsync("org-1", "cat-1", ct);
        var listings = await endpoint.DataCatalogs.ListMarketplaceAsync("org-1", "real estate", ct);
        await endpoint.DataCatalogs.ListMarketplaceAsync("org-1", null, ct);

        Assert.Equal(2, version.Version);
        Assert.Equal(DataCatalogSubmissionStatus.Submitted, submission.Status);
        Assert.Single(versions);
        Assert.Equal("Verdocs", Assert.Single(listings).Publisher.Name);
        Assert.Equal(
            [
                "POST /v2/organizations/org-1/data-catalogs/cat-1/versions",
                "POST /v2/organizations/org-1/data-catalogs/cat-1/versions",
                "POST /v2/organizations/org-1/data-catalogs/cat-1/submissions",
                "DELETE /v2/organizations/org-1/data-catalogs/cat-1/submission",
                "GET /v2/organizations/org-1/data-catalogs/cat-1/versions",
                "GET /v2/organizations/org-1/data-catalog-marketplace?q=real%20estate",
                "GET /v2/organizations/org-1/data-catalog-marketplace",
            ],
            handler.Requests.Select(r => r.Method + " " + r.Uri!.PathAndQuery));
        Assert.Equal("""{"notes":"Adds policy number"}""", handler.Requests[0].Body);
        Assert.Equal("{}", handler.Requests[1].Body);
        Assert.Equal("""{"notes":"Please list it"}""", handler.Requests[2].Body);
    }

    [Fact]
    public async Task UpdateCalls_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        var ct = TestContext.Current.CancellationToken;
        handler.Enqueue(HttpStatusCode.OK, """
            {"id": "cat-9", "name": "Real estate", "description": null, "listing": "official",
             "publisher": {"id": "org-9", "name": "Verdocs"}, "version": 3, "released_at": null,
             "key_count": 1, "imported": true, "entries": [{"key": "buyer.name", "label": "Buyer name", "type": "text"}]}
            """);
        handler.Enqueue(HttpStatusCode.OK, """
            {"from_version": 2, "to_version": 3, "changes": [{"key": "buyer.name", "kind": "changed",
              "local": {"key": "buyer.name", "label": "Buyer", "type": "text"},
              "source": {"key": "buyer.name", "label": "Buyer name", "type": "text"},
              "templates": [{"id": "tpl-1", "name": "Purchase agreement"}]}]}
            """);
        handler.Enqueue(HttpStatusCode.OK, CatalogJson);
        handler.Enqueue(HttpStatusCode.OK, CatalogJson);

        var listing = await endpoint.DataCatalogs.GetListingAsync("org-1", "cat-9", ct);
        var update = await endpoint.DataCatalogs.GetUpdateAsync("org-1", "cat-1", ct);
        await endpoint.DataCatalogs.ApplyUpdateAsync("org-1", "cat-1", new Dictionary<string, string> { ["buyer.name"] = "source" }, ct);
        await endpoint.DataCatalogs.ApplyUpdateAsync("org-1", "cat-1", null, ct);

        Assert.True(listing.Imported);
        Assert.Equal("Buyer name", Assert.Single(listing.Entries!).Label);
        var change = Assert.Single(update.Changes);
        Assert.Equal("Purchase agreement", Assert.Single(change.Templates!).Name);
        Assert.Equal(
            [
                "GET /v2/organizations/org-1/data-catalog-marketplace/cat-9",
                "GET /v2/organizations/org-1/data-catalogs/cat-1/update",
                "POST /v2/organizations/org-1/data-catalogs/cat-1/update",
                "POST /v2/organizations/org-1/data-catalogs/cat-1/update",
            ],
            handler.Requests.Select(r => r.Method + " " + r.Uri!.PathAndQuery));
        Assert.Equal("""{"resolutions":{"buyer.name":"source"}}""", handler.Requests[2].Body);
        Assert.Equal("""{"resolutions":{}}""", handler.Requests[3].Body);
    }

    [Fact]
    public void UsageErrors_ThrowSynchronously()
    {
        var (endpoint, _) = CreateEndpoint();
        var ct = TestContext.Current.CancellationToken;
        Assert.Throws<ArgumentException>(() => { _ = endpoint.DataCatalogs.ListAsync("", ct); });
        Assert.Throws<ArgumentException>(() => { _ = endpoint.DataCatalogs.GetAsync("org-1", "", ct); });
        Assert.Throws<ArgumentNullException>(() => { _ = endpoint.DataCatalogs.CreateAsync("org-1", null!, ct); });
        Assert.Throws<ArgumentException>(() => { _ = endpoint.DataCatalogs.DeleteEntryAsync("org-1", "cat-1", "", ct); });
    }
}
