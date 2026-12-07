using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record UpdateDaemonRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon to update.
    /// </summary>
    [JsonPropertyName("daemonArn")]
    public required string DaemonArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon task definition to use for the updated daemon.
    /// </summary>
    [JsonPropertyName("daemonTaskDefinitionArn")]
    public required string DaemonTaskDefinitionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the capacity providers to associate with the daemon.
    /// </summary>
    [JsonPropertyName("capacityProviderArns")]
    public required IReadOnlyList<string> CapacityProviderArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfiguration")]
    public DaemonDeploymentConfiguration? DeploymentConfiguration { get; init; }

    /// <summary>
    /// Specifies whether to propagate the tags from the daemon to the daemon tasks. If you don't specify a value, the tags aren't propagated. You can only propagate tags to daemon tasks during task creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsUpdateDaemonRequest? PropagateTags { get; init; }

    /// <summary>
    /// Specifies whether to turn on Amazon ECS managed tags for the tasks in the daemon. For more information, see Tagging your Amazon ECS resources in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableECSManagedTags")]
    public bool? EnableEcsManagedTags { get; init; }

    /// <summary>
    /// If true, the execute command functionality is turned on for all tasks in the daemon. If false, the execute command functionality is turned off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// If the critical parameter of a daemon is true, and the daemon task fails, stops, or becomes unhealthy, Amazon ECS drains the container instance and stops the other tasks running on it. If the critical parameter is false, the daemon task failure doesn't affect the other tasks on the instance. The default value is true. A non-critical daemon doesn't block instance registration. The container instance becomes active and continues to run your other tasks, whether the daemon task fails during scale-out or during a deployment. Amazon ECS emits an EventBridge event when a daemon task fails to start,
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("critical")]
    public bool? Critical { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDaemonRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonArn.ValueEquals(other.DaemonArn)
            && DaemonTaskDefinitionArn.ValueEquals(other.DaemonTaskDefinitionArn)
            && CapacityProviderArns.ValueEquals(other.CapacityProviderArns)
            && DeploymentConfiguration.ValueEquals(other.DeploymentConfiguration)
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
        hash.AddValue(DaemonArn);
        hash.AddValue(DaemonTaskDefinitionArn);
        hash.AddValue(CapacityProviderArns);
        hash.AddValue(DeploymentConfiguration);
        hash.AddValue(PropagateTags);
        hash.AddValue(EnableEcsManagedTags);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(Critical);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
