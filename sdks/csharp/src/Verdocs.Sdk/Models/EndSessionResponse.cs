using System.Text.Json;
using System.Text.Json.Serialization;

namespace Verdocs.Models;

/// <summary>What <see cref="Resources.Sessions.EndCurrentSessionAsync"/> returns (the js-sdk IEndSessionResponse).</summary>
public sealed record EndSessionResponse
{
    /// <summary>False if there was no login session to end.</summary>
    public bool Ended { get; init; }

    /// <summary>Wire fields the model does not declare, preserved so responses round-trip losslessly.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
