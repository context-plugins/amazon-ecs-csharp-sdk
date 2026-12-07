using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record GatewayInfrastructureResources
{
    /// <summary>
    /// The Application Load Balancer resource groups for a host-based, shared ALB gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostSharedAlb")]
    public IReadOnlyList<ElbGatewayResources>? HostSharedAlb { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewayInfrastructureResources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HostSharedAlb.ValueEquals(other.HostSharedAlb)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HostSharedAlb);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
