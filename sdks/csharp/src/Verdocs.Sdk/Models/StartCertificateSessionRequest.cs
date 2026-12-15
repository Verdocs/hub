using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>Options for <see cref="Resources.Recipients.StartCertificateSessionAsync"/>.</summary>
public sealed record StartCertificateSessionRequest
{
    /// <summary>
    /// Where eID Easy sends the signer back to, with certificate_result ("signed", "fail" or
    /// "cancel") added; see <see cref="CertificateResult"/>. Usually the signing page itself. Must
    /// be http or https. Defaults to the signer's signing link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReturnUrl { get; init; }
}
