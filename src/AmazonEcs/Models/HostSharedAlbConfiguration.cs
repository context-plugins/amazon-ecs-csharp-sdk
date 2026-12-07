using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record HostSharedAlbConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public GatewayElbNetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// Specifies whether the load balancers the gateway manages are internet-facing or internal. The default is internet-facing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheme")]
    public Scheme? Scheme { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the WAF web ACL to associate with the load balancers that the gateway manages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webACLArn")]
    public string? WebAclArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessLogs")]
    public GatewayElbAccessLogConfiguration? AccessLogs { get; init; }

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
    /// The maximum number of Application Load Balancers that the gateway manages. The default is 10.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAlbCount")]
    public int? MaxAlbCount { get; init; }

    /// <summary>
    /// The desync mitigation mode for the load balancers that the gateway manages, which determines how the load balancers handle requests that might pose a security risk. The default is defensive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpDesync")]
    public HttpDesync? HttpDesync { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testTrafficRules")]
    public GatewayAlbTestTrafficRules? TestTrafficRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
