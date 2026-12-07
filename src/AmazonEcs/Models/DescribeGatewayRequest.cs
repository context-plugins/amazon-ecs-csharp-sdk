using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DescribeGatewayRequest
{
    /// <summary>
    /// The name or Amazon Resource Name (ARN) of the gateway to describe.
    /// </summary>
    [JsonPropertyName("gateway")]
    public required string Gateway
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
