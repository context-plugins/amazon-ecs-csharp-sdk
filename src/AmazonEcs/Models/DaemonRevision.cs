using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DaemonRevision
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonRevisionArn")]
    public string? DaemonRevisionArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster that hosts the daemon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon for this revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonArn")]
    public string? DaemonArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon task definition used by this revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonTaskDefinitionArn")]
    public string? DaemonTaskDefinitionArn { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the daemon revision was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The container images used by the daemon revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerImages")]
    public IReadOnlyList<DaemonContainerImage>? ContainerImages { get; init; }

    /// <summary>
    /// Specifies whether tags are propagated from the daemon to the daemon tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsAmazonEc2ContainerServiceOperationsApi? PropagateTags { get; init; }

    /// <summary>
    /// Specifies whether Amazon ECS managed tags are turned on for the daemon tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableECSManagedTags")]
    public bool? EnableEcsManagedTags { get; init; }

    /// <summary>
    /// Specifies whether the execute command functionality is turned on for the daemon tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// If the critical parameter of this daemon revision is true, and the daemon task fails, stops, or becomes unhealthy, Amazon ECS drains the container instance and stops the other tasks running on it. If the parameter is false, the daemon task failure doesn't affect the other tasks on the instance, and doesn't block instance registration. The default value is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("critical")]
    public bool? Critical { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonRevision? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonRevisionArn.ValueEquals(other.DaemonRevisionArn)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && DaemonArn.ValueEquals(other.DaemonArn)
            && DaemonTaskDefinitionArn.ValueEquals(other.DaemonTaskDefinitionArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ContainerImages.ValueEquals(other.ContainerImages)
            && PropagateTags.ValueEquals(other.PropagateTags)
            && EnableEcsManagedTags.ValueEquals(other.EnableEcsManagedTags)
            && EnableExecuteCommand.ValueEquals(other.EnableExecuteCommand)
            && Critical.ValueEquals(other.Critical)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonRevisionArn);
        hash.AddValue(ClusterArn);
        hash.AddValue(DaemonArn);
        hash.AddValue(DaemonTaskDefinitionArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(ContainerImages);
        hash.AddValue(PropagateTags);
        hash.AddValue(EnableEcsManagedTags);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(Critical);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
