using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ContinueServiceDeploymentResponse
{
    /// <summary>
    /// The ARN of the service deployment that was continued or rolled back.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceDeploymentArn")]
    public string? ServiceDeploymentArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
