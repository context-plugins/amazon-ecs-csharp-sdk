using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record VolumeFrom
{
    /// <summary>
    /// The name of another container within the same task definition to mount volumes from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceContainer")]
    public string? SourceContainer { get; init; }

    /// <summary>
    /// If this value is true, the container has read-only access to the volume. If this value is false, then the container can write to the volume. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
