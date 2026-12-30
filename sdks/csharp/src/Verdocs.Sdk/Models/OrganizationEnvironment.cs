namespace Verdocs.Models;

/// <summary>
/// Known values for <see cref="Organization.Environment"/> and <see cref="Envelope.Environment"/>
/// (the js-sdk TOrganizationEnvironment union). Every page of an envelope sent from a
/// development organization carries a test-document watermark; envelopes from uat and
/// production organizations are not watermarked. Properties stay typed as string so an
/// unknown future value never breaks deserialization.
/// </summary>
public static class OrganizationEnvironment
{
    /// <summary>Live work. Organizations created without a parent start here.</summary>
    public const string Production = "production";

    /// <summary>User acceptance testing.</summary>
    public const string Uat = "uat";

    /// <summary>Development. Envelopes carry a test-document watermark.</summary>
    public const string Development = "development";
}
