using System.Net.Http.Headers;
using Verdocs.Models;

namespace Verdocs.Resources;

/// <summary>
/// Brand calls, reached through the endpoint's Brands property. A brand is a white-label
/// profile (logos, colors, custom app and email domains) applied to envelopes sent under it.
/// Every call requires the caller to be an admin of the organization, and the organization ID
/// must be the caller's own.
/// </summary>
public sealed class Brands
{
    private readonly VerdocsEndpoint _endpoint;

    internal Brands(VerdocsEndpoint endpoint)
    {
        _endpoint = endpoint;
    }

    /// <summary>
    /// Gets the brands for an organization, oldest first.
    ///
    /// <example>
    /// <code>
    /// var brands = await endpoint.Brands.ListAsync("d2338742-f3a1-465b-8592-806587413cc1");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The organization's brands.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the caller is not an admin.</exception>
    /// <sdkOperation>brand.getBrands</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<IReadOnlyList<Brand>> ListAsync(string organizationId, CancellationToken cancellationToken = default)
    {
        return ListCoreAsync(BuildPath(organizationId), cancellationToken);
    }

    private async Task<IReadOnlyList<Brand>> ListCoreAsync(string pathAndQuery, CancellationToken cancellationToken)
    {
        return await _endpoint.SendAsync<List<Brand>>(HttpMethod.Get, pathAndQuery, null, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a brand.
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.CreateAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     new CreateBrandRequest { Key = "acme", Name = "Acme" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="request">Details for the new brand.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The new brand.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the key is already in use.</exception>
    /// <sdkOperation>brand.createBrand</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> CreateAsync(string organizationId, CreateBrandRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId);
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<Brand>(HttpMethod.Post, BuildPath(organizationId), request, cancellationToken);
    }

    /// <summary>
    /// Gets one brand by its ID.
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.GetAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The requested brand.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the brand was not found.</exception>
    /// <sdkOperation>brand.getBrand</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> GetAsync(string organizationId, string brandId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<Brand>(HttpMethod.Get, BuildPath(organizationId, brandId), null, cancellationToken);
    }

    /// <summary>
    /// Updates a brand. Only the fields set on the request are sent; fields omitted are left
    /// unchanged.
    ///
    /// <example>
    /// <code>
    /// var updated = await endpoint.Brands.UpdateAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234",
    ///     new UpdateBrandRequest { Name = "Acme Corp" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the brand was not found.</exception>
    /// <sdkOperation>brand.updateBrand</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> UpdateAsync(string organizationId, string brandId, UpdateBrandRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<Brand>(HttpMethod.Patch, BuildPath(organizationId, brandId), request, cancellationToken);
    }

