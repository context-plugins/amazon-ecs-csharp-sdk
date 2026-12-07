using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record NetworkBandwidthGbpsRequest
{
    /// <summary>
    /// The minimum network bandwidth in Gbps. Instance types with lower network bandwidth are excluded from selection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min")]
    public double? Min { get; init; }

    /// <summary>
    /// The maximum network bandwidth in Gbps. Instance types with higher network bandwidth are excluded from selection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public double? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
