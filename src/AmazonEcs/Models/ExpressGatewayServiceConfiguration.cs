using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ExpressGatewayServiceConfiguration
{
    /// <summary>
    /// The ARN of the service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRevisionArn")]
    public string? ServiceRevisionArn { get; init; }

    /// <summary>
    /// The ARN of the task execution role for the service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The ARN of the task role for the service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRoleArn")]
    public string? TaskRoleArn { get; init; }

    /// <summary>
    /// The ARN of the task definition used by this service revision. This is present for all Express services and reflects the task definition in use, whether managed by Amazon ECS or provided by the customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinitionArn")]
    public string? TaskDefinitionArn { get; init; }

    /// <summary>
    /// The CPU allocation for tasks in this service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public string? Cpu { get; init; }

    /// <summary>
    /// The memory allocation for tasks in this service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public string? Memory { get; init; }

    /// <summary>
    /// The CPU architecture that the task runs on. Valid values: X86_64 - The x86 64-bit architecture. ARM64 - The 64-bit ARM architecture. Different service revisions can report different architectures. This value isn't returned when the service uses a customer-provided task definition that doesn't specify a CPU architecture.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpuArchitecture")]
    public CpuArchitectureExpressGatewayServiceConfiguration? CpuArchitecture { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public ExpressGatewayServiceNetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The health check path for this service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckPath")]
    public string? HealthCheckPath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryContainer")]
    public ExpressGatewayContainer? PrimaryContainer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scalingTarget")]
    public ExpressGatewayScalingTarget? ScalingTarget { get; init; }

    /// <summary>
    /// The entry point into this service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingressPaths")]
    public IReadOnlyList<IngressPathSummary>? IngressPaths { get; init; }

    /// <summary>
    /// The Unix timestamp for when this service revision was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExpressGatewayServiceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceRevisionArn.ValueEquals(other.ServiceRevisionArn)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && TaskRoleArn.ValueEquals(other.TaskRoleArn)
            && TaskDefinitionArn.ValueEquals(other.TaskDefinitionArn)
            && Cpu.ValueEquals(other.Cpu)
            && Memory.ValueEquals(other.Memory)
            && CpuArchitecture.ValueEquals(other.CpuArchitecture)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && HealthCheckPath.ValueEquals(other.HealthCheckPath)
            && PrimaryContainer.ValueEquals(other.PrimaryContainer)
            && ScalingTarget.ValueEquals(other.ScalingTarget)
            && IngressPaths.ValueEquals(other.IngressPaths)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceRevisionArn);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(TaskRoleArn);
        hash.AddValue(TaskDefinitionArn);
        hash.AddValue(Cpu);
        hash.AddValue(Memory);
        hash.AddValue(CpuArchitecture);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(HealthCheckPath);
        hash.AddValue(PrimaryContainer);
        hash.AddValue(ScalingTarget);
        hash.AddValue(IngressPaths);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
