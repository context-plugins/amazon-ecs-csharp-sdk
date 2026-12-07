using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DescribeGatewayAlbConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public GatewayElbNetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// Specifies whether the load balancers the gateway manages are internet-facing or internal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheme")]
    public SchemeDescribeGatewayAlbConfiguration? Scheme { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessLogs")]
    public GatewayElbAccessLogConfiguration? AccessLogs { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the WAF web ACL associated with the load balancers that the gateway manages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webACLArn")]
    public string? WebAclArn { get; init; }

    /// <summary>
    /// The port that the load balancer listener uses is 443. The gateway supports only HTTPS at port 443.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    public int? Port { get; init; }

    /// <summary>
    /// The protocol for the load balancer listener is HTTPS. No other protocol is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocol")]
    public Protocol? Protocol { get; init; }

    /// <summary>
    /// The maximum number of Application Load Balancers that the gateway manages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAlbCount")]
    public int? MaxAlbCount { get; init; }

    /// <summary>
    /// The current number of Application Load Balancers that the gateway has allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentAlbCount")]
    public int? CurrentAlbCount { get; init; }

    /// <summary>
    /// The desync mitigation mode for the load balancers that the gateway manages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpDesync")]
    public HttpDesyncVariantPkkmuh? HttpDesync { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testTrafficRules")]
    public GatewayAlbTestTrafficRules? TestTrafficRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
