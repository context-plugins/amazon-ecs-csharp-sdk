using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ManagedTargetGroup
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the target group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The status of the target group.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusManagedTargetGroup Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about why the target group is in the current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The Unix timestamp for when the target group was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The destination for health checks on the targets.
    /// </summary>
    [JsonPropertyName("healthCheckPath")]
    public required string HealthCheckPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port the load balancer uses when performing health checks on targets.
    /// </summary>
    [JsonPropertyName("healthCheckPort")]
    public required int HealthCheckPort { get; init; }

    /// <summary>
    /// The port on which the targets receive traffic.
    /// </summary>
    [JsonPropertyName("port")]
    public required int Port { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
