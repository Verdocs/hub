using Verdocs.Models;

namespace Verdocs.Resources;

/// <summary>
/// Template role calls, reached through the endpoint's TemplateRoles property. A role is a
/// placeholder participant ("Tenant 1") that becomes a named recipient when an envelope is
/// created from the template. Roles have no separate ID; they are addressed by name, which
/// these calls URL-encode into the request path. Roles are always enumerated under their
/// template, so there are no list or get calls here; use <see cref="Templates.GetAsync"/>.
/// </summary>
public sealed class TemplateRoles
{
    private readonly VerdocsEndpoint _endpoint;

    internal TemplateRoles(VerdocsEndpoint endpoint)
    {
        _endpoint = endpoint;
    }

    /// <summary>
    /// Adds a role to a template.
    ///
    /// <example>
    /// <code>
    /// var role = await endpoint.TemplateRoles.CreateAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     new CreateRoleRequest { Name = "Recipient 1", Type = RecipientType.Signer });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="templateId">The template to add the role to.</param>
    /// <param name="request">The role to create.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The new role.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the role name is already in use.</exception>
    /// <sdkOperation>role.createTemplateRole</sdkOperation>
    /// <sdkGroup>Role</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Role> CreateAsync(string templateId, CreateRoleRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<Role>(
            HttpMethod.Post, "/v2/roles/" + Uri.EscapeDataString(templateId), request, cancellationToken);
    }

    /// <summary>
    /// Updates a role. Unset request properties leave the stored values unchanged.
    ///
    /// <example>
    /// <code>
    /// var role = await endpoint.TemplateRoles.UpdateAsync(
    ///     "d2338742-f3a1-465b-8592-806587413cc1",
    ///     "Recipient 1",
    ///     new UpdateRoleRequest { Email = "recipient1@example.com" });
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="templateId">The template the role belongs to.</param>
    /// <param name="roleName">The role's current name.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The updated role.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because a new name is already in use.</exception>
    /// <sdkOperation>role.updateTemplateRole</sdkOperation>
    /// <sdkGroup>Role</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<Role> UpdateAsync(string templateId, string roleName, UpdateRoleRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        ArgumentException.ThrowIfNullOrEmpty(roleName);
        ArgumentNullException.ThrowIfNull(request);
        return _endpoint.SendAsync<Role>(
            HttpMethod.Patch,
            "/v2/roles/" + Uri.EscapeDataString(templateId) + "/" + Uri.EscapeDataString(roleName),
            request,
            cancellationToken);
    }

    /// <summary>
    /// Deletes a role.
    ///
    /// <example>
    /// <code>
    /// await endpoint.TemplateRoles.DeleteAsync("d2338742-f3a1-465b-8592-806587413cc1", "Recipient 1");
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="templateId">The template the role belongs to.</param>
    /// <param name="roleName">The role's name.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A task that completes when the role has been deleted.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because the role was not found.</exception>
    /// <sdkOperation>role.deleteTemplateRole</sdkOperation>
    /// <sdkGroup>Role</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task DeleteAsync(string templateId, string roleName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        ArgumentException.ThrowIfNullOrEmpty(roleName);
        return _endpoint.SendVoidAsync(
            HttpMethod.Delete,
            "/v2/roles/" + Uri.EscapeDataString(templateId) + "/" + Uri.EscapeDataString(roleName),
            null,
            cancellationToken);
    }

    /// <summary>
    /// Moves roles to new steps in a template's workflow, and optionally to new places within
    /// their steps, in one call. The API renumbers steps 1..N and each step's roles 1..M
    /// afterward, the way <see cref="Renumber"/> does.
    ///
    /// <example>
    /// <code>
    /// var roles = await endpoint.TemplateRoles.ArrangeAsync(templateId,
    /// [
    ///     new RolePosition { Name = "Seller", Sequence = 1 },
    ///     new RolePosition { Name = "Buyer", Sequence = 2 },
    /// ]);
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="templateId">The template the roles belong to.</param>
    /// <param name="roles">The roles to move, each with its new step and optionally its place within the step.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>All of the template's roles, in workflow order.</returns>
    /// <exception cref="VerdocsApiException">The call failed, for example because a role was not found.</exception>
    /// <sdkOperation>role.arrangeTemplateRoles</sdkOperation>
    /// <sdkGroup>Role</sdkGroup>
    /// <sdkPage>Endpoints</sdkPage>
    public Task<IReadOnlyList<Role>> ArrangeAsync(string templateId, IReadOnlyList<RolePosition> roles, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(templateId);
        ArgumentNullException.ThrowIfNull(roles);
        return _endpoint.SendAsync<IReadOnlyList<Role>>(
            HttpMethod.Patch, "/v2/roles/" + Uri.EscapeDataString(templateId), new { roles }, cancellationToken);
    }

    /// <summary>
    /// Numbers a template's steps 1..N and each step's roles 1..M, the way the API stores them
    /// after any role change. Roles named in <paramref name="first"/> win ties for a spot, in
    /// that order, so a role just placed at an occupied spot takes it. Use it to show a move
    /// before the API replies.
    ///
    /// <example>
    /// <code>
    /// var renumbered = TemplateRoles.Renumber([buyer with { Sequence = 1, Order = 1 }, seller with { Sequence = 3, Order = 1 }]);
    /// // Seller is now at sequence 2.
    /// </code>
    /// </example>
    /// </summary>
    /// <param name="roles">The roles to renumber. The list is not changed.</param>
    /// <param name="first">Role names that win ties, in priority order, or null for none.</param>
    /// <returns>Copies of the roles in workflow order with their new sequence and order.</returns>
    /// <sdkOperation>role.renumberRoles</sdkOperation>
    /// <sdkGroup>Role</sdkGroup>
    /// <sdkPage>Helpers</sdkPage>
    public static IReadOnlyList<Role> Renumber(IReadOnlyList<Role> roles, IReadOnlyList<string>? first = null)
    {
        ArgumentNullException.ThrowIfNull(roles);
        var priority = first?.ToList() ?? [];

        int Rank(string name)
        {
            var index = priority.IndexOf(name);
            return index < 0 ? priority.Count : index;
        }

        // OrderBy is stable, matching Array.prototype.sort, and names compare by UTF-16 code
        // unit like JavaScript's < operator.
        var sorted = roles
            .OrderBy(role => role.Sequence)
            .ThenBy(role => role.Order)
            .ThenBy(role => Rank(role.Name))
            .ThenBy(role => role.Name, StringComparer.Ordinal)
            .ToList();

        var steps = sorted.Select(role => role.Sequence).Distinct().ToList();
        var counts = new Dictionary<int, int>();
        var result = new List<Role>(sorted.Count);
        foreach (var role in sorted)
        {
            var sequence = steps.IndexOf(role.Sequence) + 1;
            counts[sequence] = counts.GetValueOrDefault(sequence) + 1;
            result.Add(role with { Sequence = sequence, Order = counts[sequence] });
        }

        return result;
    }
}
