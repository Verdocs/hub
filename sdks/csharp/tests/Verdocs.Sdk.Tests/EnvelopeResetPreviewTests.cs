using System.Net;
using System.Text.Json.Nodes;
using Verdocs.Helpers;
using Verdocs.Models;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>Envelope dry runs (previewEnvelope), resets, and the userCanResetEnvelope check.</summary>
public sealed class EnvelopeResetPreviewTests
{
    private const string TestBaseUrl = "https://api.test";

    private static (VerdocsEndpoint Endpoint, FakeHttpMessageHandler Handler) CreateEndpoint()
    {
        var handler = new FakeHttpMessageHandler();
        var endpoint = new VerdocsEndpoint(new VerdocsEndpointOptions { BaseUrl = TestBaseUrl }, new HttpClient(handler));
        return (endpoint, handler);
    }

    private static JsonObject BodyOf(CapturedRequest request) => Assert.IsType<JsonObject>(JsonNode.Parse(request.Body!));

    [Fact]
    public async Task PreviewAsync_PostsTheRequestAsADryRun()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """
            {"dry_run": true, "omitted_roles": [],
             "prefill_result": {"placements_filled": 1, "unused_keys": ["buyer.phone"], "missing_keys": [], "errors": [],
                                "format_problems": [], "hints": []},
             "fields": [{"name": "buyer", "role_name": "Buyer", "type": "textbox", "data_key": "buyer.name", "value": "Paige Turner"}]}
            """);

        var preview = await endpoint.Envelopes.PreviewAsync(new CreateEnvelopeRequest
        {
            TemplateId = "tpl-1",
            Recipients = [new CreateEnvelopeRecipient { RoleName = "Buyer", FirstName = "Paige", LastName = "Turner", Email = "paige@example.com" }],
            PrefillData = new Dictionary<string, object?> { ["buyer.name"] = "Paige Turner", ["buyer.phone"] = "555-0100" },
            PrefillOptions = new PrefillOptions { Strict = true },
        }, TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("POST /v2/envelopes", request.Method + " " + request.Uri!.PathAndQuery);
        var body = BodyOf(request);
        Assert.True((bool)body["dry_run"]!);
        Assert.Equal("tpl-1", (string?)body["template_id"]);
        Assert.Equal("Paige Turner", (string?)body["prefill_data"]!["buyer.name"]);
        Assert.True((bool)body["prefill_options"]!["strict"]!);

        Assert.True(preview.DryRun);
        Assert.Equal(["buyer.phone"], preview.PrefillResult!.UnusedKeys);
        Assert.Equal("Paige Turner", Assert.Single(preview.Fields).Value);
    }

    [Fact]
    public async Task ResetAsync_SendsTheResetAction()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, SamplePayloads.Envelope);
        handler.Enqueue(HttpStatusCode.OK, SamplePayloads.Envelope);
        var ct = TestContext.Current.CancellationToken;

        await endpoint.Envelopes.ResetAsync("env-1", cancellationToken: ct);
        await endpoint.Envelopes.ResetAsync("env-1", new DateTimeOffset(2027, 1, 15, 0, 0, 0, TimeSpan.Zero), ct);

        Assert.Equal("PUT /v2/envelopes/env-1", handler.Requests[0].Method + " " + handler.Requests[0].Uri!.PathAndQuery);
        Assert.Equal("""{"action":"reset"}""", handler.Requests[0].Body);
        var withExpiry = BodyOf(handler.Requests[1]);
        Assert.Equal("reset", (string?)withExpiry["action"]);
        Assert.Equal(new DateTimeOffset(2027, 1, 15, 0, 0, 0, TimeSpan.Zero), DateTimeOffset.Parse((string)withExpiry["expires_at"]!, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Throws<ArgumentException>(() => { _ = endpoint.Envelopes.ResetAsync("", cancellationToken: ct); });
    }

    private static Profile Owner => new()
    {
        Id = "owner-1",
        Email = "owner@example.com",
        OrganizationId = "org-1",
        FirstName = "O",
        LastName = "Wner",
        Permissions = [],
        Roles = [],
    };

    private static Envelope MakeEnvelope(string status, params Recipient[] recipients) => new()
    {
        Id = "env-1",
        Status = status,
        ProfileId = "owner-1",
        OrganizationId = "org-1",
        Name = "Lease",
        SenderName = "Sender",
        SenderEmail = "sender@example.com",
        Visibility = "private",
        Recipients = recipients,
    };

    private static Recipient MakeRecipient(string status = RecipientStatus.Invited, IReadOnlyDictionary<string, string?>? authStates = null) => new()
    {
        EnvelopeId = "env-1",
        RoleName = "Signer",
        Email = "r@example.com",
        Status = status,
        Sequence = 1,
        FirstName = "R",
        LastName = "One",
        Type = RecipientType.Signer,
        AuthMethodStates = authStates,
    };

    [Fact]
    public void UserCanResetEnvelope_AllowsSoftStopsForTheOwnerOnly()
    {
        Assert.True(EnvelopePermissions.UserCanResetEnvelope(Owner, MakeEnvelope(EnvelopeStatus.Expired)));
        Assert.True(EnvelopePermissions.UserCanResetEnvelope(Owner, MakeEnvelope(EnvelopeStatus.Pending, MakeRecipient(RecipientStatus.Failed))));
        Assert.True(EnvelopePermissions.UserCanResetEnvelope(Owner,
            MakeEnvelope(EnvelopeStatus.InProgress, MakeRecipient(authStates: new Dictionary<string, string?> { ["kba"] = "failed" }))));

        Assert.False(EnvelopePermissions.UserCanResetEnvelope(Owner, MakeEnvelope(EnvelopeStatus.Pending, MakeRecipient())));
        Assert.False(EnvelopePermissions.UserCanResetEnvelope(Owner, MakeEnvelope(EnvelopeStatus.Canceled, MakeRecipient(RecipientStatus.Failed))));
        Assert.False(EnvelopePermissions.UserCanResetEnvelope(Owner with { Id = "someone-else" }, MakeEnvelope(EnvelopeStatus.Expired)));
        Assert.False(EnvelopePermissions.UserCanResetEnvelope(null, MakeEnvelope(EnvelopeStatus.Expired)));
    }
}
