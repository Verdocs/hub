using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// What <see cref="Resources.Envelopes.PreviewAsync"/> returns (the js-sdk IEnvelopeDryRun): the
/// value each field would get, without anything being created.
/// </summary>
public sealed record EnvelopeDryRun
{
    /// <summary>Always true, so a preview is easy to tell from an envelope.</summary>
    public bool DryRun { get; init; }

    /// <summary>What happened to the prefill data, when it was sent.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PrefillResult? PrefillResult { get; init; }

    /// <summary>Optional roles the request left out, which the envelope would not include.</summary>
    public IReadOnlyList<string> OmittedRoles { get; init; } = [];

    /// <summary>Every field the envelope would include, with the value it would start with.</summary>
    public IReadOnlyList<EnvelopeDryRunField> Fields { get; init; } = [];

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
