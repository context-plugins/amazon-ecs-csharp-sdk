using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record GatewayRoute
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayRouteArn")]
    public string? GatewayRouteArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service associated with the route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceArn")]
    public string? ServiceArn { get; init; }

    /// <summary>
    /// The task definition container port name that the route targets on the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceContainerPortName")]
    public string? ServiceContainerPortName { get; init; }

    /// <summary>
    /// The status of the gateway route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusActive? Status { get; init; }

    /// <summary>
    /// The URL for accessing the service, including the https:// scheme.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceUrl")]
    public string? ServiceUrl { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resources")]
    public GatewayRouteResources? Resources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
