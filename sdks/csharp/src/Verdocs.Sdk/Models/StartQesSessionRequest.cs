using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Options for <see cref="Resources.Recipients.StartQesSessionAsync"/> (the js-sdk IStartQesSessionRequest).</summary>
public sealed record StartQesSessionRequest
{
    /// <summary>
    /// Where eID Easy sends the signer back to, with qes_result (see <see cref="QesResult"/>)
    /// added. Usually the signing page itself, so the signer lands back in the same session.
    /// Must be http or https. Defaults to the signer's signing link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReturnUrl { get; init; }
}
