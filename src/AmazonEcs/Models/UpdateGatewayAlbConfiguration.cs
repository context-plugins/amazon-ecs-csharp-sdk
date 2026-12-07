using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record UpdateGatewayAlbConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public UpdateGatewayNetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The maximum number of Application Load Balancers that the gateway manages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxAlbCount")]
    public int? MaxAlbCount { get; init; }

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
