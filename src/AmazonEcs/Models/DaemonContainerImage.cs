using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DaemonContainerImage
{
    /// <summary>
    /// The name of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerName")]
    public string? ContainerName { get; init; }

    /// <summary>
    /// The container image digest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageDigest")]
    public string? ImageDigest { get; init; }

    /// <summary>
    /// The container image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    public string? Image { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
