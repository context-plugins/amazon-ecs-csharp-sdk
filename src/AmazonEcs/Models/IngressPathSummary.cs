using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record IngressPathSummary
{
    /// <summary>
    /// The type of access to the endpoint for the Express service.
    /// </summary>
    [JsonPropertyName("accessType")]
    public required AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi AccessType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The endpoint for access to the service.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
