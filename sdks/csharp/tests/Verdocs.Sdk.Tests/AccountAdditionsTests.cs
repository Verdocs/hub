using System.Net;
using System.Text.Json.Nodes;
using Verdocs.Models;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>Brand app domains, member MFA resets, user preferences, and ending the current session.</summary>
public sealed class AccountAdditionsTests
{
    private const string TestBaseUrl = "https://api.test";

    private static (VerdocsEndpoint Endpoint, FakeHttpMessageHandler Handler) CreateEndpoint()
    {
        var handler = new FakeHttpMessageHandler();
        var endpoint = new VerdocsEndpoint(new VerdocsEndpointOptions { BaseUrl = TestBaseUrl }, new HttpClient(handler));
        return (endpoint, handler);
    }

    [Fact]
    public async Task AppDomainCalls_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, SamplePayloads.Brand);
        handler.Enqueue(HttpStatusCode.OK, SamplePayloads.Brand);
        handler.Enqueue(HttpStatusCode.OK, SamplePayloads.Brand);
        var ct = TestContext.Current.CancellationToken;

        await endpoint.Brands.AddAppDomainAsync("org-1", "brand-1", new AddBrandAppDomainRequest { Subdomain = "sign.acme.com" }, ct);
        await endpoint.Brands.VerifyAppDomainAsync("org-1", "brand-1", ct);
        await endpoint.Brands.RemoveAppDomainAsync("org-1", "brand-1", ct);

        Assert.Equal(
            [
                "POST /v2/organizations/org-1/brands/brand-1/app-domain",
                "POST /v2/organizations/org-1/brands/brand-1/app-domain/verify",
                "DELETE /v2/organizations/org-1/brands/brand-1/app-domain",
            ],
            handler.Requests.Select(r => r.Method + " " + r.Uri!.PathAndQuery));
        Assert.Equal("""{"subdomain":"sign.acme.com"}""", handler.Requests[0].Body);
        Assert.Throws<ArgumentNullException>(() => { _ = endpoint.Brands.AddAppDomainAsync("org-1", "brand-1", null!, ct); });
    }

    [Fact]
    public async Task ResetMfaAsync_SendsTheResetAction()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, SamplePayloads.Profile);
        var ct = TestContext.Current.CancellationToken;

        await endpoint.Members.ResetMfaAsync("profile-1", ct);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("PUT /v2/organization-members/profile-1", request.Method + " " + request.Uri!.PathAndQuery);
        Assert.Equal("""{"action":"reset_mfa"}""", request.Body);
        Assert.Throws<ArgumentException>(() => { _ = endpoint.Members.ResetMfaAsync("", ct); });
    }

    [Fact]
    public async Task UpdateMyPreferencesAsync_SendsKnownAndOtherKeys()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """{"template_builder": "builder", "high_contrast": true, "recent_tab": "fields"}""");
        var ct = TestContext.Current.CancellationToken;

        var preferences = await endpoint.Users.UpdateMyPreferencesAsync(new UpdateUserPreferencesRequest
        {
            HighContrast = true,
            Other = new Dictionary<string, object?> { ["recent_tab"] = "fields", ["old_key"] = null },
        }, ct);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("PATCH /v2/users/me/preferences", request.Method + " " + request.Uri!.PathAndQuery);
        var body = Assert.IsType<JsonObject>(JsonNode.Parse(request.Body!));
        Assert.True((bool)body["high_contrast"]!);
        Assert.False(body.ContainsKey("template_builder"));
        Assert.Equal("fields", (string?)body["recent_tab"]);

        // A null removes the key on the server, so it has to reach the wire as null.
        Assert.True(body.ContainsKey("old_key"));
        Assert.Null(body["old_key"]);

        Assert.Equal("builder", preferences.TemplateBuilder);
        Assert.Equal("fields", preferences.AdditionalData!["recent_tab"].GetString());
    }

    [Fact]
    public async Task EndCurrentSessionAsync_DeletesTheCurrentSession()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """{"ended": true}""");

        var result = await endpoint.Sessions.EndCurrentSessionAsync(TestContext.Current.CancellationToken);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("DELETE /v2/users/sessions/current", request.Method + " " + request.Uri!.PathAndQuery);
        Assert.True(result.Ended);
    }
}
