using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record GatewayConnectorHealthCheck
{
    /// <summary>
    /// The protocol that the gateway uses to perform health checks. Valid values: HTTP - Health checks are performed over HTTP. HTTPS - Health checks are performed over HTTPS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckProtocol")]
    public HealthCheckProtocol? HealthCheckProtocol { get; init; }

    /// <summary>
    /// The port that the gateway uses to perform health checks on the targets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckPort")]
    public int? HealthCheckPort { get; init; }

    /// <summary>
    /// The destination path for health check requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckPath")]
    public string? HealthCheckPath { get; init; }

    /// <summary>
    /// The amount of time, in seconds, during which no response from a target means a failed health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckTimeoutSeconds")]
    public int? HealthCheckTimeoutSeconds { get; init; }

    /// <summary>
    /// The approximate amount of time, in seconds, between health checks of an individual target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckIntervalSeconds")]
    public int? HealthCheckIntervalSeconds { get; init; }

    /// <summary>
    /// The number of consecutive successful health checks that a target must pass before the gateway considers it healthy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthyThresholdCount")]
    public int? HealthyThresholdCount { get; init; }

    /// <summary>
    /// The number of consecutive failed health checks that a target must fail before the gateway considers it unhealthy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unhealthyThresholdCount")]
    public int? UnhealthyThresholdCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matcher")]
    public GatewayConnectorHealthCheckMatcher? Matcher { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
