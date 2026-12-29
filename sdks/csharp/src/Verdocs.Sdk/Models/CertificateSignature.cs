using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>
/// One AES/QES attempt by an "advanced" or "qualified" recipient on one envelope document. Every
/// document in the same eID Easy session shares a <see cref="ProviderDocId"/>.
/// </summary>
public sealed record CertificateSignature
{
    /// <summary>The attempt's ID.</summary>
    public string Id { get; init; } = null!;

    /// <summary>The envelope the document belongs to.</summary>
    public string EnvelopeId { get; init; } = null!;

    /// <summary>The recipient who signed.</summary>
    public string RoleName { get; init; } = null!;

    /// <summary>The envelope document that was signed.</summary>
    public string DocumentId { get; init; } = null!;

    /// <summary>The document's file name as sent to eID Easy.</summary>
    public string FileName { get; init; } = null!;

    /// <summary>The signing provider, currently always eID Easy.</summary>
    public string Provider { get; init; } = null!;

    /// <summary>eID Easy's ID for the signing session.</summary>
    public string ProviderDocId { get; init; } = null!;

    /// <summary>See <see cref="CertificateSignatureStatus"/> for known values.</summary>
    public string Status { get; init; } = null!;

    /// <summary>SHA-256 of the document sent to eID Easy.</summary>
    public string InputSha256 { get; init; } = null!;

    /// <summary>SHA-256 of the signed document, once it's stored.</summary>
    public string? OutputSha256 { get; init; }

    /// <summary>For example "mid-signature" (Mobile-ID) or "smart-id-signature".</summary>
    public string? SigningMethod { get; init; }

    /// <summary>The level eID Easy reports for the signature it produced: "advanced" for an AES, "qualified" for a QES.</summary>
    public string? SignatureLevel { get; init; }

    /// <summary>eID Easy's long-term baseline validation result for the signed document.</summary>
    public string? BaselineVerified { get; init; }

    /// <summary>The signer's country, as reported by their eID.</summary>
    public string? SignerCountry { get; init; }

    /// <summary>The signer's name, as reported by their eID.</summary>
    public string? SignerName { get; init; }

    /// <summary>Why the attempt failed, when it did.</summary>
    public string? Error { get; init; }

    /// <summary>When the eID Easy session expires.</summary>
    public DateTimeOffset ExpiresAt { get; init; }

    /// <summary>When the signature was confirmed.</summary>
    public DateTimeOffset? SignedAt { get; init; }

    /// <summary>When the attempt was created.</summary>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>When the attempt was last updated.</summary>
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
