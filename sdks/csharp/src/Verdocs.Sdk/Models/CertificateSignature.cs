using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// One QES attempt by a qualified recipient on one envelope document (the js-sdk
/// ICertificateSignature). Every document in the same eID Easy session shares a
/// <see cref="ProviderDocId"/>.
/// </summary>
public sealed record CertificateSignature
{
    /// <summary>The attempt's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The envelope signed.</summary>
    public string EnvelopeId { get; init; } = null!;

    /// <summary>The qualified recipient's role.</summary>
    public string RoleName { get; init; } = null!;

    /// <summary>The envelope document signed.</summary>
    public string DocumentId { get; init; } = null!;

    /// <summary>The file name sent to the provider.</summary>
    public string FileName { get; init; } = null!;

    /// <summary>The QES provider, such as eID Easy.</summary>
    public string Provider { get; init; } = null!;

    /// <summary>The provider's ID for the signing session's documents.</summary>
    public string ProviderDocId { get; init; } = null!;

    /// <summary>Where the attempt stands; see <see cref="CertificateSignatureStatus"/>.</summary>
    public string Status { get; init; } = null!;

    /// <summary>SHA-256 of the document sent to be signed.</summary>
    public string InputSha256 { get; init; } = null!;

    /// <summary>SHA-256 of the signed document, once it's back.</summary>
    public string? OutputSha256 { get; init; }

    /// <summary>How the signer signed, such as mid-signature (Mobile-ID) or smart-id-signature.</summary>
    public string? SigningMethod { get; init; }

    /// <summary>The level eID Easy reports for the signature it produced (qualified for every QES); see <see cref="RecipientSignatureLevel"/>.</summary>
    public string? SignatureLevel { get; init; }

    /// <summary>eID Easy's long-term baseline validation result.</summary>
    public string? BaselineVerified { get; init; }

    /// <summary>The signer's country, as their eID reports it.</summary>
    public string? SignerCountry { get; init; }

    /// <summary>The signer's name, as their eID reports it.</summary>
    public string? SignerName { get; init; }

    /// <summary>What went wrong, when the attempt failed.</summary>
    public string? Error { get; init; }

    /// <summary>When the attempt expires.</summary>
    public DateTimeOffset ExpiresAt { get; init; }

    /// <summary>When the document was signed.</summary>
    public DateTimeOffset? SignedAt { get; init; }

    /// <summary>When the attempt was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the attempt last changed.</summary>
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
