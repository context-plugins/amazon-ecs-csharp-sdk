using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record MountPoint
{
    /// <summary>
    /// The name of the volume to mount. Must be a volume name referenced in the name parameter of task definition volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceVolume")]
    public string? SourceVolume { get; init; }

    /// <summary>
    /// The path on the container to mount the host volume at.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerPath")]
    public string? ContainerPath { get; init; }

    /// <summary>
    /// If this value is true, the container has read-only access to the volume. If this value is false, then the container can write to the volume. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
