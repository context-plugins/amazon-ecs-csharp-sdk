using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record TaskOverride
{
    /// <summary>
    /// One or more container overrides that are sent to a task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerOverrides")]
    public IReadOnlyList<ContainerOverride>? ContainerOverrides { get; init; }

    /// <summary>
    /// The CPU override for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public string? Cpu { get; init; }

    /// <summary>
    /// The Elastic Inference accelerator override for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceAcceleratorOverrides")]
    public IReadOnlyList<InferenceAcceleratorOverride>? InferenceAcceleratorOverrides { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the task execution role override for the task. For more information, see Amazon ECS task execution IAM role in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The memory override for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public string? Memory { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the role that containers in this task can assume. All containers in this task are granted the permissions that are specified in this role. For more information, see IAM Role for Tasks in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRoleArn")]
    public string? TaskRoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeralStorage")]
    public EphemeralStorage? EphemeralStorage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerOverrides.ValueEquals(other.ContainerOverrides)
            && Cpu.ValueEquals(other.Cpu)
            && InferenceAcceleratorOverrides.ValueEquals(other.InferenceAcceleratorOverrides)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && Memory.ValueEquals(other.Memory)
            && TaskRoleArn.ValueEquals(other.TaskRoleArn)
            && EphemeralStorage.ValueEquals(other.EphemeralStorage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerOverrides);
        hash.AddValue(Cpu);
        hash.AddValue(InferenceAcceleratorOverrides);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(Memory);
        hash.AddValue(TaskRoleArn);
        hash.AddValue(EphemeralStorage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
