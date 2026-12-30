namespace Verdocs.Models;

/// <summary>A custom app domain for <see cref="Resources.Brands.AddAppDomainAsync"/> (the js-sdk IAddBrandAppDomainRequest).</summary>
public sealed record AddBrandAppDomainRequest
{
    /// <summary>The subdomain to serve Verdocs from, such as "sign.acme.com".</summary>
    public required string Subdomain { get; init; }
}
