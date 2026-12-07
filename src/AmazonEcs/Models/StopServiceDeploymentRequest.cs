using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record StopServiceDeploymentRequest
{
    /// <summary>
    /// The ARN of the service deployment that you want to stop.
    /// </summary>
    [JsonPropertyName("serviceDeploymentArn")]
    public required string ServiceDeploymentArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How you want Amazon ECS to stop the service. The valid values are ROLLBACK.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopType")]
    public StopType? StopType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
