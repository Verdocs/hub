using Verdocs.Models;

namespace Verdocs.Resources;

/// <summary>
/// Data catalog calls, reached through the endpoint's DataCatalogs property. A data catalog
/// describes the keys template fields can be bound to with a data key and filled from an
/// envelope's prefill data. Members can read catalogs and propose entries; creating, changing,
/// releasing, and submitting catalogs takes an admin or owner.
/// </summary>
public sealed class DataCatalogs
{
    private readonly VerdocsEndpoint _endpoint;

    internal DataCatalogs(VerdocsEndpoint endpoint)
    {
        _endpoint = endpoint;
    }

    /// <summary>
    /// Lists an organization's data catalogs. Each one shows whether it's the default and
    /// whether an imported catalog has an update waiting.
    ///
    /// <example>
    /// <code>
    /// var catalogs = await endpoint.DataCatalogs.ListAsync(organizationId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The organization's catalogs, without their entries.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>dataCatalog.getDataCatalogs</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<IReadOnlyList<DataCatalog>> ListAsync(string organizationId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<IReadOnlyList<DataCatalog>>(HttpMethod.Get, CatalogPath(organizationId), null, cancellationToken);
    }

    /// <summary>
    /// Gets one data catalog with its entries. Members see live entries and their own
    /// proposals; admins see every proposal.
    ///
    /// <example>
    /// <code>
    /// var catalog = await endpoint.DataCatalogs.GetAsync(organizationId, catalogId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog to get.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The catalog with its entries and newest marketplace submission.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because no such catalog exists.</exception>
    /// <sdkOperation>dataCatalog.getDataCatalog</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalog> GetAsync(string organizationId, string catalogId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<DataCatalog>(HttpMethod.Get, CatalogPath(organizationId, catalogId), null, cancellationToken);
    }

    /// <summary>
    /// Creates a data catalog from scratch, from a JSON sample, JSON Schema, or CSV header row,
    /// from a list of entries, or as a copy of a marketplace catalog. The organization's first
    /// catalog becomes its default. Admins and owners only.
    ///
    /// <example>
    /// <code>
    /// var catalog = await endpoint.DataCatalogs.CreateAsync(organizationId, new CreateDataCatalogRequest
    /// {
    ///     Name = "Applicants",
    ///     Import = new DataCatalogImport
    ///     {
    ///         Format = "json_sample",
    ///         Content = new { applicant = new { full_name = "Jordan Rivera" } },
    ///     },
    /// });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="request">The catalog's name and where its entries come from.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The new catalog.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the import couldn't be parsed.</exception>
    /// <sdkOperation>dataCatalog.createDataCatalog</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalog> CreateAsync(string organizationId, CreateDataCatalogRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<DataCatalog>(HttpMethod.Post, CatalogPath(organizationId), request, cancellationToken);
    }

    /// <summary>
    /// Renames a data catalog, changes its description, or shares it with every organization
    /// below this one. To make a catalog the default, set
    /// <see cref="UpdateOrganizationRequest.DefaultDataCatalogId"/> instead. Admins and owners only.
    ///
    /// <example>
    /// <code>
    /// var catalog = await endpoint.DataCatalogs.UpdateAsync(organizationId, catalogId, new UpdateDataCatalogRequest { Sharing = "shared" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog to change.</param>
    /// <param name="request">The changes.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated catalog.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>dataCatalog.updateDataCatalog</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalog> UpdateAsync(string organizationId, string catalogId, UpdateDataCatalogRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<DataCatalog>(HttpMethod.Patch, CatalogPath(organizationId, catalogId), request, cancellationToken);
    }

    /// <summary>
    /// Deletes a data catalog. A catalog that templates use can't be deleted; that refusal lists
    /// the templates. Deleting the default leaves the organization without one until an admin
    /// picks another. Admins and owners only.
    ///
    /// <example>
    /// <code>
    /// await endpoint.DataCatalogs.DeleteAsync(organizationId, catalogId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog to delete.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task that completes when the catalog is deleted.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because templates still use the catalog.</exception>
    /// <sdkOperation>dataCatalog.deleteDataCatalog</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task DeleteAsync(string organizationId, string catalogId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendVoidAsync(HttpMethod.Delete, CatalogPath(organizationId, catalogId), null, cancellationToken);
    }

    /// <summary>
    /// Adds or changes entries in a data catalog, matched by key. Entries saved by an admin or
    /// owner go live, and approve a matching proposal. Entries saved by a member become proposals
    /// for an admin to approve, and can't change a live entry.
    ///
    /// <example>
    /// <code>
    /// var saved = await endpoint.DataCatalogs.SaveEntriesAsync(organizationId, catalogId,
    /// [
    ///     new SaveDataCatalogEntry { Key = "applicant.full_name", Label = "Applicant name" },
    /// ]);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog to add to.</param>
    /// <param name="entries">Up to 500 entries. Each key may appear only once.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The saved entries.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because a key is malformed.</exception>
    /// <sdkOperation>dataCatalog.saveDataCatalogEntries</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<IReadOnlyList<DataCatalogEntry>> SaveEntriesAsync(
        string organizationId,
        string catalogId,
        IReadOnlyList<SaveDataCatalogEntry> entries,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entries);
        return _endpoint.SendAsync<IReadOnlyList<DataCatalogEntry>>(
            HttpMethod.Post, CatalogPath(organizationId, catalogId) + "/entries", new { entries }, cancellationToken);
    }

    /// <summary>
    /// Changes a data catalog entry, or approves a member's proposal by setting its status to
    /// active. Admins and owners only.
    ///
    /// <example>
    /// <code>
    /// var entry = await endpoint.DataCatalogs.UpdateEntryAsync(organizationId, catalogId, "applicant.full_name",
    ///     new UpdateDataCatalogEntryRequest { Status = "active" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog the entry belongs to.</param>
    /// <param name="key">The entry's key.</param>
    /// <param name="request">The changes.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated entry.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because no such entry exists.</exception>
    /// <sdkOperation>dataCatalog.updateDataCatalogEntry</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalogEntry> UpdateEntryAsync(
        string organizationId,
        string catalogId,
        string key,
        UpdateDataCatalogEntryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<DataCatalogEntry>(HttpMethod.Patch, EntryPath(organizationId, catalogId, key), request, cancellationToken);
    }

    /// <summary>
    /// Removes an entry from a data catalog. Members can only withdraw their own proposals.
    /// Fields bound to the key keep it.
    ///
    /// <example>
    /// <code>
    /// await endpoint.DataCatalogs.DeleteEntryAsync(organizationId, catalogId, "applicant.full_name");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog the entry belongs to.</param>
    /// <param name="key">The entry's key.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task that completes when the entry is removed.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>dataCatalog.deleteDataCatalogEntry</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task DeleteEntryAsync(string organizationId, string catalogId, string key, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendVoidAsync(HttpMethod.Delete, EntryPath(organizationId, catalogId, key), null, cancellationToken);
    }

    /// <summary>
    /// Releases a frozen version of a catalog's live entries, so organizations it's shared with
    /// can import it or update to it. Proposals aren't included. Admins and owners only.
    ///
    /// <example>
    /// <code>
    /// var version = await endpoint.DataCatalogs.ReleaseVersionAsync(organizationId, catalogId, "Adds co-applicant keys.");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog to release.</param>
    /// <param name="notes">What changed in this version, or null.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The released version.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>dataCatalog.releaseDataCatalogVersion</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalogVersion> ReleaseVersionAsync(string organizationId, string catalogId, string? notes = null, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<DataCatalogVersion>(
            HttpMethod.Post, CatalogPath(organizationId, catalogId) + "/versions", NotesBody(notes), cancellationToken);
    }

    /// <summary>
    /// Asks Verdocs to list a catalog's newest released version in the public marketplace,
    /// where every organization can import it. Nothing goes public until Verdocs approves it,
    /// and later releases stay private until they're submitted and approved too.
    /// <see cref="GetAsync"/> shows the submission's status and any reason for a rejection.
    /// Admins and owners only.
    ///
    /// <example>
    /// <code>
    /// var submission = await endpoint.DataCatalogs.SubmitAsync(organizationId, catalogId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog to submit.</param>
    /// <param name="notes">What reviewers should know about this catalog, or null.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The submission, in review.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the catalog has no released version.</exception>
    /// <sdkOperation>dataCatalog.submitDataCatalog</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalogSubmission> SubmitAsync(string organizationId, string catalogId, string? notes = null, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<DataCatalogSubmission>(
            HttpMethod.Post, CatalogPath(organizationId, catalogId) + "/submissions", NotesBody(notes), cancellationToken);
    }

    /// <summary>
    /// Withdraws a catalog's public marketplace submission while it's still in review. Admins
    /// and owners only.
    ///
    /// <example>
    /// <code>
    /// var submission = await endpoint.DataCatalogs.WithdrawSubmissionAsync(organizationId, catalogId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog whose submission to withdraw.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The withdrawn submission.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because nothing is in review.</exception>
    /// <sdkOperation>dataCatalog.withdrawDataCatalogSubmission</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalogSubmission> WithdrawSubmissionAsync(string organizationId, string catalogId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<DataCatalogSubmission>(
            HttpMethod.Delete, CatalogPath(organizationId, catalogId) + "/submission", null, cancellationToken);
    }

    /// <summary>
    /// Lists a data catalog's released versions, newest first.
    ///
    /// <example>
    /// <code>
    /// var versions = await endpoint.DataCatalogs.ListVersionsAsync(organizationId, catalogId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The catalog whose versions to list.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The versions, newest first.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>dataCatalog.getDataCatalogVersions</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<IReadOnlyList<DataCatalogVersion>> ListVersionsAsync(string organizationId, string catalogId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<IReadOnlyList<DataCatalogVersion>>(
            HttpMethod.Get, CatalogPath(organizationId, catalogId) + "/versions", null, cancellationToken);
    }

    /// <summary>
    /// Finds catalogs this organization can import: those shared by any organization above it,
    /// once released, and those listed in the public marketplace.
    ///
    /// <example>
    /// <code>
    /// var listings = await endpoint.DataCatalogs.ListMarketplaceAsync(organizationId, "mortgage");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="q">Text to search catalog names, descriptions, publishers, and keys for, or null for every catalog.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The catalogs available to import.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>dataCatalog.getDataCatalogMarketplace</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<IReadOnlyList<DataCatalogListing>> ListMarketplaceAsync(string organizationId, string? q = null, CancellationToken cancellationToken = default)
    {
        var path = MarketplacePath(organizationId);
        if (!string.IsNullOrEmpty(q))
        {
            path += "?q=" + Uri.EscapeDataString(q);
        }

        return _endpoint.SendAsync<IReadOnlyList<DataCatalogListing>>(HttpMethod.Get, path, null, cancellationToken);
    }

    /// <summary>
    /// Previews one marketplace catalog with the keys of its newest released version, before
    /// importing it.
    ///
    /// <example>
    /// <code>
    /// var preview = await endpoint.DataCatalogs.GetListingAsync(organizationId, marketplaceCatalogId);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The marketplace catalog's ID.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The catalog and its keys.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the catalog isn't available to this organization.</exception>
    /// <sdkOperation>dataCatalog.getDataCatalogListing</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalogListingPreview> GetListingAsync(string organizationId, string catalogId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(catalogId);
        return _endpoint.SendAsync<DataCatalogListingPreview>(
            HttpMethod.Get, MarketplacePath(organizationId) + "/" + Uri.EscapeDataString(catalogId), null, cancellationToken);
    }

    /// <summary>
    /// For a catalog imported from the marketplace, what applying its source's newest version
    /// would change, key by key. Removed and conflicting keys list the templates that use them.
    ///
    /// <example>
    /// <code>
    /// var update = await endpoint.DataCatalogs.GetUpdateAsync(organizationId, catalogId);
    /// var conflicts = update.Changes.Where(change => change.Kind == "conflict");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The imported catalog.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The changes, empty when there's nothing to apply.</returns>
    /// <exception cref="VerdocsApiException">The call failed.</exception>
    /// <sdkOperation>dataCatalog.getDataCatalogUpdate</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalogUpdate> GetUpdateAsync(string organizationId, string catalogId, CancellationToken cancellationToken = default)
    {
        return _endpoint.SendAsync<DataCatalogUpdate>(HttpMethod.Get, CatalogPath(organizationId, catalogId) + "/update", null, cancellationToken);
    }

    /// <summary>
    /// Applies an imported catalog's waiting update. Every conflict needs a resolution, source
    /// or local. Other changes take the source unless resolved local, which keeps your entry,
    /// skips an addition, or keeps a removed key as your own. Admins and owners only.
    ///
    /// <example>
    /// <code>
    /// var catalog = await endpoint.DataCatalogs.ApplyUpdateAsync(organizationId, catalogId,
    ///     new Dictionary&lt;string, string&gt; { ["applicant.full_name"] = "local" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="organizationId">The organization's unique ID.</param>
    /// <param name="catalogId">The imported catalog.</param>
    /// <param name="resolutions">By key, "source" or "local". Null sends an empty set.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated catalog and its entries.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because a conflict has no resolution.</exception>
    /// <sdkOperation>dataCatalog.applyDataCatalogUpdate</sdkOperation>
    /// <sdkGroup>DataCatalog</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<DataCatalog> ApplyUpdateAsync(
        string organizationId,
        string catalogId,
        IReadOnlyDictionary<string, string>? resolutions = null,
        CancellationToken cancellationToken = default)
    {
        // Dictionary keys skip the snake_case policy, so data keys reach the wire untouched.
        return _endpoint.SendAsync<DataCatalog>(
            HttpMethod.Post,
            CatalogPath(organizationId, catalogId) + "/update",
            new { resolutions = resolutions ?? new Dictionary<string, string>() },
            cancellationToken);
    }

    private static string CatalogPath(string organizationId, string? catalogId = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId);
        var path = "/v2/organizations/" + Uri.EscapeDataString(organizationId) + "/data-catalogs";
        if (catalogId is null)
        {
            return path;
        }

        ArgumentException.ThrowIfNullOrEmpty(catalogId);
        return path + "/" + Uri.EscapeDataString(catalogId);
    }

    private static string EntryPath(string organizationId, string catalogId, string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(catalogId);
        ArgumentException.ThrowIfNullOrEmpty(key);
        return CatalogPath(organizationId, catalogId) + "/entries/" + Uri.EscapeDataString(key);
    }

    private static string MarketplacePath(string organizationId)
    {
        ArgumentException.ThrowIfNullOrEmpty(organizationId);
        return "/v2/organizations/" + Uri.EscapeDataString(organizationId) + "/data-catalog-marketplace";
    }

    // The js-sdk always sends {notes}, which drops the key when notes is undefined; an empty
    // object is the same request.
    private static Dictionary<string, string> NotesBody(string? notes)
    {
        return notes is null ? [] : new Dictionary<string, string> { ["notes"] = notes };
    }
}
