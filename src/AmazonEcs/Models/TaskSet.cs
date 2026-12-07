using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record TaskSet
{
    /// <summary>
    /// The ID of the task set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the task set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskSetArn")]
    public string? TaskSetArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service the task set exists in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceArn")]
    public string? ServiceArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster that the service that hosts the task set exists in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The tag specified when a task set is started. If an CodeDeploy deployment created the task set, the startedBy parameter is CODE_DEPLOY. If an external deployment created the task set, the startedBy field isn't used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedBy")]
    public string? StartedBy { get; init; }

    /// <summary>
    /// The external ID associated with the task set. If an CodeDeploy deployment created a task set, the externalId parameter contains the CodeDeploy deployment ID. If a task set is created for an external deployment and is associated with a service discovery registry, the externalId parameter contains the ECS_TASK_SET_EXTERNAL_ID Cloud Map attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The status of the task set. The following describes each state. PRIMARY The task set is serving production traffic. ACTIVE The task set isn't serving production traffic. DRAINING The tasks in the task set are being stopped, and their corresponding targets are being deregistered from their target group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The task definition that the task set is using.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinition")]
    public string? TaskDefinition { get; init; }

    /// <summary>
    /// The computed desired count for the task set. This is calculated by multiplying the service's desiredCount by the task set's scale percentage. The result is always rounded up. For example, if the computed desired count is 1.2, it rounds up to 2 tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computedDesiredCount")]
    public int? ComputedDesiredCount { get; init; }

    /// <summary>
    /// The number of tasks in the task set that are in the PENDING status during a deployment. A task in the PENDING state is preparing to enter the RUNNING state. A task set enters the PENDING status when it launches for the first time or when it's restarted after being in the STOPPED state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingCount")]
    public int? PendingCount { get; init; }

    /// <summary>
    /// The number of tasks in the task set that are in the RUNNING status during a deployment. A task in the RUNNING state is running and ready for use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningCount")]
    public int? RunningCount { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task set was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task set was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The launch type the tasks in the task set are using. For more information, see Amazon ECS launch types in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchType")]
    public LaunchTypeTaskSet? LaunchType { get; init; }

    /// <summary>
    /// The capacity provider strategy that are associated with the task set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderStrategy")]
    public IReadOnlyList<CapacityProviderStrategyItem>? CapacityProviderStrategy { get; init; }

    /// <summary>
    /// The Fargate platform version where the tasks in the task set are running. A platform version is only specified for tasks run on Fargate. For more information, see Fargate platform versions in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// The operating system that your tasks in the set are running on. A platform family is specified only for tasks that use the Fargate launch type. All tasks in the set must have the same value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFamily")]
    public string? PlatformFamily { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// Details on a load balancer that are used with a task set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancers")]
    public IReadOnlyList<LoadBalancer>? LoadBalancers { get; init; }

    /// <summary>
    /// The details for the service discovery registries to assign to this task set. For more information, see Service discovery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRegistries")]
    public IReadOnlyList<ServiceRegistry>? ServiceRegistries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scale")]
    public Scale? Scale { get; init; }

    /// <summary>
    /// The stability status. This indicates whether the task set has reached a steady state. If the following conditions are met, the task set are in STEADY_STATE: The task runningCount is equal to the computedDesiredCount. The pendingCount is 0. There are no tasks that are running on container instances in the DRAINING status. All tasks are reporting a healthy status from the load balancers, service discovery, and container health checks. If any of those conditions aren't met, the stability status returns STABILIZING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stabilityStatus")]
    public StabilityStatus? StabilityStatus { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task set stability status was retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stabilityStatusAt")]
    public DateTimeOffset? StabilityStatusAt { get; init; }

    /// <summary>
    /// The metadata that you apply to the task set to help you categorize and organize them. Each tag consists of a key and an optional value. You define both. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed characters. Generally allow
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fargateEphemeralStorage")]
    public DeploymentEphemeralStorage? FargateEphemeralStorage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && TaskSetArn.ValueEquals(other.TaskSetArn)
            && ServiceArn.ValueEquals(other.ServiceArn)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && StartedBy.ValueEquals(other.StartedBy)
            && ExternalId.ValueEquals(other.ExternalId)
            && Status.ValueEquals(other.Status)
            && TaskDefinition.ValueEquals(other.TaskDefinition)
            && ComputedDesiredCount.ValueEquals(other.ComputedDesiredCount)
            && PendingCount.ValueEquals(other.PendingCount)
            && RunningCount.ValueEquals(other.RunningCount)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && LaunchType.ValueEquals(other.LaunchType)
            && CapacityProviderStrategy.ValueEquals(other.CapacityProviderStrategy)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && PlatformFamily.ValueEquals(other.PlatformFamily)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && LoadBalancers.ValueEquals(other.LoadBalancers)
            && ServiceRegistries.ValueEquals(other.ServiceRegistries)
            && Scale.ValueEquals(other.Scale)
            && StabilityStatus.ValueEquals(other.StabilityStatus)
            && StabilityStatusAt.ValueEquals(other.StabilityStatusAt)
            && Tags.ValueEquals(other.Tags)
            && FargateEphemeralStorage.ValueEquals(other.FargateEphemeralStorage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(TaskSetArn);
        hash.AddValue(ServiceArn);
        hash.AddValue(ClusterArn);
        hash.AddValue(StartedBy);
        hash.AddValue(ExternalId);
        hash.AddValue(Status);
        hash.AddValue(TaskDefinition);
        hash.AddValue(ComputedDesiredCount);
        hash.AddValue(PendingCount);
        hash.AddValue(RunningCount);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(LaunchType);
        hash.AddValue(CapacityProviderStrategy);
        hash.AddValue(PlatformVersion);
        hash.AddValue(PlatformFamily);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(LoadBalancers);
        hash.AddValue(ServiceRegistries);
        hash.AddValue(Scale);
        hash.AddValue(StabilityStatus);
        hash.AddValue(StabilityStatusAt);
        hash.AddValue(Tags);
        hash.AddValue(FargateEphemeralStorage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
