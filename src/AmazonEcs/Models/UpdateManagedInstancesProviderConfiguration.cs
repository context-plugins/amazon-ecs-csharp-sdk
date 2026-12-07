using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record UpdateManagedInstancesProviderConfiguration
{
    /// <summary>
    /// The updated Amazon Resource Name (ARN) of the infrastructure role. The new role must have the necessary permissions to manage instances and access required Amazon Web Services services. For more information, see Amazon ECS infrastructure IAM role in the Amazon ECS Developer Guide.
    /// </summary>
    [JsonPropertyName("infrastructureRoleArn")]
    public required string InfrastructureRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("instanceLaunchTemplate")]
    public required InstanceLaunchTemplateUpdate InstanceLaunchTemplate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated tag propagation setting. When changed, this affects only new instances launched after the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsUpdateManagedInstancesProviderConfiguration? PropagateTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("infrastructureOptimization")]
    public InfrastructureOptimization? InfrastructureOptimization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoRepairConfiguration")]
    public AutoRepairConfiguration? AutoRepairConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
