using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ResolvedConfiguration
{
    /// <summary>
    /// The resolved load balancer configuration for the service revision. This includes information about which target groups serve traffic and which listener rules direct traffic to them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancers")]
    public IReadOnlyList<ServiceRevisionLoadBalancer>? LoadBalancers { get; init; }

    /// <summary>
    /// The resolved VPC Lattice configuration for the service revision. This includes information about which target groups serve traffic and which listener rules direct traffic to them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcLatticeConfigurations")]
    public IReadOnlyList<ServiceRevisionVpcLatticeConfiguration>? VpcLatticeConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResolvedConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LoadBalancers.ValueEquals(other.LoadBalancers)
            && VpcLatticeConfigurations.ValueEquals(other.VpcLatticeConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LoadBalancers);
        hash.AddValue(VpcLatticeConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
