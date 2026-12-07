using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record TaskModel
{
    /// <summary>
    /// The Elastic Network Adapter that's associated with the task if the task uses the awsvpc network mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public IReadOnlyList<Attachment>? Attachments { get; init; }

    /// <summary>
    /// The attributes of the task
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyList<AttributeModel>? Attributes { get; init; }

    /// <summary>
    /// The Availability Zone for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The capacity provider that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderName")]
    public string? CapacityProviderName { get; init; }

    /// <summary>
    /// The ARN of the cluster that hosts the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The connectivity status of a task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectivity")]
    public Connectivity? Connectivity { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task last went into CONNECTED status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectivityAt")]
    public DateTimeOffset? ConnectivityAt { get; init; }

    /// <summary>
    /// The ARN of the container instances that host the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerInstanceArn")]
    public string? ContainerInstanceArn { get; init; }

    /// <summary>
    /// The containers that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containers")]
    public IReadOnlyList<Container>? Containers { get; init; }

    /// <summary>
    /// The number of CPU units used by the task as expressed in a task definition. It can be expressed as an integer using CPU units (for example, 1024). It can also be expressed as a string using vCPUs (for example, 1 vCPU or 1 vcpu). String values are converted to an integer that indicates the CPU units when the task definition is registered. If you're using the EC2 launch type or the external launch type, this field is optional. Supported values are between 128 CPU units (0.125 vCPUs) and 196608 CPU units (192 vCPUs). If you do not specify a value, the parameter is ignored. This field is required
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpu")]
    public string? Cpu { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task was created. More specifically, it's for the time when the task entered the PENDING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The desired status of the task. For more information, see Task Lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("desiredStatus")]
    public string? DesiredStatus { get; init; }

    /// <summary>
    /// Determines whether execute command functionality is turned on for this task. If true, execute command functionality is turned on all the containers in the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task execution stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStoppedAt")]
    public DateTimeOffset? ExecutionStoppedAt { get; init; }

    /// <summary>
    /// The name of the task group that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// The health status for the task. It's determined by the health of the essential containers in the task. If all essential containers in the task are reporting as HEALTHY, the task status also reports as HEALTHY. If any essential containers in the task are reporting as UNHEALTHY or UNKNOWN, the task status also reports as UNHEALTHY or UNKNOWN. The Amazon ECS container agent doesn't monitor or report on Docker health checks that are embedded in a container image and not specified in the container definition. For example, this includes those specified in a parent image or from the image's Dockerfil
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public HealthStatusTask? HealthStatus { get; init; }

    /// <summary>
    /// The Elastic Inference accelerator that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferenceAccelerators")]
    public IReadOnlyList<InferenceAccelerator>? InferenceAccelerators { get; init; }

    /// <summary>
    /// The last known status for the task. For more information, see Task Lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatus")]
    public string? LastStatus { get; init; }

    /// <summary>
    /// The infrastructure where your task runs on. For more information, see Amazon ECS launch types in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchType")]
    public LaunchTypeAmazonEc2ContainerServiceTasksApi? LaunchType { get; init; }

    /// <summary>
    /// The amount of memory (in MiB) that the task uses as expressed in a task definition. It can be expressed as an integer using MiB (for example, 1024). If it's expressed as a string using GB (for example, 1GB or 1 GB), it's converted to an integer indicating the MiB when the task definition is registered. If you use the EC2 launch type, this field is optional. If you use the Fargate launch type, this field is required. You must use one of the following values. The value that you choose determines the range of supported values for the cpu parameter. 512 (0.5 GB), 1024 (1 GB), 2048 (2 GB) - Availab
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memory")]
    public string? Memory { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrides")]
    public TaskOverride? Overrides { get; init; }

    /// <summary>
    /// The platform version where your task runs on. A platform version is only specified for tasks that use the Fargate launch type. If you didn't specify one, the LATEST platform version is used. For more information, see Fargate Platform Versions in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// The operating system that your tasks are running on. A platform family is specified only for tasks that use the Fargate launch type. All tasks that run as part of this service must use the same platformFamily value as the service (for example, LINUX.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFamily")]
    public string? PlatformFamily { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the container image pull began.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullStartedAt")]
    public DateTimeOffset? PullStartedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the container image pull completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullStoppedAt")]
    public DateTimeOffset? PullStoppedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task started. More specifically, it's for the time when the task transitioned from the PENDING state to the RUNNING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The tag specified when a task is started. If an Amazon ECS service started the task, the startedBy parameter contains the deployment ID of that service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedBy")]
    public string? StartedBy { get; init; }

    /// <summary>
    /// The stop code indicating why a task was stopped. The stoppedReason might contain additional details. For more information about stop code, see Stopped tasks error codes in the Amazon ECS Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopCode")]
    public StopCode? StopCode { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task was stopped. More specifically, it's for the time when the task transitioned from the RUNNING state to the STOPPED state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppedAt")]
    public DateTimeOffset? StoppedAt { get; init; }

    /// <summary>
    /// The reason that the task was stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppedReason")]
    public string? StoppedReason { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task stops. More specifically, it's for the time when the task transitions from the RUNNING state to STOPPING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppingAt")]
    public DateTimeOffset? StoppingAt { get; init; }

    /// <summary>
    /// The metadata that you apply to the task to help you categorize and organize the task. Each tag consists of a key and an optional value. You define both the key and value. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed character
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskArn")]
    public string? TaskArn { get; init; }

    /// <summary>
    /// The ARN of the task definition that creates the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinitionArn")]
    public string? TaskDefinitionArn { get; init; }

    /// <summary>
    /// The version counter for the task. Every time a task experiences a change that starts a CloudWatch event, the version counter is incremented. If you replicate your Amazon ECS task state with CloudWatch Events, you can compare the version of a task reported by the Amazon ECS API actions with the version reported in CloudWatch Events for the task (inside the detail object) to verify that the version in your event stream is current.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeralStorage")]
    public EphemeralStorage? EphemeralStorage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fargateEphemeralStorage")]
    public TaskEphemeralStorage? FargateEphemeralStorage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustedExecutionSummary")]
    public TrustedExecutionSummary? TrustedExecutionSummary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attachments.ValueEquals(other.Attachments)
            && Attributes.ValueEquals(other.Attributes)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && CapacityProviderName.ValueEquals(other.CapacityProviderName)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && Connectivity.ValueEquals(other.Connectivity)
            && ConnectivityAt.ValueEquals(other.ConnectivityAt)
            && ContainerInstanceArn.ValueEquals(other.ContainerInstanceArn)
            && Containers.ValueEquals(other.Containers)
            && Cpu.ValueEquals(other.Cpu)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && DesiredStatus.ValueEquals(other.DesiredStatus)
            && EnableExecuteCommand.ValueEquals(other.EnableExecuteCommand)
            && ExecutionStoppedAt.ValueEquals(other.ExecutionStoppedAt)
            && Group.ValueEquals(other.Group)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && InferenceAccelerators.ValueEquals(other.InferenceAccelerators)
            && LastStatus.ValueEquals(other.LastStatus)
            && LaunchType.ValueEquals(other.LaunchType)
            && Memory.ValueEquals(other.Memory)
            && Overrides.ValueEquals(other.Overrides)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && PlatformFamily.ValueEquals(other.PlatformFamily)
            && PullStartedAt.ValueEquals(other.PullStartedAt)
            && PullStoppedAt.ValueEquals(other.PullStoppedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && StartedBy.ValueEquals(other.StartedBy)
            && StopCode.ValueEquals(other.StopCode)
            && StoppedAt.ValueEquals(other.StoppedAt)
            && StoppedReason.ValueEquals(other.StoppedReason)
            && StoppingAt.ValueEquals(other.StoppingAt)
            && Tags.ValueEquals(other.Tags)
            && TaskArn.ValueEquals(other.TaskArn)
            && TaskDefinitionArn.ValueEquals(other.TaskDefinitionArn)
            && Version.ValueEquals(other.Version)
            && EphemeralStorage.ValueEquals(other.EphemeralStorage)
            && FargateEphemeralStorage.ValueEquals(other.FargateEphemeralStorage)
            && TrustedExecutionSummary.ValueEquals(other.TrustedExecutionSummary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attachments);
        hash.AddValue(Attributes);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(CapacityProviderName);
        hash.AddValue(ClusterArn);
        hash.AddValue(Connectivity);
        hash.AddValue(ConnectivityAt);
        hash.AddValue(ContainerInstanceArn);
        hash.AddValue(Containers);
        hash.AddValue(Cpu);
        hash.AddValue(CreatedAt);
        hash.AddValue(DesiredStatus);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(ExecutionStoppedAt);
        hash.AddValue(Group);
        hash.AddValue(HealthStatus);
        hash.AddValue(InferenceAccelerators);
        hash.AddValue(LastStatus);
        hash.AddValue(LaunchType);
        hash.AddValue(Memory);
        hash.AddValue(Overrides);
        hash.AddValue(PlatformVersion);
        hash.AddValue(PlatformFamily);
        hash.AddValue(PullStartedAt);
        hash.AddValue(PullStoppedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(StartedBy);
        hash.AddValue(StopCode);
        hash.AddValue(StoppedAt);
        hash.AddValue(StoppedReason);
        hash.AddValue(StoppingAt);
        hash.AddValue(Tags);
        hash.AddValue(TaskArn);
        hash.AddValue(TaskDefinitionArn);
        hash.AddValue(Version);
        hash.AddValue(EphemeralStorage);
        hash.AddValue(FargateEphemeralStorage);
        hash.AddValue(TrustedExecutionSummary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
