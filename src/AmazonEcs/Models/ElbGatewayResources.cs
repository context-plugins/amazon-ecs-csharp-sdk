using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ElbGatewayResources
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerArn")]
    public string? LoadBalancerArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener on the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenerArn")]
    public string? ListenerArn { get; init; }

    /// <summary>
    /// The ID of the security group attached to the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroup")]
    public string? SecurityGroup { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the gateway routes that use this load balancer for ingress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayRouteArns")]
    public IReadOnlyList<string>? GatewayRouteArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ElbGatewayResources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LoadBalancerArn.ValueEquals(other.LoadBalancerArn)
            && ListenerArn.ValueEquals(other.ListenerArn)
            && SecurityGroup.ValueEquals(other.SecurityGroup)
            && GatewayRouteArns.ValueEquals(other.GatewayRouteArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LoadBalancerArn);
        hash.AddValue(ListenerArn);
        hash.AddValue(SecurityGroup);
        hash.AddValue(GatewayRouteArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
