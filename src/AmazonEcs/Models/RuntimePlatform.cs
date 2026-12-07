using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record RuntimePlatform
{
    /// <summary>
    /// The CPU architecture. You can run your Linux tasks on an ARM-based platform by setting the value to ARM64. This option is available for tasks that run on Linux Amazon EC2 instance, Amazon ECS Managed Instances, or Linux containers on Fargate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpuArchitecture")]
    public CpuArchitectureAmazonEc2ContainerServiceTaskDefinitionsApi? CpuArchitecture { get; init; }

    /// <summary>
    /// The operating system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operatingSystemFamily")]
    public OperatingSystemFamily? OperatingSystemFamily { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
