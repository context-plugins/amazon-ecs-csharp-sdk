using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ManagedAutoScaling
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scalableTarget")]
    public ManagedScalableTarget? ScalableTarget { get; init; }

    /// <summary>
    /// The policy used for auto scaling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationAutoScalingPolicies")]
    public IReadOnlyList<ManagedApplicationAutoScalingPolicy>? ApplicationAutoScalingPolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedAutoScaling? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScalableTarget.ValueEquals(other.ScalableTarget)
            && ApplicationAutoScalingPolicies.ValueEquals(other.ApplicationAutoScalingPolicies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScalableTarget);
        hash.AddValue(ApplicationAutoScalingPolicies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
