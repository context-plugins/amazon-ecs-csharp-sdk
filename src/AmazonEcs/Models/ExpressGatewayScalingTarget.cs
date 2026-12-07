using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ExpressGatewayScalingTarget
{
    /// <summary>
    /// The minimum number of tasks to run in the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minTaskCount")]
    public int? MinTaskCount { get; init; }

    /// <summary>
    /// The maximum number of tasks to run in the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxTaskCount")]
    public int? MaxTaskCount { get; init; }

    /// <summary>
    /// The metric used for auto-scaling decisions. The default metric used for an Express service is CPUUtilization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingMetric")]
    public AutoScalingMetric? AutoScalingMetric { get; init; }

    /// <summary>
    /// The target value for the auto-scaling metric. The default value for an Express service is 60.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingTargetValue")]
    public int? AutoScalingTargetValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
