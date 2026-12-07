using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ServiceRevision
{
    /// <summary>
    /// The ARN of the service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRevisionArn")]
    public string? ServiceRevisionArn { get; init; }

    /// <summary>
    /// The ARN of the service for the service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceArn")]
    public string? ServiceArn { get; init; }

    /// <summary>
    /// The ARN of the cluster that hosts the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The task definition the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDefinition")]
    public string? TaskDefinition { get; init; }

    /// <summary>
    /// The capacity provider strategy the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviderStrategy")]
    public IReadOnlyList<CapacityProviderStrategyItem>? CapacityProviderStrategy { get; init; }

    /// <summary>
    /// The launch type the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchType")]
    public LaunchTypeAmazonEc2ContainerServiceOperationsApi? LaunchType { get; init; }

    /// <summary>
    /// For the Fargate launch type, the platform version the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformVersion")]
    public string? PlatformVersion { get; init; }

    /// <summary>
    /// The platform family the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFamily")]
    public string? PlatformFamily { get; init; }

    /// <summary>
    /// The load balancers the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancers")]
    public IReadOnlyList<LoadBalancer>? LoadBalancers { get; init; }

    /// <summary>
    /// The service registries (for Service Discovery) the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRegistries")]
    public IReadOnlyList<ServiceRegistry>? ServiceRegistries { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The container images the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerImages")]
    public IReadOnlyList<ContainerImage>? ContainerImages { get; init; }

    /// <summary>
    /// Indicates whether Runtime Monitoring is turned on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardDutyEnabled")]
    public bool? GuardDutyEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceConnectConfiguration")]
    public ServiceConnectConfiguration? ServiceConnectConfiguration { get; init; }

    /// <summary>
    /// The volumes that are configured at deployment that the service revision uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeConfigurations")]
    public IReadOnlyList<ServiceVolumeConfiguration>? VolumeConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fargateEphemeralStorage")]
    public DeploymentEphemeralStorage? FargateEphemeralStorage { get; init; }

    /// <summary>
    /// The time that the service revision was created. The format is yyyy-mm-dd HH:mm:ss.SSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The VPC Lattice configuration for the service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcLatticeConfigurations")]
    public IReadOnlyList<VpcLatticeConfiguration>? VpcLatticeConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedConfiguration")]
    public ResolvedConfiguration? ResolvedConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ecsManagedResources")]
    public EcsManagedResources? EcsManagedResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrides")]
    public ServiceRevisionOverrides? Overrides { get; init; }

    /// <summary>
    /// The gateway connectors that are associated with the service revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayConnectors")]
    public IReadOnlyList<GatewayConnector>? GatewayConnectors { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitoring")]
    public MonitoringConfiguration? Monitoring { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceRevision? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceRevisionArn.ValueEquals(other.ServiceRevisionArn)
            && ServiceArn.ValueEquals(other.ServiceArn)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && TaskDefinition.ValueEquals(other.TaskDefinition)
            && CapacityProviderStrategy.ValueEquals(other.CapacityProviderStrategy)
            && LaunchType.ValueEquals(other.LaunchType)
            && PlatformVersion.ValueEquals(other.PlatformVersion)
            && PlatformFamily.ValueEquals(other.PlatformFamily)
            && LoadBalancers.ValueEquals(other.LoadBalancers)
            && ServiceRegistries.ValueEquals(other.ServiceRegistries)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && ContainerImages.ValueEquals(other.ContainerImages)
            && GuardDutyEnabled.ValueEquals(other.GuardDutyEnabled)
            && ServiceConnectConfiguration.ValueEquals(other.ServiceConnectConfiguration)
            && VolumeConfigurations.ValueEquals(other.VolumeConfigurations)
            && FargateEphemeralStorage.ValueEquals(other.FargateEphemeralStorage)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && VpcLatticeConfigurations.ValueEquals(other.VpcLatticeConfigurations)
            && ResolvedConfiguration.ValueEquals(other.ResolvedConfiguration)
            && EcsManagedResources.ValueEquals(other.EcsManagedResources)
            && Overrides.ValueEquals(other.Overrides)
            && GatewayConnectors.ValueEquals(other.GatewayConnectors)
            && Monitoring.ValueEquals(other.Monitoring)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceRevisionArn);
        hash.AddValue(ServiceArn);
        hash.AddValue(ClusterArn);
        hash.AddValue(TaskDefinition);
        hash.AddValue(CapacityProviderStrategy);
        hash.AddValue(LaunchType);
        hash.AddValue(PlatformVersion);
        hash.AddValue(PlatformFamily);
        hash.AddValue(LoadBalancers);
        hash.AddValue(ServiceRegistries);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(ContainerImages);
        hash.AddValue(GuardDutyEnabled);
        hash.AddValue(ServiceConnectConfiguration);
        hash.AddValue(VolumeConfigurations);
        hash.AddValue(FargateEphemeralStorage);
        hash.AddValue(CreatedAt);
        hash.AddValue(VpcLatticeConfigurations);
        hash.AddValue(ResolvedConfiguration);
        hash.AddValue(EcsManagedResources);
        hash.AddValue(Overrides);
        hash.AddValue(GatewayConnectors);
        hash.AddValue(Monitoring);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
