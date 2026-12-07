using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record GatewayRouteAlbResources
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services Certificate Manager certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acmCertificateArn")]
    public string? AcmCertificateArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerArn")]
    public string? LoadBalancerArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenerArn")]
    public string? ListenerArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener rule for production traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenerRuleArn")]
    public string? ListenerRuleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Names (ARNs) of the listener rules for test traffic. There is one rule except when a test header configuration is being changed to another.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testListenerRuleArns")]
    public IReadOnlyList<string>? TestListenerRuleArns { get; init; }

    /// <summary>
    /// The security groups attached to the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerSecurityGroups")]
    public IReadOnlyList<GatewayRouteLoadBalancerSecurityGroup>? LoadBalancerSecurityGroups { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the service security group in which the gateway manages the ingress rule for this route.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceSecurityGroupArn")]
    public string? ServiceSecurityGroupArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewayRouteAlbResources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcmCertificateArn.ValueEquals(other.AcmCertificateArn)
            && LoadBalancerArn.ValueEquals(other.LoadBalancerArn)
            && ListenerArn.ValueEquals(other.ListenerArn)
            && ListenerRuleArn.ValueEquals(other.ListenerRuleArn)
            && TestListenerRuleArns.ValueEquals(other.TestListenerRuleArns)
            && LoadBalancerSecurityGroups.ValueEquals(other.LoadBalancerSecurityGroups)
            && ServiceSecurityGroupArn.ValueEquals(other.ServiceSecurityGroupArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcmCertificateArn);
        hash.AddValue(LoadBalancerArn);
        hash.AddValue(ListenerArn);
        hash.AddValue(ListenerRuleArn);
        hash.AddValue(TestListenerRuleArns);
        hash.AddValue(LoadBalancerSecurityGroups);
        hash.AddValue(ServiceSecurityGroupArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
