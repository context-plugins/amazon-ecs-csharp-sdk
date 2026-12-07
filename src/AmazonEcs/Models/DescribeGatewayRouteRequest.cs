using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DescribeGatewayRouteRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway route to describe.
    /// </summary>
    [JsonPropertyName("gatewayRouteArn")]
    public required string GatewayRouteArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
