using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DaemonTaskDefinition
{
    /// <summary>
    /// The full Amazon Resource Name (ARN) of the daemon task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonTaskDefinitionArn")]
    public string? DaemonTaskDefinitionArn { get; init; }

    /// <summary>
    /// The name of a family that this daemon task definition is registered to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("family")]
    public string? Family { get; init; }

    /// <summary>
    /// The revision of the daemon task in a particular family. The revision is a version number of a daemon task definition in a family. When you register a daemon task definition for the first time, the revision is 1. Each time that you register a new revision of a daemon task definition in the same family, the revision value always increases by one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public int? Revision { get; init; }

    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the IAM role that grants containers in the daemon task permission to call Amazon Web Services APIs on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRoleArn")]
    public string? TaskRoleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the task execution role that grants the Amazon ECS container agent permission to make Amazon Web Services API calls on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// A list of container definitions in JSON format that describe the containers that make up the daemon task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerDefinitions")]
    public IReadOnlyList<DaemonContainerDefinition>? ContainerDefinitions { get; init; }

    /// <summary>
    /// The list of data volume definitions for the daemon task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumes")]
    public IReadOnlyList<DaemonVolume>? Volumes { get; init; }

    /// <summary>
    /// The number of CPU units used by the daemon task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public string? Cpu { get; init; }

    /// <summary>
    /// The amount of memory (in MiB) used by the daemon task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public string? Memory { get; init; }

    /// <summary>
    /// The status of the daemon task definition. The valid values are ACTIVE, DELETE_IN_PROGRESS, and DELETED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonEc2ContainerServiceDaemonTaskDefinitionApi? Status { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the daemon task definition was registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredAt")]
    public DateTimeOffset? RegisteredAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the daemon task definition delete was requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteRequestedAt")]
    public DateTimeOffset? DeleteRequestedAt { get; init; }

    /// <summary>
    /// The principal that registered the daemon task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredBy")]
    public string? RegisteredBy { get; init; }

    /// <summary>
    /// The PID namespace mode for the daemon. The valid values are none and shared. The default is none. If none is specified or no value is provided, the daemon runs with its own PID namespace, isolated from other tasks. If shared is specified, the daemon joins the host PID namespace, making it accessible to non-daemon tasks that use pidMode: "host" or other daemons that use pidMode: "shared".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pidMode")]
    public PidMode? PidMode { get; init; }

    /// <summary>
    /// The IPC namespace mode for the daemon. The valid values are none and shared. The default is none. If none is specified or no value is provided, the daemon runs with its own IPC namespace, isolated from other tasks. If shared is specified, the daemon joins the host IPC namespace, making it accessible to non-daemon tasks that use ipcMode: "host" or other daemons that use ipcMode: "shared".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipcMode")]
    public IpcMode? IpcMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonTaskDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonTaskDefinitionArn.ValueEquals(other.DaemonTaskDefinitionArn)
            && Family.ValueEquals(other.Family)
            && Revision.ValueEquals(other.Revision)
            && TaskRoleArn.ValueEquals(other.TaskRoleArn)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && ContainerDefinitions.ValueEquals(other.ContainerDefinitions)
            && Volumes.ValueEquals(other.Volumes)
            && Cpu.ValueEquals(other.Cpu)
            && Memory.ValueEquals(other.Memory)
            && Status.ValueEquals(other.Status)
            && RegisteredAt.ValueEquals(other.RegisteredAt)
            && DeleteRequestedAt.ValueEquals(other.DeleteRequestedAt)
            && RegisteredBy.ValueEquals(other.RegisteredBy)
            && PidMode.ValueEquals(other.PidMode)
            && IpcMode.ValueEquals(other.IpcMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonTaskDefinitionArn);
        hash.AddValue(Family);
        hash.AddValue(Revision);
        hash.AddValue(TaskRoleArn);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(ContainerDefinitions);
        hash.AddValue(Volumes);
        hash.AddValue(Cpu);
        hash.AddValue(Memory);
        hash.AddValue(Status);
        hash.AddValue(RegisteredAt);
        hash.AddValue(DeleteRequestedAt);
        hash.AddValue(RegisteredBy);
        hash.AddValue(PidMode);
        hash.AddValue(IpcMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
