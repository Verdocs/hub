using System.Net;
using System.Text.Json.Nodes;
using Verdocs.Models;
using Verdocs.Resources;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>Template analyses, data contracts, feedback, document updates, and role arrangement.</summary>
public sealed class TemplateAdditionsTests
{
    private const string TestBaseUrl = "https://api.test";

    private const string AnalysisJson = """
        {"id": "an-1", "template_id": "tpl-1", "organization_id": "org-1", "profile_id": "profile-1",
         "status": "complete", "model": "claude", "effort": "medium", "pages_total": 1, "pages_done": 1,
         "result": {"pages": [{"document_id": "doc-1", "page": 1, "status": "complete", "signer": "Buyer",
                               "fields": [], "missing": ["buyer.signature"]}]},
         "usage": null, "error": null, "completed_at": "2026-11-12T15:01:00.000Z",
         "created_at": "2026-11-12T15:00:00.000Z", "updated_at": "2026-11-12T15:01:00.000Z"}
        """;

    private static (VerdocsEndpoint Endpoint, FakeHttpMessageHandler Handler) CreateEndpoint()
    {
        var handler = new FakeHttpMessageHandler();
        var endpoint = new VerdocsEndpoint(new VerdocsEndpointOptions { BaseUrl = TestBaseUrl }, new HttpClient(handler));
        return (endpoint, handler);
    }

    private static Role MakeRole(string name, int sequence, int order) => new()
    {
        TemplateId = "tpl-1",
        Name = name,
        Type = RecipientType.Signer,
        Sequence = sequence,
        Order = order,
    };

    private static IEnumerable<string> Places(IEnumerable<Role> roles) =>
        roles.Select(role => $"{role.Name}:{role.Sequence}.{role.Order}");

    [Fact]
    public async Task AnalysisCalls_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, AnalysisJson.Replace("\"complete\", \"model\"", "\"queued\", \"model\"", StringComparison.Ordinal));
        handler.Enqueue(HttpStatusCode.OK, "[" + AnalysisJson + "]");
        handler.Enqueue(HttpStatusCode.OK, AnalysisJson);
        var ct = TestContext.Current.CancellationToken;

        var queued = await endpoint.Templates.CreateAnalysisAsync("tpl-1", ct);
        var list = await endpoint.Templates.ListAnalysesAsync("tpl-1", ct);
        var analysis = await endpoint.Templates.GetAnalysisAsync("tpl-1", "an-1", ct);

        Assert.Equal(TemplateAnalysisStatus.Queued, queued.Status);
        Assert.Single(list);
        var page = Assert.Single(analysis.Result!.Pages);
        Assert.Equal("Buyer", page.Signer);
        Assert.Equal(
            ["POST /v2/templates/tpl-1/analyses", "GET /v2/templates/tpl-1/analyses", "GET /v2/templates/tpl-1/analyses/an-1"],
            handler.Requests.Select(r => r.Method + " " + r.Uri!.PathAndQuery));
        Assert.Throws<ArgumentException>(() => { _ = endpoint.Templates.GetAnalysisAsync("tpl-1", "", ct); });
        Assert.Throws<ArgumentException>(() => { _ = endpoint.Templates.CreateAnalysisAsync("", ct); });
    }

    [Fact]
    public async Task DataContractAndFeedback_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """
            {"template_id": "tpl-1", "contract_hash": "abc123",
             "keys": [{"key": "buyer.name", "type": "text", "placements": 2, "needed": true, "options": null, "in_catalog": true}],
             "json_schema": {"type": "object", "properties": {"buyer.name": {"type": "string"}}}}
            """);
        handler.Enqueue(HttpStatusCode.OK, """{"status": "OK"}""");
        var ct = TestContext.Current.CancellationToken;

        var contract = await endpoint.Templates.GetDataContractAsync("tpl-1", ct);
        await endpoint.Templates.SendFeedbackAsync("tpl-1", new TemplateFeedbackRequest { Comments = "Missed a date", Page = 2 }, ct);

        Assert.Equal("abc123", contract.ContractHash);
        Assert.Equal(2, Assert.Single(contract.Keys).Placements);
        Assert.Equal("object", contract.JsonSchema.GetProperty("type").GetString());
        Assert.Equal("GET /v2/templates/tpl-1/data-contract", handler.Requests[0].Method + " " + handler.Requests[0].Uri!.PathAndQuery);
        Assert.Equal("POST /v2/templates/tpl-1/feedback", handler.Requests[1].Method + " " + handler.Requests[1].Uri!.PathAndQuery);
        Assert.Equal("""{"comments":"Missed a date","page":2}""", handler.Requests[1].Body);
    }

    [Fact]
    public async Task TemplateDocumentUpdateAsync_PatchesTheDocument()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, SamplePayloads.TemplateDetail);
        var ct = TestContext.Current.CancellationToken;

        await endpoint.TemplateDocuments.UpdateAsync("doc-1", new UpdateTemplateDocumentRequest { Name = "Addendum", Order = 1 }, ct);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("PATCH /v2/template-documents/doc-1", request.Method + " " + request.Uri!.PathAndQuery);
        Assert.Equal("""{"name":"Addendum","order":1}""", request.Body);
        Assert.Throws<ArgumentNullException>(() => { _ = endpoint.TemplateDocuments.UpdateAsync("doc-1", null!, ct); });
    }

    [Fact]
    public async Task ArrangeAsync_PatchesThePositions()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """
            [{"template_id": "tpl-1", "name": "Seller", "type": "signer", "sequence": 1, "order": 1},
             {"template_id": "tpl-1", "name": "Buyer", "type": "signer", "sequence": 2, "order": 1}]
            """);

        var roles = await endpoint.TemplateRoles.ArrangeAsync("tpl-1", [new RolePosition { Name = "Seller", Sequence = 1 }],
            TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("PATCH /v2/roles/tpl-1", request.Method + " " + request.Uri!.PathAndQuery);
        Assert.Equal("""{"roles":[{"name":"Seller","sequence":1}]}""", request.Body);
        Assert.Equal(["Seller:1.1", "Buyer:2.1"], Places(roles));
    }

    [Fact]
    public void Renumber_ClosesSkippedSteps()
    {
        var roles = TemplateRoles.Renumber([MakeRole("Recipient", 1, 1), MakeRole("Recipient 2", 1, 2), MakeRole("Seller", 3, 1)]);
        Assert.Equal(["Recipient:1.1", "Recipient 2:1.2", "Seller:2.1"], Places(roles));
    }

    [Fact]
    public void Renumber_GivesAContestedSpotToTheRolesInFirst()
    {
        var roles = TemplateRoles.Renumber([MakeRole("A", 1, 1), MakeRole("B", 1, 2), MakeRole("C", 1, 1)], ["C"]);
        Assert.Equal(["C:1.1", "A:1.2", "B:1.3"], Places(roles));
    }

    [Fact]
    public void Renumber_LeavesItsInputAlone()
    {
        IReadOnlyList<Role> input = [MakeRole("A", 2, 4)];
        Assert.Equal(["A:1.1"], Places(TemplateRoles.Renumber(input)));
        Assert.Equal(["A:2.4"], Places(input));
    }
}
