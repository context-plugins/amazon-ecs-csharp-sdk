using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ContainerInstance
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the container instance. For more information about the ARN format, see Amazon Resource Name (ARN) in the Amazon ECS Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerInstanceArn")]
    public string? ContainerInstanceArn { get; init; }

    /// <summary>
    /// The ID of the container instance. For Amazon EC2 instances, this value is the Amazon EC2 instance ID. For external instances, this value is the Amazon Web Services Systems Manager managed instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ec2InstanceId")]
    public string? Ec2InstanceId { get; init; }

    /// <summary>
    /// The capacity provider that's associated with the container instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderName")]
    public string? CapacityProviderName { get; init; }

    /// <summary>
    /// The version counter for the container instance. Every time a container instance experiences a change that triggers a CloudWatch event, the version counter is incremented. If you're replicating your Amazon ECS container instance state with CloudWatch Events, you can compare the version of a container instance reported by the Amazon ECS APIs with the version reported in CloudWatch Events for the container instance (inside the detail object) to verify that the version in your event stream is current.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionInfo")]
    public VersionInfo? VersionInfo { get; init; }

    /// <summary>
    /// For CPU and memory resource types, this parameter describes the remaining CPU and memory that wasn't already allocated to tasks and is therefore available for new tasks. For port resource types, this parameter describes the ports that were reserved by the Amazon ECS container agent (at instance registration time) and any task containers that have reserved port mappings on the host (with the host or bridge network mode). Any port that's not specified here is available for new tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("remainingResources")]
    public IReadOnlyList<Resource>? RemainingResources { get; init; }

    /// <summary>
    /// For CPU and memory resource types, this parameter describes the amount of each resource that was available on the container instance when the container agent registered it with Amazon ECS. This value represents the total amount of CPU and memory that can be allocated on this container instance to tasks. For port resource types, this parameter describes the ports that were reserved by the Amazon ECS container agent when it registered the container instance with Amazon ECS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredResources")]
    public IReadOnlyList<Resource>? RegisteredResources { get; init; }

    /// <summary>
    /// The status of the container instance. The valid values are REGISTERING, REGISTRATION_FAILED, ACTIVE, INACTIVE, DEREGISTERING, or DRAINING. If your account has opted in to the awsvpcTrunking account setting, then any newly registered container instance will transition to a REGISTERING status while the trunk elastic network interface is provisioned for the instance. If the registration fails, the instance will transition to a REGISTRATION_FAILED status. You can describe the container instance and see the reason for failure in the statusReason parameter. Once the container instance is terminated,
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The reason that the container instance reached its current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// This parameter returns true if the agent is connected to Amazon ECS. An instance with an agent that may be unhealthy or stopped return false. Only instances connected to an agent can accept task placement requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentConnected")]
    public bool? AgentConnected { get; init; }

    /// <summary>
    /// The number of tasks on the container instance that have a desired status (desiredStatus) of RUNNING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningTasksCount")]
    public int? RunningTasksCount { get; init; }

    /// <summary>
    /// The number of tasks on the container instance that are in the PENDING status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingTasksCount")]
    public int? PendingTasksCount { get; init; }

    /// <summary>
    /// The status of the most recent agent update. If an update wasn't ever requested, this value is NULL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentUpdateStatus")]
    public AgentUpdateStatus? AgentUpdateStatus { get; init; }

    /// <summary>
    /// The attributes set for the container instance, either by the Amazon ECS container agent at instance registration or manually with the PutAttributes operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyList<AttributeModel>? Attributes { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the container instance was registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredAt")]
    public DateTimeOffset? RegisteredAt { get; init; }

    /// <summary>
    /// The resources attached to a container instance, such as an elastic network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public IReadOnlyList<Attachment>? Attachments { get; init; }

    /// <summary>
    /// The metadata that you apply to the container instance to help you categorize and organize them. Each tag consists of a key and an optional value. You define both. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed characters. Gener
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthStatus")]
    public ContainerInstanceHealthStatus? HealthStatus { get; init; }

    /// <summary>
    /// The state of each GPU on the container instance, including its sharing mode and available memory. This field is present only for container instances that support GPU sharing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gpuDevices")]
    public IReadOnlyList<GpuDevice>? GpuDevices { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerInstanceArn.ValueEquals(other.ContainerInstanceArn)
            && Ec2InstanceId.ValueEquals(other.Ec2InstanceId)
            && CapacityProviderName.ValueEquals(other.CapacityProviderName)
            && Version.ValueEquals(other.Version)
            && VersionInfo.ValueEquals(other.VersionInfo)
            && RemainingResources.ValueEquals(other.RemainingResources)
            && RegisteredResources.ValueEquals(other.RegisteredResources)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && AgentConnected.ValueEquals(other.AgentConnected)
            && RunningTasksCount.ValueEquals(other.RunningTasksCount)
            && PendingTasksCount.ValueEquals(other.PendingTasksCount)
            && AgentUpdateStatus.ValueEquals(other.AgentUpdateStatus)
            && Attributes.ValueEquals(other.Attributes)
            && RegisteredAt.ValueEquals(other.RegisteredAt)
            && Attachments.ValueEquals(other.Attachments)
            && Tags.ValueEquals(other.Tags)
            && HealthStatus.ValueEquals(other.HealthStatus)
            && GpuDevices.ValueEquals(other.GpuDevices)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerInstanceArn);
        hash.AddValue(Ec2InstanceId);
        hash.AddValue(CapacityProviderName);
        hash.AddValue(Version);
        hash.AddValue(VersionInfo);
        hash.AddValue(RemainingResources);
        hash.AddValue(RegisteredResources);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(AgentConnected);
        hash.AddValue(RunningTasksCount);
        hash.AddValue(PendingTasksCount);
        hash.AddValue(AgentUpdateStatus);
        hash.AddValue(Attributes);
        hash.AddValue(RegisteredAt);
        hash.AddValue(Attachments);
        hash.AddValue(Tags);
        hash.AddValue(HealthStatus);
        hash.AddValue(GpuDevices);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
