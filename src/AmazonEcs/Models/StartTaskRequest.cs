using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record StartTaskRequest
{
    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the cluster where to start your task. If you do not specify a cluster, the default cluster is assumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster")]
    public string? Cluster { get; init; }

    /// <summary>
    /// The container instance IDs or full ARN entries for the container instances where you would like to place your task. You can specify up to 10 container instances.
    /// </summary>
    [JsonPropertyName("containerInstances")]
    public required IReadOnlyList<string> ContainerInstances
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether to use Amazon ECS managed tags for the task. For more information, see Tagging Your Amazon ECS Resources in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableECSManagedTags")]
    public bool? EnableEcsManagedTags { get; init; }

    /// <summary>
    /// Whether or not the execute command functionality is turned on for the task. If true, this turns on the execute command functionality on all containers in the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// The name of the task group to associate with the task. The default value is the family name of the task definition (for example, family:my-family-name).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrides")]
    public TaskOverride? Overrides { get; init; }

    /// <summary>
    /// Specifies whether to propagate the tags from the task definition or the service to the task. If no value is specified, the tags aren't propagated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsStartTaskRequest? PropagateTags { get; init; }

    /// <summary>
    /// This parameter is only used by Amazon ECS. It is not intended for use by customers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceId")]
    public string? ReferenceId { get; init; }

    /// <summary>
    /// An optional tag specified when a task is started. For example, if you automatically trigger a task to run a batch process job, you could apply a unique identifier for that job to your task with the startedBy parameter. You can then identify which tasks belong to that job by filtering the results of a ListTasks call with the startedBy value. Up to 36 letters (uppercase and lowercase), numbers, hyphens (-), forward slash (/), and underscores (_) are allowed. If a task is started by an Amazon ECS service, the startedBy parameter contains the deployment ID of the service that starts it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedBy")]
    public string? StartedBy { get; init; }

    /// <summary>
    /// The metadata that you apply to the task to help you categorize and organize them. Each tag consists of a key and an optional value, both of which you define. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed characters. Generally
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The family and revision (family:revision) or full ARN of the task definition to start. If a revision isn't specified, the latest ACTIVE revision is used.
    /// </summary>
    [JsonPropertyName("taskDefinition")]
    public required string TaskDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The details of the volume that was configuredAtLaunch. You can configure the size, volumeType, IOPS, throughput, snapshot and encryption in TaskManagedEBSVolumeConfiguration. The name of the volume must match the name from the task definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeConfigurations")]
    public IReadOnlyList<TaskVolumeConfiguration>? VolumeConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cluster.ValueEquals(other.Cluster)
            && ContainerInstances.ValueEquals(other.ContainerInstances)
            && EnableEcsManagedTags.ValueEquals(other.EnableEcsManagedTags)
            && EnableExecuteCommand.ValueEquals(other.EnableExecuteCommand)
            && Group.ValueEquals(other.Group)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && Overrides.ValueEquals(other.Overrides)
            && PropagateTags.ValueEquals(other.PropagateTags)
            && ReferenceId.ValueEquals(other.ReferenceId)
            && StartedBy.ValueEquals(other.StartedBy)
            && Tags.ValueEquals(other.Tags)
            && TaskDefinition.ValueEquals(other.TaskDefinition)
            && VolumeConfigurations.ValueEquals(other.VolumeConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cluster);
        hash.AddValue(ContainerInstances);
        hash.AddValue(EnableEcsManagedTags);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(Group);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(Overrides);
        hash.AddValue(PropagateTags);
        hash.AddValue(ReferenceId);
        hash.AddValue(StartedBy);
        hash.AddValue(Tags);
        hash.AddValue(TaskDefinition);
        hash.AddValue(VolumeConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
