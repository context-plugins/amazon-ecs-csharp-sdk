using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record Service
{
    /// <summary>
    /// The ARN that identifies the service. For more information about the ARN format, see Amazon Resource Name (ARN) in the Amazon ECS Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceArn")]
    public string? ServiceArn { get; init; }

    /// <summary>
    /// The name of your service. Up to 255 letters (uppercase and lowercase), numbers, underscores, and hyphens are allowed. Service names must be unique within a cluster. However, you can have similarly named services in multiple clusters within a Region or across multiple Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceName")]
    public string? ServiceName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster that hosts the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// A list of Elastic Load Balancing load balancer objects. It contains the load balancer name, the container name, and the container port to access from the load balancer. The container name is as it appears in a container definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancers")]
    public IReadOnlyList<LoadBalancer>? LoadBalancers { get; init; }

    /// <summary>
    /// The details for the service discovery registries to assign to this service. For more information, see Service Discovery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRegistries")]
    public IReadOnlyList<ServiceRegistry>? ServiceRegistries { get; init; }

    /// <summary>
    /// The status of the service. The valid values are ACTIVE, DRAINING, or INACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The desired number of instantiations of the task definition to keep running on the service. This value is specified when the service is created with CreateService , and it can be modified with UpdateService.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("desiredCount")]
    public int? DesiredCount { get; init; }

    /// <summary>
    /// The number of tasks in the cluster that are in the RUNNING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningCount")]
    public int? RunningCount { get; init; }

    /// <summary>
    /// The number of tasks in the cluster that are in the PENDING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingCount")]
    public int? PendingCount { get; init; }

    /// <summary>
    /// The launch type the service is using. When using the DescribeServices API, this field is omitted if the service was created using a capacity provider strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchType")]
    public LaunchTypeService? LaunchType { get; init; }

    /// <summary>
    /// The capacity provider strategy the service uses. When using the DescribeServices API, this field is omitted if the service was created using a launch type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderStrategy")]
    public IReadOnlyList<CapacityProviderStrategyItem>? CapacityProviderStrategy { get; init; }

    /// <summary>
    /// The platform version to run your service on. A platform version is only specified for tasks that are hosted on Fargate. If one isn't specified, the LATEST platform version is used. For more information, see Fargate Platform Versions in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// The operating system that your tasks in the service run on. A platform family is specified only for tasks using the Fargate launch type. All tasks that run as part of this service must use the same platformFamily value as the service (for example, LINUX).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFamily")]
    public string? PlatformFamily { get; init; }

    /// <summary>
    /// The task definition to use for tasks in the service. This value is specified when the service is created with CreateService, and it can be modified with UpdateService.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinition")]
    public string? TaskDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfiguration")]
    public DeploymentConfiguration? DeploymentConfiguration { get; init; }

    /// <summary>
    /// Information about a set of Amazon ECS tasks in either an CodeDeploy or an EXTERNAL deployment. An Amazon ECS task set includes details such as the desired number of tasks, how many tasks are running, and whether the task set serves production traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskSets")]
    public IReadOnlyList<TaskSet>? TaskSets { get; init; }

    /// <summary>
    /// The current state of deployments for the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deployments")]
    public IReadOnlyList<Deployment>? Deployments { get; init; }

    /// <summary>
    /// The ARN of the IAM role that's associated with the service. It allows the Amazon ECS container agent to register container instances with an Elastic Load Balancing load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The event stream for your service. A maximum of 100 of the latest events are displayed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events")]
    public IReadOnlyList<ServiceEvent>? Events { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the service was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The ARN of the current service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentServiceDeployment")]
    public string? CurrentServiceDeployment { get; init; }

    /// <summary>
    /// The list of the service revisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentServiceRevisions")]
    public IReadOnlyList<ServiceCurrentRevisionSummary>? CurrentServiceRevisions { get; init; }

    /// <summary>
    /// The placement constraints for the tasks in the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("placementConstraints")]
    public IReadOnlyList<PlacementConstraint>? PlacementConstraints { get; init; }

    /// <summary>
    /// The placement strategy that determines how tasks for the service are placed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("placementStrategy")]
    public IReadOnlyList<PlacementStrategy>? PlacementStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The period of time, in seconds, that the Amazon ECS service scheduler ignores unhealthy Elastic Load Balancing, VPC Lattice, and container health checks after a task has first started. If your service has more running tasks than desired, unhealthy tasks in the grace period might be stopped to reach the desired count.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckGracePeriodSeconds")]
    public int? HealthCheckGracePeriodSeconds { get; init; }

    /// <summary>
    /// The scheduling strategy to use for the service. For more information, see Services. There are two service scheduler strategies available. REPLICA-The replica scheduling strategy places and maintains the desired number of tasks across your cluster. By default, the service scheduler spreads tasks across Availability Zones. You can use task placement strategies and constraints to customize task placement decisions. DAEMON-The daemon scheduling strategy deploys exactly one task on each active container instance. This task meets all of the task placement constraints that you specify in your cluster
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingStrategy")]
    public SchedulingStrategyService? SchedulingStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentController")]
    public DeploymentController? DeploymentController { get; init; }

    /// <summary>
    /// The metadata that you apply to the service to help you categorize and organize them. Each tag consists of a key and an optional value. You define bot the key and value. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The principal that created the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Determines whether to use Amazon ECS managed tags for the tasks in the service. For more information, see Tagging Your Amazon ECS Resources in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableECSManagedTags")]
    public bool? EnableEcsManagedTags { get; init; }

    /// <summary>
    /// Determines whether to propagate the tags from the task definition or the service to the task. If no value is specified, the tags aren't propagated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsService? PropagateTags { get; init; }

    /// <summary>
    /// Determines whether the execute command functionality is turned on for the service. If true, the execute command functionality is turned on for all containers in tasks as part of the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// Indicates whether to use Availability Zone rebalancing for the service. For more information, see Balancing an Amazon ECS service across Availability Zones in the Amazon Elastic Container Service Developer Guide . The default behavior of AvailabilityZoneRebalancing differs between create and update requests: For create service requests, when no value is specified for AvailabilityZoneRebalancing, Amazon ECS defaults the value to ENABLED. For update service requests, when no value is specified for AvailabilityZoneRebalancing, Amazon ECS defaults to the existing service’s AvailabilityZoneRebalanc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availabilityZoneRebalancing")]
    public AvailabilityZoneRebalancing? AvailabilityZoneRebalancing { get; init; }

    /// <summary>
    /// Identifies whether an ECS Service is an Express Service managed by ECS, or managed by the customer. The valid values are ECS and CUSTOMER
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceManagementType")]
    public ResourceManagementType? ResourceManagementType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Service? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceArn.ValueEquals(other.ServiceArn)
            && ServiceName.ValueEquals(other.ServiceName)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && LoadBalancers.ValueEquals(other.LoadBalancers)
            && ServiceRegistries.ValueEquals(other.ServiceRegistries)
            && Status.ValueEquals(other.Status)
            && DesiredCount.ValueEquals(other.DesiredCount)
            && RunningCount.ValueEquals(other.RunningCount)
            && PendingCount.ValueEquals(other.PendingCount)
            && LaunchType.ValueEquals(other.LaunchType)
            && CapacityProviderStrategy.ValueEquals(other.CapacityProviderStrategy)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && PlatformFamily.ValueEquals(other.PlatformFamily)
            && TaskDefinition.ValueEquals(other.TaskDefinition)
            && DeploymentConfiguration.ValueEquals(other.DeploymentConfiguration)
            && TaskSets.ValueEquals(other.TaskSets)
            && Deployments.ValueEquals(other.Deployments)
            && RoleArn.ValueEquals(other.RoleArn)
            && Events.ValueEquals(other.Events)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CurrentServiceDeployment.ValueEquals(other.CurrentServiceDeployment)
            && CurrentServiceRevisions.ValueEquals(other.CurrentServiceRevisions)
            && PlacementConstraints.ValueEquals(other.PlacementConstraints)
            && PlacementStrategy.ValueEquals(other.PlacementStrategy)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && HealthCheckGracePeriodSeconds.ValueEquals(other.HealthCheckGracePeriodSeconds)
            && SchedulingStrategy.ValueEquals(other.SchedulingStrategy)
            && DeploymentController.ValueEquals(other.DeploymentController)
            && Tags.ValueEquals(other.Tags)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && EnableEcsManagedTags.ValueEquals(other.EnableEcsManagedTags)
            && PropagateTags.ValueEquals(other.PropagateTags)
            && EnableExecuteCommand.ValueEquals(other.EnableExecuteCommand)
            && AvailabilityZoneRebalancing.ValueEquals(other.AvailabilityZoneRebalancing)
            && ResourceManagementType.ValueEquals(other.ResourceManagementType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceArn);
        hash.AddValue(ServiceName);
        hash.AddValue(ClusterArn);
        hash.AddValue(LoadBalancers);
        hash.AddValue(ServiceRegistries);
        hash.AddValue(Status);
        hash.AddValue(DesiredCount);
        hash.AddValue(RunningCount);
        hash.AddValue(PendingCount);
        hash.AddValue(LaunchType);
        hash.AddValue(CapacityProviderStrategy);
        hash.AddValue(PlatformVersion);
        hash.AddValue(PlatformFamily);
        hash.AddValue(TaskDefinition);
        hash.AddValue(DeploymentConfiguration);
        hash.AddValue(TaskSets);
        hash.AddValue(Deployments);
        hash.AddValue(RoleArn);
        hash.AddValue(Events);
        hash.AddValue(CreatedAt);
        hash.AddValue(CurrentServiceDeployment);
        hash.AddValue(CurrentServiceRevisions);
        hash.AddValue(PlacementConstraints);
        hash.AddValue(PlacementStrategy);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(HealthCheckGracePeriodSeconds);
        hash.AddValue(SchedulingStrategy);
        hash.AddValue(DeploymentController);
        hash.AddValue(Tags);
        hash.AddValue(CreatedBy);
        hash.AddValue(EnableEcsManagedTags);
        hash.AddValue(PropagateTags);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(AvailabilityZoneRebalancing);
        hash.AddValue(ResourceManagementType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
