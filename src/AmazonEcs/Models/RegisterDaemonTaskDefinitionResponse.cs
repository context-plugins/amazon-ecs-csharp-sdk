using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record RegisterDaemonTaskDefinitionResponse
{
    /// <summary>
    /// The full Amazon Resource Name (ARN) of the registered daemon task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonTaskDefinitionArn")]
    public string? DaemonTaskDefinitionArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
