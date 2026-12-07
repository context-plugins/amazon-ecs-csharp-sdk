using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DisassociateGatewayFromClusterRequest
{
    /// <summary>
    /// The name or Amazon Resource Name (ARN) of the gateway to disassociate.
    /// </summary>
    [JsonPropertyName("gateway")]
    public required string Gateway
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name or Amazon Resource Name (ARN) of the cluster to disassociate the gateway from.
    /// </summary>
    [JsonPropertyName("cluster")]
    public required string Cluster
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
