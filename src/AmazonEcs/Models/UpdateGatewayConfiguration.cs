using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record UpdateGatewayConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostSharedAlb")]
    public UpdateGatewayAlbConfiguration? HostSharedAlb { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
