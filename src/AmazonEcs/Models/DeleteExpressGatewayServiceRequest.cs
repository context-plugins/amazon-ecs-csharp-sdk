using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DeleteExpressGatewayServiceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Express service to delete. The ARN uniquely identifies the service within your Amazon Web Services account and region.
    /// </summary>
    [JsonPropertyName("serviceArn")]
    public required string ServiceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
