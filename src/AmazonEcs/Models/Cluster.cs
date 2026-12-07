using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record Cluster
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the cluster. For more information about the ARN format, see Amazon Resource Name (ARN) in the Amazon ECS Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// A user-generated string that you use to identify your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterName")]
    public string? ClusterName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public ClusterConfiguration? Configuration { get; init; }

    /// <summary>
    /// The status of the cluster. The following are the possible states that are returned. ACTIVE The cluster is ready to accept tasks and if applicable you can register container instances with the cluster. PROVISIONING The cluster has capacity providers that are associated with it and the resources needed for the capacity provider are being created. DEPROVISIONING The cluster has capacity providers that are associated with it and the resources needed for the capacity provider are being deleted. FAILED The cluster has capacity providers that are associated with it and the resources needed for the ca
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The number of container instances registered into the cluster. This includes container instances in both ACTIVE and DRAINING status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredContainerInstancesCount")]
    public int? RegisteredContainerInstancesCount { get; init; }

    /// <summary>
    /// The number of tasks in the cluster that are in the RUNNING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runningTasksCount")]
    public int? RunningTasksCount { get; init; }

    /// <summary>
    /// The number of tasks in the cluster that are in the PENDING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingTasksCount")]
    public int? PendingTasksCount { get; init; }

    /// <summary>
    /// The number of services that are running on the cluster in an ACTIVE state. You can view these services with ListServices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activeServicesCount")]
    public int? ActiveServicesCount { get; init; }

    /// <summary>
    /// Additional information about your clusters that are separated by launch type. They include the following: runningEC2TasksCount RunningFargateTasksCount pendingEC2TasksCount pendingFargateTasksCount activeEC2ServiceCount activeFargateServiceCount drainingEC2ServiceCount drainingFargateServiceCount
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statistics")]
    public IReadOnlyList<KeyValuePairModel>? Statistics { get; init; }

    /// <summary>
    /// The metadata that you apply to the cluster to help you categorize and organize them. Each tag consists of a key and an optional value. You define both. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed characters. Generally allowe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The settings for the cluster. This parameter indicates whether CloudWatch Container Insights is on or off for a cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public IReadOnlyList<ClusterSetting>? Settings { get; init; }

    /// <summary>
    /// The capacity providers associated with the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviders")]
    public IReadOnlyList<string>? CapacityProviders { get; init; }

    /// <summary>
    /// The default capacity provider strategy for the cluster. When services or tasks are run in the cluster with no launch type or capacity provider strategy specified, the default capacity provider strategy is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultCapacityProviderStrategy")]
    public IReadOnlyList<CapacityProviderStrategyItem>? DefaultCapacityProviderStrategy { get; init; }

    /// <summary>
    /// The resources attached to a cluster. When using a capacity provider with a cluster, the capacity provider and associated resources are returned as cluster attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public IReadOnlyList<Attachment>? Attachments { get; init; }

    /// <summary>
    /// The status of the capacity providers associated with the cluster. The following are the states that are returned. UPDATE_IN_PROGRESS The available capacity providers for the cluster are updating. UPDATE_COMPLETE The capacity providers have successfully updated. UPDATE_FAILED The capacity provider updates failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachmentsStatus")]
    public string? AttachmentsStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceConnectDefaults")]
    public ClusterServiceConnectDefaults? ServiceConnectDefaults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Cluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterArn.ValueEquals(other.ClusterArn)
            && ClusterName.ValueEquals(other.ClusterName)
            && Configuration.ValueEquals(other.Configuration)
            && Status.ValueEquals(other.Status)
            && RegisteredContainerInstancesCount.ValueEquals(other.RegisteredContainerInstancesCount)
            && RunningTasksCount.ValueEquals(other.RunningTasksCount)
            && PendingTasksCount.ValueEquals(other.PendingTasksCount)
            && ActiveServicesCount.ValueEquals(other.ActiveServicesCount)
            && Statistics.ValueEquals(other.Statistics)
            && Tags.ValueEquals(other.Tags)
            && Settings.ValueEquals(other.Settings)
            && CapacityProviders.ValueEquals(other.CapacityProviders)
            && DefaultCapacityProviderStrategy.ValueEquals(other.DefaultCapacityProviderStrategy)
            && Attachments.ValueEquals(other.Attachments)
            && AttachmentsStatus.ValueEquals(other.AttachmentsStatus)
            && ServiceConnectDefaults.ValueEquals(other.ServiceConnectDefaults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterArn);
        hash.AddValue(ClusterName);
        hash.AddValue(Configuration);
        hash.AddValue(Status);
        hash.AddValue(RegisteredContainerInstancesCount);
        hash.AddValue(RunningTasksCount);
        hash.AddValue(PendingTasksCount);
        hash.AddValue(ActiveServicesCount);
        hash.AddValue(Statistics);
        hash.AddValue(Tags);
        hash.AddValue(Settings);
        hash.AddValue(CapacityProviders);
        hash.AddValue(DefaultCapacityProviderStrategy);
        hash.AddValue(Attachments);
        hash.AddValue(AttachmentsStatus);
        hash.AddValue(ServiceConnectDefaults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
