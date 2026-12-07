using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record VpcLatticeAdvancedConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the alternate target group associated with the VPC Lattice Configuration for Amazon ECS blue/green deployments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateTargetGroupArn")]
    public string? AlternateTargetGroupArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the production listener rule or listener for routing production traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productionListenerRule")]
    public string? ProductionListenerRule { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the test listener rule or listener for routing test traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testListenerRule")]
    public string? TestListenerRule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
