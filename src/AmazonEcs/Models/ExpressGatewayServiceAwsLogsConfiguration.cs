using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ExpressGatewayServiceAwsLogsConfiguration
{
    /// <summary>
    /// The name of the CloudWatch Logs log group to send container logs to.
    /// </summary>
    [JsonPropertyName("logGroup")]
    public required string LogGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The prefix for the CloudWatch Logs log stream names. The default for an Express service is ecs.
    /// </summary>
    [JsonPropertyName("logStreamPrefix")]
    public required string LogStreamPrefix
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
