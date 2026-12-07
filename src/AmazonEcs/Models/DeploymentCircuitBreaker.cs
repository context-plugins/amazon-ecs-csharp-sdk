using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DeploymentCircuitBreaker
{
    /// <summary>
    /// Determines whether to use the deployment circuit breaker logic for the service.
    /// </summary>
    [JsonPropertyName("enable")]
    public required bool Enable { get; init; }

    /// <summary>
    /// Determines whether to configure Amazon ECS to roll back the service if a service deployment fails. If rollback is on, when a service deployment fails, the service is rolled back to the last deployment that completed successfully.
    /// </summary>
    [JsonPropertyName("rollback")]
    public required bool Rollback { get; init; }

    /// <summary>
    /// Specifies whether the deployment circuit breaker resets its failure count when a task reaches a healthy state. When set to true, a task that reaches a healthy state resets the failure count to 0. When set to false, Amazon ECS does not reset the failure count. The default is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resetOnHealthyTask")]
    public bool? ResetOnHealthyTask { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thresholdConfiguration")]
    public ThresholdConfiguration? ThresholdConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