    /// <summary>
    /// Uploads a new full-size logo for the brand, setting its full logo URL. The stream is
    /// read once and disposed with the request.
    ///
    /// <example>
    /// <code>
    /// await using var file = File.OpenRead("logo.png");
    /// var brand = await endpoint.Brands.UpdateLogoAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234",
    ///     file, "logo.png", "image/png");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="file">The image content.</param>
    /// <param name="fileName">File name to declare for the upload, for example "logo.png".</param>
    /// <param name="contentType">MIME type to declare for the upload, for example "image/png".</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the brand was not found.</exception>
    /// <sdkOperation>brand.updateBrandLogo</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> UpdateLogoAsync(
        string organizationId,
        string brandId,
        Stream file,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        return SendFileAsync(organizationId, brandId, "logo", file, fileName, contentType, cancellationToken);
    }

    /// <summary>
    /// Uploads a new thumbnail for the brand, setting its thumbnail URL. The stream is read
    /// once and disposed with the request.
    ///
    /// <example>
    /// <code>
    /// await using var file = File.OpenRead("thumbnail.png");
    /// var brand = await endpoint.Brands.UpdateThumbnailAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234",
    ///     file, "thumbnail.png", "image/png");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="file">The image content. A square image is recommended.</param>
    /// <param name="fileName">File name to declare for the upload, for example "thumbnail.png".</param>
    /// <param name="contentType">MIME type to declare for the upload, for example "image/png".</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the brand was not found.</exception>
    /// <sdkOperation>brand.updateBrandThumbnail</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> UpdateThumbnailAsync(
        string organizationId,
        string brandId,
        Stream file,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        return SendFileAsync(organizationId, brandId, "thumbnail", file, fileName, contentType, cancellationToken);
    }

    /// <summary>
    /// Deletes a brand. The organization's default brand cannot be deleted.
    ///
    /// <example>
    /// <code>
    /// await endpoint.Brands.DeleteAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task that completes when the brand is deleted.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the brand is the default.</exception>
    /// <sdkOperation>brand.deleteBrand</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task DeleteAsync(string organizationId, string brandId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendVoidAsync(HttpMethod.Delete, BuildPath(organizationId, brandId), null, cancellationToken);
    }

    /// <summary>
    /// Adds a custom app domain to a brand, so its signing links open on your own subdomain
    /// (like sign.acme.com instead of app.verdocs.com). After adding one, create a CNAME record
    /// that points the subdomain at custom.verdocs.com. We check for the record periodically,
    /// and the domain becomes active once it resolves and its certificate is issued.
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.AddAppDomainAsync(organizationId, brandId,
    ///     new AddBrandAppDomainRequest { Subdomain = "sign.acme.com" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="request">The subdomain to serve Verdocs from.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand with its app domain configuration.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the subdomain is invalid.</exception>
    /// <sdkOperation>brand.addBrandAppDomain</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> AddAppDomainAsync(
        string organizationId,
        string brandId,
        AddBrandAppDomainRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<Brand>(
            HttpMethod.Post, BuildPath(organizationId, brandId) + "/app-domain", request, cancellationToken);
    }

    /// <summary>
    /// Removes a brand's custom app domain. This takes effect immediately, so do it only when
    /// no active envelopes have invitations pointing at the custom domain, or when you plan to
    /// send recipients fresh links.
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.RemoveAppDomainAsync(organizationId, brandId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand with the app domain removed.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the brand was not found.</exception>
    /// <sdkOperation>brand.removeBrandAppDomain</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> RemoveAppDomainAsync(string organizationId, string brandId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<Brand>(
            HttpMethod.Delete, BuildPath(organizationId, brandId) + "/app-domain", null, cancellationToken);
    }

    /// <summary>
    /// Checks a brand's custom app domain registration right away instead of waiting for the
    /// periodic check.
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.VerifyAppDomainAsync(organizationId, brandId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand with its current verification status.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because no app domain is configured.</exception>
    /// <sdkOperation>brand.verifyBrandAppDomain</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> VerifyAppDomainAsync(string organizationId, string brandId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<Brand>(
            HttpMethod.Post, BuildPath(organizationId, brandId) + "/app-domain/verify", null, cancellationToken);
    }

    /// <summary>
    /// Adds a custom email domain to a brand. The response carries the DNS records to
    /// publish (DKIM tokens and status flags); verify them with
    /// <see cref="VerifyEmailDomainAsync"/> once published.
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.AddEmailDomainAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234",
    ///     new AddBrandEmailDomainRequest { Subdomain = "notify.acme.com", LocalPart = "notifications" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="request">The domain and sender address details.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand with its email domain configuration.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the domain is invalid.</exception>
    /// <sdkOperation>brand.addBrandEmailDomain</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> AddEmailDomainAsync(
        string organizationId,
        string brandId,
        AddBrandEmailDomainRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<Brand>(
            HttpMethod.Post, BuildPath(organizationId, brandId) + "/email-domain", request, cancellationToken);
    }

    /// <summary>
    /// Removes a brand's custom email domain. Branded email reverts to the Verdocs sender.
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.RemoveEmailDomainAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand with the email domain removed.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the brand was not found.</exception>
    /// <sdkOperation>brand.removeBrandEmailDomain</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> RemoveEmailDomainAsync(string organizationId, string brandId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<Brand>(
            HttpMethod.Delete, BuildPath(organizationId, brandId) + "/email-domain", null, cancellationToken);
    }

    /// <summary>
    /// Triggers verification of a brand's email domain DNS records (SPF, DKIM, DMARC).
    ///
    /// <example>
    /// <code>
    /// var brand = await endpoint.Brands.VerifyEmailDomainAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "b1f2e3d4-c5a6-478b-9012-345678901234");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="brandId">The brand's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated brand with its current verification status.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because no email domain is configured.</exception>
    /// <sdkOperation>brand.verifyBrandEmailDomain</sdkOperation>
    /// <sdkGroup>Brand</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Brand> VerifyEmailDomainAsync(string organizationId, string brandId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<Brand>(
            HttpMethod.Post, BuildPath(organizationId, brandId) + "/email-domain/verify", null, cancellationToken);
    }

    private Task<Brand> SendFileAsync(
        string organizationId,
        string brandId,
        string partName,
        Stream file,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentException.ThrowIfNullOrEmpty(fileName);
        ArgumentException.ThrowIfNullOrEmpty(contentType);

        // Names are pre-quoted because .NET only quotes multipart part names when it must,
        // while browsers (the API's usual traffic) always quote them. The server keys off the
        // part name: "logo" updates full_logo_url and "thumbnail" updates thumbnail_url.
        var content = new MultipartFormDataContent();
        var part = new StreamContent(file);
        part.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        content.Add(part, "\"" + partName + "\"", "\"" + fileName + "\"");

        return _endpoint.SendAsync<Brand>(HttpMethod.Patch, BuildPath(organizationId, brandId), content, cancellationToken);
    }

    private static string BuildPath(string organizationId)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId);
        return "/v2/organizations/" + Uri.EscapeDataString(organizationId) + "/brands";
    }

    private static string BuildPath(string organizationId, string brandId)
    {
        ArgumentException.ThrowIfNullOrEmpty(brandId);
        return BuildPath(organizationId) + "/" + Uri.EscapeDataString(brandId);
    }
}
