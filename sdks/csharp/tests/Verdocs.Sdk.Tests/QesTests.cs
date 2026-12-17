using System.Net;
using Verdocs.Helpers;
using Verdocs.Models;
using Verdocs.Resources;
using Xunit;

namespace Verdocs.Sdk.Tests;

/// <summary>QES signing calls, the fresh-link request, and the qes_result URL helpers.</summary>
public sealed class QesTests
{
    private const string TestBaseUrl = "https://api.test";

    private static (VerdocsEndpoint Endpoint, FakeHttpMessageHandler Handler) CreateEndpoint()
    {
        var handler = new FakeHttpMessageHandler();
        var endpoint = new VerdocsEndpoint(new VerdocsEndpointOptions { BaseUrl = TestBaseUrl }, new HttpClient(handler));
        return (endpoint, handler);
    }

    [Fact]
    public async Task QesCalls_SendExpectedRequests()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """{"signing_page_url": "https://eideasy.example/sign/1"}""");
        handler.Enqueue(HttpStatusCode.OK, """{"signing_page_url": "https://eideasy.example/sign/2"}""");
        handler.Enqueue(HttpStatusCode.OK, """{"qes_state": "in_progress"}""");
        handler.Enqueue(HttpStatusCode.OK, """{"qes_state": null}""");
        var ct = TestContext.Current.CancellationToken;

        var started = await endpoint.Recipients.StartQesSessionAsync(
            new StartQesSessionRequest { ReturnUrl = "https://example.com/sign" }, ct);
        await endpoint.Recipients.StartQesSessionAsync(cancellationToken: ct);
        var state = await endpoint.Recipients.GetQesStateAsync(ct);
        var none = await endpoint.Recipients.GetQesStateAsync(ct);

        Assert.Equal("https://eideasy.example/sign/1", started.SigningPageUrl);
        Assert.Equal(QesState.InProgress, state.QesState);
        Assert.Null(none.QesState);
        Assert.Equal(
            ["POST /v2/sign/qes/start", "POST /v2/sign/qes/start", "GET /v2/sign/qes/state", "GET /v2/sign/qes/state"],
            handler.Requests.Select(r => r.Method + " " + r.Uri!.PathAndQuery));
        Assert.Equal("""{"return_url":"https://example.com/sign"}""", handler.Requests[0].Body);
        Assert.Equal("{}", handler.Requests[1].Body);
    }

    [Fact]
    public async Task RequestFreshSigningLinkAsync_PostsToTheExpiredLink()
    {
        var (endpoint, handler) = CreateEndpoint();
        handler.Enqueue(HttpStatusCode.OK, """{"status": "OK"}""");
        handler.Enqueue(HttpStatusCode.TooManyRequests, """{"error": "rate_limited", "retry_after": 42}""");
        var ct = TestContext.Current.CancellationToken;

        await endpoint.Recipients.RequestFreshSigningLinkAsync("env-1", "Signer 1", "key-1", ct);
        var error = await Assert.ThrowsAsync<VerdocsApiException>(
            () => endpoint.Recipients.RequestFreshSigningLinkAsync("env-1", "Signer 1", "key-1", ct));

        Assert.Equal("POST", handler.Requests[0].Method.Method);
        Assert.Equal("/v2/sign/unauth/env-1/Signer%201/key-1/fresh-link", handler.Requests[0].Uri!.AbsolutePath);
        Assert.Equal(HttpStatusCode.TooManyRequests, error.StatusCode);
        Assert.Contains("retry_after", error.ResponseBody, StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => { _ = endpoint.Recipients.RequestFreshSigningLinkAsync("env-1", "Signer 1", "", ct); });
    }

    [Theory]
    [InlineData("https://example.com/sign?id=1&qes_result=fail", "https://example.com/sign?id=1")]
    [InlineData("https://example.com/sign?qes_result=signed", "https://example.com/sign")]
    [InlineData("https://example.com/sign?a=1&qes_result=x&b=2#top", "https://example.com/sign?a=1&b=2#top")]
    [InlineData("https://example.com/sign?id=1", "https://example.com/sign?id=1")]
    public void GetQesReturnUrl_DropsOnlyQesResult(string input, string expected)
    {
        Assert.Equal(expected, Recipients.GetQesReturnUrl(new Uri(input)).ToString());
    }

    [Fact]
    public void ConsumeQesResult_ReturnsKnownResultsAndTheCleanUrl()
    {
        Assert.Equal(QesResult.Signed, Recipients.ConsumeQesResult(new Uri("https://example.com/sign?id=1&qes_result=signed"), out var clean));
        Assert.Equal("https://example.com/sign?id=1", clean.ToString());

        // Unknown values are still removed so a reload doesn't see them again.
        Assert.Null(Recipients.ConsumeQesResult(new Uri("https://example.com/sign?qes_result=bogus"), out clean));
        Assert.Equal("https://example.com/sign", clean.ToString());

        var original = new Uri("https://example.com/sign?id=1");
        Assert.Null(Recipients.ConsumeQesResult(original, out clean));
        Assert.Same(original, clean);
        Assert.Throws<ArgumentException>(() => Recipients.GetQesReturnUrl(new Uri("/sign", UriKind.Relative)));
    }

    [Fact]
    public void IsQualifiedRecipient_ChecksTheSignatureLevel()
    {
        var recipient = new Recipient
        {
            EnvelopeId = "env-1",
            RoleName = "Signer",
            Email = "r@example.com",
            Status = RecipientStatus.Invited,
            Sequence = 1,
            FirstName = "R",
            LastName = "One",
            Type = RecipientType.Signer,
        };

        Assert.False(EnvelopePermissions.IsQualifiedRecipient(recipient));
        Assert.True(EnvelopePermissions.IsQualifiedRecipient(recipient with { SignatureLevel = RecipientSignatureLevel.Qualified }));
        Assert.False(EnvelopePermissions.IsQualifiedRecipient(null));
    }
}
