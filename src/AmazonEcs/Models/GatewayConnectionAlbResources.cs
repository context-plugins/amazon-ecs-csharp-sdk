using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record GatewayConnectionAlbResources
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Web Services Certificate Manager certificate that is attached to the load balancer listener.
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
    /// The Amazon Resource Names (ARNs) of the security groups that the gateway attaches to the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerSecurityGroupArns")]
    public IReadOnlyList<string>? LoadBalancerSecurityGroupArns { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener on the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenerArn")]
    public string? ListenerArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener rule that routes production traffic to the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenerRuleArn")]
    public string? ListenerRuleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the listener rule that routes test traffic to the service during progressive deployments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testListenerRuleArn")]
    public string? TestListenerRuleArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the target group that receives production traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetGroupArn")]
    public string? TargetGroupArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the alternate target group that the gateway uses during progressive deployments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateTargetGroupArn")]
    public string? AlternateTargetGroupArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewayConnectionAlbResources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcmCertificateArn.ValueEquals(other.AcmCertificateArn)
            && LoadBalancerArn.ValueEquals(other.LoadBalancerArn)
            && LoadBalancerSecurityGroupArns.ValueEquals(other.LoadBalancerSecurityGroupArns)
            && ListenerArn.ValueEquals(other.ListenerArn)
            && ListenerRuleArn.ValueEquals(other.ListenerRuleArn)
            && TestListenerRuleArn.ValueEquals(other.TestListenerRuleArn)
            && TargetGroupArn.ValueEquals(other.TargetGroupArn)
            && AlternateTargetGroupArn.ValueEquals(other.AlternateTargetGroupArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcmCertificateArn);
        hash.AddValue(LoadBalancerArn);
        hash.AddValue(LoadBalancerSecurityGroupArns);
        hash.AddValue(ListenerArn);
        hash.AddValue(ListenerRuleArn);
        hash.AddValue(TestListenerRuleArn);
        hash.AddValue(TargetGroupArn);
        hash.AddValue(AlternateTargetGroupArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
