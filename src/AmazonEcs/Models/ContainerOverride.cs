using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ContainerOverride
{
    /// <summary>
    /// The name of the container that receives the override. This parameter is required if any override is specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The command to send to the container that overrides the default command from the Docker image or the task definition. You must also specify a container name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("command")]
    public IReadOnlyList<string>? Command { get; init; }

    /// <summary>
    /// The environment variables to send to the container. You can add new environment variables, which are added to the container at launch, or you can override the existing environment variables from the Docker image or the task definition. You must also specify a container name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environment")]
    public IReadOnlyList<KeyValuePairModel>? Environment { get; init; }

    /// <summary>
    /// A list of files containing the environment variables to pass to a container, instead of the value from the container definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentFiles")]
    public IReadOnlyList<EnvironmentFile>? EnvironmentFiles { get; init; }

    /// <summary>
    /// The number of cpu units reserved for the container, instead of the default value from the task definition. You must also specify a container name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public int? Cpu { get; init; }

    /// <summary>
    /// The hard limit (in MiB) of memory to present to the container, instead of the default value from the task definition. If your container attempts to exceed the memory specified here, the container is killed. You must also specify a container name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public int? Memory { get; init; }

    /// <summary>
    /// The soft limit (in MiB) of memory to reserve for the container, instead of the default value from the task definition. You must also specify a container name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryReservation")]
    public int? MemoryReservation { get; init; }

    /// <summary>
    /// The type and amount of a resource to assign to a container, instead of the default value from the task definition. The supported resources are GPUs and Neuron devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceRequirements")]
    public IReadOnlyList<ResourceRequirement>? ResourceRequirements { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Command.ValueEquals(other.Command)
            && Environment.ValueEquals(other.Environment)
            && EnvironmentFiles.ValueEquals(other.EnvironmentFiles)
            && Cpu.ValueEquals(other.Cpu)
            && Memory.ValueEquals(other.Memory)
            && MemoryReservation.ValueEquals(other.MemoryReservation)
            && ResourceRequirements.ValueEquals(other.ResourceRequirements)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Command);
        hash.AddValue(Environment);
        hash.AddValue(EnvironmentFiles);
        hash.AddValue(Cpu);
        hash.AddValue(Memory);
        hash.AddValue(MemoryReservation);
        hash.AddValue(ResourceRequirements);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
