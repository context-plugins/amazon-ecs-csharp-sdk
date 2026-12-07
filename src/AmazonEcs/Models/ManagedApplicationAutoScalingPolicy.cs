using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ManagedApplicationAutoScalingPolicy
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Application Auto Scaling policy associated with the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The status of Application Auto Scaling policy creation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusManagedApplicationAutoScalingPolicy Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about why the Application Auto Scaling policy is in the current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The Unix timestamp for when the Application Auto Scaling policy was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The type of Application Auto Scaling policy associated with the Express service. Valid values are TargetTrackingScaling, StepScaling, and PredictiveScaling.
    /// </summary>
    [JsonPropertyName("policyType")]
    public required string PolicyType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The target value for the auto scaling metric.
    /// </summary>
    [JsonPropertyName("targetValue")]
    public required double TargetValue { get; init; }

    /// <summary>
    /// The metric used for auto scaling decisions. The available metrics are ECSServiceAverageCPUUtilization, ECSServiceAverageMemoryUtilization, and ALBRequestCOuntPerTarget.
    /// </summary>
    [JsonPropertyName("metric")]
    public required string Metric
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
