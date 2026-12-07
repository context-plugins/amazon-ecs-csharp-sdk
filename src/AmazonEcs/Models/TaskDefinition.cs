using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record TaskDefinition
{
    /// <summary>
    /// The full Amazon Resource Name (ARN) of the task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinitionArn")]
    public string? TaskDefinitionArn { get; init; }

    /// <summary>
    /// A list of container definitions in JSON format that describe the different containers that make up your task. For more information about container definition parameters and defaults, see Amazon ECS Task Definitions in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerDefinitions")]
    public IReadOnlyList<ContainerDefinition>? ContainerDefinitions { get; init; }

    /// <summary>
    /// The name of a family that this task definition is registered to. Up to 255 characters are allowed. Letters (both uppercase and lowercase letters), numbers, hyphens (-), and underscores (_) are allowed. A family groups multiple versions of a task definition. Amazon ECS gives the first task definition that you registered to a family a revision number of 1. Amazon ECS gives sequential revision numbers to each task definition that you add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("family")]
    public string? Family { get; init; }

    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the Identity and Access Management role that grants containers in the task permission to call Amazon Web Services APIs on your behalf. For informationabout the required IAM roles for Amazon ECS, see IAM roles for Amazon ECS in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRoleArn")]
    public string? TaskRoleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the task execution role that grants the Amazon ECS container agent permission to make Amazon Web Services API calls on your behalf. For informationabout the required IAM roles for Amazon ECS, see IAM roles for Amazon ECS in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The Docker networking mode to use for the containers in the task. The valid values are none, bridge, awsvpc, and host. If no network mode is specified, the default is bridge. For Amazon ECS tasks on Fargate, the awsvpc network mode is required. For Amazon ECS tasks on Amazon EC2 Linux instances, any network mode can be used. For Amazon ECS tasks on Amazon EC2 Windows instances, &amp;lt;default&amp;gt; or awsvpc can be used. If the network mode is set to none, you cannot specify port mappings in your container definitions, and the tasks containers do not have external connectivity. The host and awsvpc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkMode")]
    public NetworkMode? NetworkMode { get; init; }

    /// <summary>
    /// The revision of the task in a particular family. The revision is a version number of a task definition in a family. When you register a task definition for the first time, the revision is 1. Each time that you register a new revision of a task definition in the same family, the revision value always increases by one. This is even if you deregistered previous revisions in this family.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public int? Revision { get; init; }

    /// <summary>
    /// The list of data volume definitions for the task. For more information, see Using data volumes in tasks in the Amazon Elastic Container Service Developer Guide. The host and sourcePath parameters aren't supported for tasks run on Fargate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumes")]
    public IReadOnlyList<Volume>? Volumes { get; init; }

    /// <summary>
    /// The status of the task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonEc2ContainerServiceTaskDefinitionsApi? Status { get; init; }

    /// <summary>
    /// The container instance attributes required by your task. When an Amazon EC2 instance is registered to your cluster, the Amazon ECS container agent assigns some standard attributes to the instance. You can apply custom attributes. These are specified as key-value pairs using the Amazon ECS console or the PutAttributes API. These attributes are used when determining task placement for tasks hosted on Amazon EC2 instances. For more information, see Attributes in the Amazon Elastic Container Service Developer Guide. This parameter isn't supported for tasks run on Fargate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiresAttributes")]
    public IReadOnlyList<AttributeModel>? RequiresAttributes { get; init; }

    /// <summary>
    /// An array of placement constraint objects to use for tasks. This parameter isn't supported for tasks run on Fargate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("placementConstraints")]
    public IReadOnlyList<TaskDefinitionPlacementConstraint>? PlacementConstraints { get; init; }

    /// <summary>
    /// Amazon ECS validates the task definition parameters with those supported by the launch type. For more information, see Amazon ECS launch types in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compatibilities")]
    public IReadOnlyList<Compatibility>? Compatibilities { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimePlatform")]
    public RuntimePlatform? RuntimePlatform { get; init; }

    /// <summary>
    /// The task launch types the task definition was validated against. The valid values are MANAGED_INSTANCES, EC2, FARGATE, and EXTERNAL. For more information, see Amazon ECS launch types in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiresCompatibilities")]
    public IReadOnlyList<RequiresCompatibility>? RequiresCompatibilities { get; init; }

    /// <summary>
    /// The number of cpu units used by the task. If you use the EC2 launch type, this field is optional. Any value can be used. If you use the Fargate launch type, this field is required. You must use one of the following values. The value that you choose determines your range of valid values for the memory parameter. If you're using the EC2 launch type or the external launch type, this field is optional. Supported values are between 128 CPU units (0.125 vCPUs) and 196608 CPU units (192 vCPUs). This field is required for Fargate. For information about the valid values, see Task size in the Amazon Ela
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public string? Cpu { get; init; }

    /// <summary>
    /// The amount (in MiB) of memory used by the task. If your tasks runs on Amazon EC2 instances, you must specify either a task-level memory value or a container-level memory value. This field is optional and any value can be used. If a task-level memory value is specified, the container-level memory value is optional. For more information regarding container-level memory and memory reservation, see ContainerDefinition. If your tasks runs on Fargate, this field is required. You must use one of the following values. The value you choose determines your range of valid values for the cpu parameter. 51
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public string? Memory { get; init; }

    /// <summary>
    /// The Elastic Inference accelerator that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceAccelerators")]
    public IReadOnlyList<InferenceAccelerator>? InferenceAccelerators { get; init; }

    /// <summary>
    /// The process namespace to use for the containers in the task. The valid values are host or task. On Fargate for Linux containers, the only valid value is task. For example, monitoring sidecars might need pidMode to access information about other containers running in the same task. If host is specified, all containers within the tasks that specified the host PID mode on the same container instance share the same process namespace with the host Amazon EC2 instance. If task is specified, all containers within the specified task share the same process namespace. If no value is specified, the The d
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pidMode")]
    public PidModeAmazonEc2ContainerServiceTaskDefinitionsApi? PidMode { get; init; }

    /// <summary>
    /// The IPC resource namespace to use for the containers in the task. The valid values are host, task, or none. If host is specified, then all containers within the tasks that specified the host IPC mode on the same container instance share the same IPC resources with the host Amazon EC2 instance. If task is specified, all containers within the specified task share the same IPC resources. If none is specified, then IPC resources within the containers of a task are private and not shared with other containers in a task or on the container instance. If no value is specified, then the IPC resource na
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipcMode")]
    public IpcModeAmazonEc2ContainerServiceTaskDefinitionsApi? IpcMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("proxyConfiguration")]
    public ProxyConfiguration? ProxyConfiguration { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task definition was registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredAt")]
    public DateTimeOffset? RegisteredAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task definition was deregistered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deregisteredAt")]
    public DateTimeOffset? DeregisteredAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task definition delete was requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deleteRequestedAt")]
    public DateTimeOffset? DeleteRequestedAt { get; init; }

    /// <summary>
    /// The principal that registered the task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredBy")]
    public string? RegisteredBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeralStorage")]
    public EphemeralStorage? EphemeralStorage { get; init; }

    /// <summary>
    /// Enables fault injection and allows for fault injection requests to be accepted from the task's containers. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableFaultInjection")]
    public bool? EnableFaultInjection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustedExecutionConfiguration")]
    public TrustedExecutionConfiguration? TrustedExecutionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskDefinitionArn.ValueEquals(other.TaskDefinitionArn)
            && ContainerDefinitions.ValueEquals(other.ContainerDefinitions)
            && Family.ValueEquals(other.Family)
            && TaskRoleArn.ValueEquals(other.TaskRoleArn)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && NetworkMode.ValueEquals(other.NetworkMode)
            && Revision.ValueEquals(other.Revision)
            && Volumes.ValueEquals(other.Volumes)
            && Status.ValueEquals(other.Status)
            && RequiresAttributes.ValueEquals(other.RequiresAttributes)
            && PlacementConstraints.ValueEquals(other.PlacementConstraints)
            && Compatibilities.ValueEquals(other.Compatibilities)
            && RuntimePlatform.ValueEquals(other.RuntimePlatform)
            && RequiresCompatibilities.ValueEquals(other.RequiresCompatibilities)
            && Cpu.ValueEquals(other.Cpu)
            && Memory.ValueEquals(other.Memory)
            && InferenceAccelerators.ValueEquals(other.InferenceAccelerators)
            && PidMode.ValueEquals(other.PidMode)
            && IpcMode.ValueEquals(other.IpcMode)
            && ProxyConfiguration.ValueEquals(other.ProxyConfiguration)
            && RegisteredAt.ValueEquals(other.RegisteredAt)
            && DeregisteredAt.ValueEquals(other.DeregisteredAt)
            && DeleteRequestedAt.ValueEquals(other.DeleteRequestedAt)
            && RegisteredBy.ValueEquals(other.RegisteredBy)
            && EphemeralStorage.ValueEquals(other.EphemeralStorage)
            && EnableFaultInjection.ValueEquals(other.EnableFaultInjection)
            && TrustedExecutionConfiguration.ValueEquals(other.TrustedExecutionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskDefinitionArn);
        hash.AddValue(ContainerDefinitions);
        hash.AddValue(Family);
        hash.AddValue(TaskRoleArn);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(NetworkMode);
        hash.AddValue(Revision);
        hash.AddValue(Volumes);
        hash.AddValue(Status);
        hash.AddValue(RequiresAttributes);
        hash.AddValue(PlacementConstraints);
        hash.AddValue(Compatibilities);
        hash.AddValue(RuntimePlatform);
        hash.AddValue(RequiresCompatibilities);
        hash.AddValue(Cpu);
        hash.AddValue(Memory);
        hash.AddValue(InferenceAccelerators);
        hash.AddValue(PidMode);
        hash.AddValue(IpcMode);
        hash.AddValue(ProxyConfiguration);
        hash.AddValue(RegisteredAt);
        hash.AddValue(DeregisteredAt);
        hash.AddValue(DeleteRequestedAt);
        hash.AddValue(RegisteredBy);
        hash.AddValue(EphemeralStorage);
        hash.AddValue(EnableFaultInjection);
        hash.AddValue(TrustedExecutionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
