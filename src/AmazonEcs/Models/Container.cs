using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record Container
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerArn")]
    public string? ContainerArn { get; init; }

    /// <summary>
    /// The ARN of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskArn")]
    public string? TaskArn { get; init; }

    /// <summary>
    /// The name of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The image used for the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    public string? Image { get; init; }

    /// <summary>
    /// The container image manifest digest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageDigest")]
    public string? ImageDigest { get; init; }

    /// <summary>
    /// The ID of the Docker container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeId")]
    public string? RuntimeId { get; init; }

    /// <summary>
    /// The last known status of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatus")]
    public string? LastStatus { get; init; }

    /// <summary>
    /// The exit code returned from the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exitCode")]
    public int? ExitCode { get; init; }

    /// <summary>
    /// A short (1024 max characters) human-readable string to provide additional details about a running or stopped container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The network bindings associated with the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkBindings")]
    public IReadOnlyList<NetworkBinding>? NetworkBindings { get; init; }

    /// <summary>
    /// The network interfaces associated with the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkInterfaces")]
    public IReadOnlyList<NetworkInterface>? NetworkInterfaces { get; init; }

    /// <summary>
    /// The health status of the container. If health checks aren't configured for this container in its task definition, then it reports the health status as UNKNOWN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public HealthStatus? HealthStatus { get; init; }

    /// <summary>
    /// The details of any Amazon ECS managed agents associated with the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedAgents")]
    public IReadOnlyList<ManagedAgent>? ManagedAgents { get; init; }

    /// <summary>
    /// The number of CPU units set for the container. The value is 0 if no value was specified in the container definition when the task definition was registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public string? Cpu { get; init; }

    /// <summary>
    /// The hard limit (in MiB) of memory set for the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public string? Memory { get; init; }

    /// <summary>
    /// The soft limit (in MiB) of memory set for the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memoryReservation")]
    public string? MemoryReservation { get; init; }

    /// <summary>
    /// The IDs of each GPU assigned to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gpuIds")]
    public IReadOnlyList<string>? GpuIds { get; init; }

    /// <summary>
    /// The IDs of each Neuron device assigned to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("neuronDeviceIds")]
    public IReadOnlyList<string>? NeuronDeviceIds { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gpuSharingStrategy")]
    public SharingStrategy? GpuSharingStrategy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Container? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerArn.ValueEquals(other.ContainerArn)
            && TaskArn.ValueEquals(other.TaskArn)
            && Name.ValueEquals(other.Name)
            && Image.ValueEquals(other.Image)
            && ImageDigest.ValueEquals(other.ImageDigest)
            && RuntimeId.ValueEquals(other.RuntimeId)
            && LastStatus.ValueEquals(other.LastStatus)
            && ExitCode.ValueEquals(other.ExitCode)
            && Reason.ValueEquals(other.Reason)
            && NetworkBindings.ValueEquals(other.NetworkBindings)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && ManagedAgents.ValueEquals(other.ManagedAgents)
            && Cpu.ValueEquals(other.Cpu)
            && Memory.ValueEquals(other.Memory)
            && MemoryReservation.ValueEquals(other.MemoryReservation)
            && GpuIds.ValueEquals(other.GpuIds)
            && NeuronDeviceIds.ValueEquals(other.NeuronDeviceIds)
            && GpuSharingStrategy.ValueEquals(other.GpuSharingStrategy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerArn);
        hash.AddValue(TaskArn);
        hash.AddValue(Name);
        hash.AddValue(Image);
        hash.AddValue(ImageDigest);
        hash.AddValue(RuntimeId);
        hash.AddValue(LastStatus);
        hash.AddValue(ExitCode);
        hash.AddValue(Reason);
        hash.AddValue(NetworkBindings);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(HealthStatus);
        hash.AddValue(ManagedAgents);
        hash.AddValue(Cpu);
        hash.AddValue(Memory);
        hash.AddValue(MemoryReservation);
        hash.AddValue(GpuIds);
        hash.AddValue(NeuronDeviceIds);
        hash.AddValue(GpuSharingStrategy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
