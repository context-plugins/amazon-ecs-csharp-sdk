using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record VersionInfo
{
    /// <summary>
    /// The version number of the Amazon ECS container agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentVersion")]
    public string? AgentVersion { get; init; }

    /// <summary>
    /// The Git commit hash for the Amazon ECS container agent build on the amazon-ecs-agent GitHub repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentHash")]
    public string? AgentHash { get; init; }

    /// <summary>
    /// The Docker version that's running on the container instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dockerVersion")]
    public string? DockerVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
