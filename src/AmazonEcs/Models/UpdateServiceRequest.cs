using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record UpdateServiceRequest
{
    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the cluster that your service runs on. If you do not specify a cluster, the default cluster is assumed. You can't change the cluster name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster")]
    public string? Cluster { get; init; }

    /// <summary>
    /// The name of the service to update.
    /// </summary>
    [JsonPropertyName("service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of instantiations of the task to place and keep running in your service. This parameter doesn't trigger a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("desiredCount")]
    public int? DesiredCount { get; init; }

    /// <summary>
    /// The family and revision (family:revision) or full ARN of the task definition to run in your service. If a revision is not specified, the latest ACTIVE revision is used. If you modify the task definition with UpdateService, Amazon ECS spawns a task with the new version of the task definition and then stops an old task after the new version is running. This parameter triggers a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinition")]
    public string? TaskDefinition { get; init; }

    /// <summary>
    /// The details of a capacity provider strategy. You can set a capacity provider when you create a cluster, run a task, or update a service. If you want to use Amazon ECS Managed Instances, you must use the capacityProviderStrategy request parameter. When you use Fargate, the capacity providers are FARGATE or FARGATE_SPOT. When you use Amazon EC2, the capacity providers are Auto Scaling groups. You can change capacity providers for rolling deployments and blue/green deployments. The following list provides the valid transitions: Update the Fargate launch type to an Auto Scaling group capacity prov
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderStrategy")]
    public IReadOnlyList<CapacityProviderStrategyItem>? CapacityProviderStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfiguration")]
    public DeploymentConfiguration? DeploymentConfiguration { get; init; }

    /// <summary>
    /// Indicates whether to use Availability Zone rebalancing for the service. For more information, see Balancing an Amazon ECS service across Availability Zones in the Amazon Elastic Container Service Developer Guide . The default behavior of AvailabilityZoneRebalancing differs between create and update requests: For create service requests, when no value is specified for AvailabilityZoneRebalancing, Amazon ECS defaults the value to ENABLED. For update service requests, when no value is specified for AvailabilityZoneRebalancing, Amazon ECS defaults to the existing service’s AvailabilityZoneRebalanc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availabilityZoneRebalancing")]
    public AvailabilityZoneRebalancing? AvailabilityZoneRebalancing { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// An array of task placement constraint objects to update the service to use. If no value is specified, the existing placement constraints for the service will remain unchanged. If this value is specified, it will override any existing placement constraints defined for the service. To remove all existing placement constraints, specify an empty array. You can specify a maximum of 10 constraints for each task. This limit includes constraints in the task definition and those specified at runtime. This parameter doesn't trigger a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("placementConstraints")]
    public IReadOnlyList<PlacementConstraint>? PlacementConstraints { get; init; }

    /// <summary>
    /// The task placement strategy objects to update the service to use. If no value is specified, the existing placement strategy for the service will remain unchanged. If this value is specified, it will override the existing placement strategy defined for the service. To remove an existing placement strategy, specify an empty object. You can specify a maximum of five strategy rules for each service. This parameter doesn't trigger a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("placementStrategy")]
    public IReadOnlyList<PlacementStrategy>? PlacementStrategy { get; init; }

    /// <summary>
    /// The platform version that your tasks in the service run on. A platform version is only specified for tasks using the Fargate launch type. If a platform version is not specified, the LATEST platform version is used. For more information, see Fargate Platform Versions in the Amazon Elastic Container Service Developer Guide. This parameter triggers a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// Determines whether to force a new deployment of the service. By default, deployments aren't forced. You can use this option to start a new deployment with no service definition changes. For example, you can update a service's tasks to use a newer Docker image with the same image/tag combination (my_image:latest) or to roll Fargate tasks onto a newer platform version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forceNewDeployment")]
    public bool? ForceNewDeployment { get; init; }

    /// <summary>
    /// The period of time, in seconds, that the Amazon ECS service scheduler ignores unhealthy Elastic Load Balancing, VPC Lattice, and container health checks after a task has first started. If you don't specify a health check grace period value, the default value of 0 is used. If you don't use any of the health checks, then healthCheckGracePeriodSeconds is unused. If your service's tasks take a while to start and respond to health checks, you can specify a health check grace period of up to 2,147,483,647 seconds (about 69 years). During that time, the Amazon ECS service scheduler ignores health che
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthCheckGracePeriodSeconds")]
    public int? HealthCheckGracePeriodSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentController")]
    public DeploymentController? DeploymentController { get; init; }

    /// <summary>
    /// If true, this enables execute command functionality on all task containers. If you do not want to override the value that was set when the service was created, you can set this to null when performing this action. This parameter doesn't trigger a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// Determines whether to turn on Amazon ECS managed tags for the tasks in the service. For more information, see Tagging Your Amazon ECS Resources in the Amazon Elastic Container Service Developer Guide. Only tasks launched after the update will reflect the update. To update the tags on all tasks, set forceNewDeployment to true, so that Amazon ECS starts new tasks with the updated tags. This parameter doesn't trigger a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableECSManagedTags")]
    public bool? EnableEcsManagedTags { get; init; }

    /// <summary>
    /// You must have a service-linked role when you update this property A list of Elastic Load Balancing load balancer objects. It contains the load balancer name, the container name, and the container port to access from the load balancer. The container name is as it appears in a container definition. When you add, update, or remove a load balancer configuration, Amazon ECS starts new tasks with the updated Elastic Load Balancing configuration, and then stops the old tasks when the new tasks are running. For services that use rolling updates, you can add, update, or remove Elastic Load Balancing ta
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancers")]
    public IReadOnlyList<LoadBalancer>? LoadBalancers { get; init; }

    /// <summary>
    /// Determines whether to propagate the tags from the task definition or the service to the task. If no value is specified, the tags aren't propagated. Only tasks launched after the update will reflect the update. To update the tags on all tasks, set forceNewDeployment to true, so that Amazon ECS starts new tasks with the updated tags. This parameter doesn't trigger a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsUpdateServiceRequest? PropagateTags { get; init; }

    /// <summary>
    /// You must have a service-linked role when you update this property. For more information about the role see the CreateService request parameter role . The details for the service discovery registries to assign to this service. For more information, see Service Discovery. When you add, update, or remove the service registries configuration, Amazon ECS starts new tasks with the updated service registries configuration, and then stops the old tasks when the new tasks are running. You can remove existing serviceRegistries by passing an empty list. This parameter triggers a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRegistries")]
    public IReadOnlyList<ServiceRegistry>? ServiceRegistries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceConnectConfiguration")]
    public ServiceConnectConfiguration? ServiceConnectConfiguration { get; init; }

    /// <summary>
    /// The details of the volume that was configuredAtLaunch. You can configure the size, volumeType, IOPS, throughput, snapshot and encryption in ServiceManagedEBSVolumeConfiguration. The name of the volume must match the name from the task definition. If set to null, no new deployment is triggered. Otherwise, if this configuration differs from the existing one, it triggers a new deployment. This parameter triggers a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeConfigurations")]
    public IReadOnlyList<ServiceVolumeConfiguration>? VolumeConfigurations { get; init; }

    /// <summary>
    /// An object representing the VPC Lattice configuration for the service being updated. This parameter triggers a new service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcLatticeConfigurations")]
    public IReadOnlyList<VpcLatticeConfiguration>? VpcLatticeConfigurations { get; init; }

    /// <summary>
    /// The updated set of gateway connectors that connect the service to a gateway ingress path. A service supports no more than one gateway connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayConnectors")]
    public IReadOnlyList<GatewayConnector>? GatewayConnectors { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitoring")]
    public MonitoringConfiguration? Monitoring { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateServiceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cluster.ValueEquals(other.Cluster)
            && Service.ValueEquals(other.Service)
            && DesiredCount.ValueEquals(other.DesiredCount)
            && TaskDefinition.ValueEquals(other.TaskDefinition)
            && CapacityProviderStrategy.ValueEquals(other.CapacityProviderStrategy)
            && DeploymentConfiguration.ValueEquals(other.DeploymentConfiguration)
            && AvailabilityZoneRebalancing.ValueEquals(other.AvailabilityZoneRebalancing)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && PlacementConstraints.ValueEquals(other.PlacementConstraints)
            && PlacementStrategy.ValueEquals(other.PlacementStrategy)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && ForceNewDeployment.ValueEquals(other.ForceNewDeployment)
            && HealthCheckGracePeriodSeconds.ValueEquals(other.HealthCheckGracePeriodSeconds)
            && DeploymentController.ValueEquals(other.DeploymentController)
            && EnableExecuteCommand.ValueEquals(other.EnableExecuteCommand)
            && EnableEcsManagedTags.ValueEquals(other.EnableEcsManagedTags)
            && LoadBalancers.ValueEquals(other.LoadBalancers)
            && PropagateTags.ValueEquals(other.PropagateTags)
            && ServiceRegistries.ValueEquals(other.ServiceRegistries)
            && ServiceConnectConfiguration.ValueEquals(other.ServiceConnectConfiguration)
            && VolumeConfigurations.ValueEquals(other.VolumeConfigurations)
            && VpcLatticeConfigurations.ValueEquals(other.VpcLatticeConfigurations)
            && GatewayConnectors.ValueEquals(other.GatewayConnectors)
            && Monitoring.ValueEquals(other.Monitoring)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cluster);
        hash.AddValue(Service);
        hash.AddValue(DesiredCount);
        hash.AddValue(TaskDefinition);
        hash.AddValue(CapacityProviderStrategy);
        hash.AddValue(DeploymentConfiguration);
        hash.AddValue(AvailabilityZoneRebalancing);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(PlacementConstraints);
        hash.AddValue(PlacementStrategy);
        hash.AddValue(PlatformVersion);
        hash.AddValue(ForceNewDeployment);
        hash.AddValue(HealthCheckGracePeriodSeconds);
        hash.AddValue(DeploymentController);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(EnableEcsManagedTags);
        hash.AddValue(LoadBalancers);
        hash.AddValue(PropagateTags);
        hash.AddValue(ServiceRegistries);
        hash.AddValue(ServiceConnectConfiguration);
        hash.AddValue(VolumeConfigurations);
        hash.AddValue(VpcLatticeConfigurations);
        hash.AddValue(GatewayConnectors);
        hash.AddValue(Monitoring);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
