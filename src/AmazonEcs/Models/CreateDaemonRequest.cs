using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record CreateDaemonRequest
{
    /// <summary>
    /// The name of the daemon. Up to 255 letters (uppercase and lowercase), numbers, underscores, and hyphens are allowed.
    /// </summary>
    [JsonPropertyName("daemonName")]
    public required string DaemonName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster to create the daemon in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon task definition to use for the daemon.
    /// </summary>
    [JsonPropertyName("daemonTaskDefinitionArn")]
    public required string DaemonTaskDefinitionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the capacity providers to associate with the daemon. The daemon deploys tasks on container instances managed by these capacity providers.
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
    /// The metadata that you apply to the daemon to help you categorize and organize them. Each tag consists of a key and an optional value. You define both of them. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed characters. Generally
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Specifies whether to propagate the tags from the daemon to the daemon tasks. If you don't specify a value, the tags aren't propagated. You can only propagate tags to daemon tasks during task creation. To add tags to a task after task creation, use the TagResource API action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsAmazonEc2ContainerServiceDaemonApi? PropagateTags { get; init; }

    /// <summary>
    /// Specifies whether to turn on Amazon ECS managed tags for the tasks in the daemon. For more information, see Tagging your Amazon ECS resources in the Amazon Elastic Container Service Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableECSManagedTags")]
    public bool? EnableEcsManagedTags { get; init; }

    /// <summary>
    /// Determines whether the execute command functionality is turned on for the daemon. If true, the execute command functionality is turned on for all tasks in the daemon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableExecuteCommand")]
    public bool? EnableExecuteCommand { get; init; }

    /// <summary>
    /// An identifier that you provide to ensure the idempotency of the request. It must be unique and is case sensitive. Up to 36 ASCII characters in the range of 33-126 (inclusive) are allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// If the critical parameter of a daemon is true, and the daemon task fails, stops, or becomes unhealthy, Amazon ECS drains the container instance and stops the other tasks running on it. If the critical parameter is false, the daemon task failure doesn't affect the other tasks on the instance. The default value is true. A non-critical daemon doesn't block instance registration. The container instance becomes active and continues to run your other tasks, whether the daemon task fails during scale-out or during a deployment. Amazon ECS emits an EventBridge event when a daemon task fails to start,
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("critical")]
    public bool? Critical { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDaemonRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonName.ValueEquals(other.DaemonName)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && DaemonTaskDefinitionArn.ValueEquals(other.DaemonTaskDefinitionArn)
            && CapacityProviderArns.ValueEquals(other.CapacityProviderArns)
            && DeploymentConfiguration.ValueEquals(other.DeploymentConfiguration)
            && Tags.ValueEquals(other.Tags)
            && PropagateTags.ValueEquals(other.PropagateTags)
            && EnableEcsManagedTags.ValueEquals(other.EnableEcsManagedTags)
            && EnableExecuteCommand.ValueEquals(other.EnableExecuteCommand)
            && ClientToken.ValueEquals(other.ClientToken)
            && Critical.ValueEquals(other.Critical)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonName);
        hash.AddValue(ClusterArn);
        hash.AddValue(DaemonTaskDefinitionArn);
        hash.AddValue(CapacityProviderArns);
        hash.AddValue(DeploymentConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(PropagateTags);
        hash.AddValue(EnableEcsManagedTags);
        hash.AddValue(EnableExecuteCommand);
        hash.AddValue(ClientToken);
        hash.AddValue(Critical);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
