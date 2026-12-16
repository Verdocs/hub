using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Where one role sits in a template's workflow, for <see cref="Resources.TemplateRoles.ArrangeAsync"/> (the js-sdk IRolePosition).</summary>
public sealed record RolePosition
{
    /// <summary>The role's name.</summary>
    public required string Name { get; init; }

    /// <summary>The step the role acts in. Roles that share a step are invited together.</summary>
    public required int Sequence { get; init; }

    /// <summary>The role's place within its step, for display. Leave it null to keep the role's current order.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Order { get; init; }
}
