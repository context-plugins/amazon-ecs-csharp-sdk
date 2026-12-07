using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record GatewayConnectorHealthCheckMatcher
{
    /// <summary>
    /// The HTTP codes that indicate a successful response from a target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("httpCode")]
    public string? HttpCode { get; init; }

    /// <summary>
    /// The gRPC codes that indicate a successful response from a target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grpcCode")]
    public string? GrpcCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
