using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record Deployment
{
    /// <summary>
    /// The ID of the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The status of the deployment. The following describes each state. PRIMARY The most recent deployment of a service. ACTIVE A service deployment that still has running tasks, but are in the process of being replaced with a new PRIMARY deployment. INACTIVE A deployment that has been completely replaced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The most recent task definition that was specified for the tasks in the service to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinition")]
    public string? TaskDefinition { get; init; }

    /// <summary>
    /// The most recent desired count of tasks that was specified for the service to deploy or maintain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("desiredCount")]
    public int? DesiredCount { get; init; }

    /// <summary>
    /// The number of tasks in the deployment that are in the PENDING status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingCount")]
    public int? PendingCount { get; init; }

    /// <summary>
    /// The number of tasks in the deployment that are in the RUNNING status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningCount")]
    public int? RunningCount { get; init; }

    /// <summary>
    /// The number of consecutively failed tasks in the deployment. A task is considered a failure if the service scheduler can't launch the task, the task doesn't transition to a RUNNING state, or if it fails any of its defined health checks and is stopped. Once a service deployment has one or more successfully running tasks, the failed task count resets to zero and stops being evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedTasks")]
    public int? FailedTasks { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the service deployment was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the service deployment was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The capacity provider strategy that the deployment is using.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderStrategy")]
    public IReadOnlyList<CapacityProviderStrategyItem>? CapacityProviderStrategy { get; init; }

    /// <summary>
    /// The launch type the tasks in the service are using. For more information, see Amazon ECS Launch Types in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchType")]
    public LaunchTypeDeployment? LaunchType { get; init; }

    /// <summary>
    /// The platform version that your tasks in the service run on. A platform version is only specified for tasks using the Fargate launch type. If one isn't specified, the LATEST platform version is used. For more information, see Fargate Platform Versions in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// The operating system that your tasks in the service, or tasks are running on. A platform family is specified only for tasks using the Fargate launch type. All tasks that run as part of this service must use the same platformFamily value as the service, for example, LINUX..
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFamily")]
    public string? PlatformFamily { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The rolloutState of a service is only returned for services that use the rolling update (ECS) deployment type that aren't behind a Classic Load Balancer. The rollout state of the deployment. When a service deployment is started, it begins in an IN_PROGRESS state. When the service reaches a steady state, the deployment transitions to a COMPLETED state. If the service fails to reach a steady state and circuit breaker is turned on, the deployment transitions to a FAILED state. A deployment in FAILED state doesn't launch any new tasks. For more information, see DeploymentCircuitBreaker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rolloutState")]
    public RolloutState? RolloutState { get; init; }

    /// <summary>
    /// A description of the rollout state of a deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rolloutStateReason")]
    public string? RolloutStateReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceConnectConfiguration")]
    public ServiceConnectConfiguration? ServiceConnectConfiguration { get; init; }

    /// <summary>
    /// The list of Service Connect resources that are associated with this deployment. Each list entry maps a discovery name to a Cloud Map service name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceConnectResources")]
    public IReadOnlyList<ServiceConnectServiceResource>? ServiceConnectResources { get; init; }

    /// <summary>
    /// The details of the volume that was configuredAtLaunch. You can configure different settings like the size, throughput, volumeType, and ecryption in ServiceManagedEBSVolumeConfiguration. The name of the volume must match the name from the task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeConfigurations")]
    public IReadOnlyList<ServiceVolumeConfiguration>? VolumeConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fargateEphemeralStorage")]
    public DeploymentEphemeralStorage? FargateEphemeralStorage { get; init; }

    /// <summary>
    /// The VPC Lattice configuration for the service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcLatticeConfigurations")]
    public IReadOnlyList<VpcLatticeConfiguration>? VpcLatticeConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Deployment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && TaskDefinition.ValueEquals(other.TaskDefinition)
            && DesiredCount.ValueEquals(other.DesiredCount)
            && PendingCount.ValueEquals(other.PendingCount)
            && RunningCount.ValueEquals(other.RunningCount)
            && FailedTasks.ValueEquals(other.FailedTasks)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && CapacityProviderStrategy.ValueEquals(other.CapacityProviderStrategy)
            && LaunchType.ValueEquals(other.LaunchType)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && PlatformFamily.ValueEquals(other.PlatformFamily)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && RolloutState.ValueEquals(other.RolloutState)
            && RolloutStateReason.ValueEquals(other.RolloutStateReason)
            && ServiceConnectConfiguration.ValueEquals(other.ServiceConnectConfiguration)
            && ServiceConnectResources.ValueEquals(other.ServiceConnectResources)
            && VolumeConfigurations.ValueEquals(other.VolumeConfigurations)
            && FargateEphemeralStorage.ValueEquals(other.FargateEphemeralStorage)
            && VpcLatticeConfigurations.ValueEquals(other.VpcLatticeConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(TaskDefinition);
        hash.AddValue(DesiredCount);
        hash.AddValue(PendingCount);
        hash.AddValue(RunningCount);
        hash.AddValue(FailedTasks);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(CapacityProviderStrategy);
        hash.AddValue(LaunchType);
        hash.AddValue(PlatformVersion);
        hash.AddValue(PlatformFamily);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(RolloutState);
        hash.AddValue(RolloutStateReason);
        hash.AddValue(ServiceConnectConfiguration);
        hash.AddValue(ServiceConnectResources);
        hash.AddValue(VolumeConfigurations);
        hash.AddValue(FargateEphemeralStorage);
        hash.AddValue(VpcLatticeConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
