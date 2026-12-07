using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ManagedIngressPath
{
    /// <summary>
    /// The type of access to the endpoint for the Express service.
    /// </summary>
    [JsonPropertyName("accessType")]
    public required AccessTypeAmazonEc2ContainerServiceExpressGatewayServiceApi AccessType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The endpoint for access to the Express service.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancer")]
    public ManagedLoadBalancer? LoadBalancer { get; init; }

    /// <summary>
    /// The security groups associated with the Application Load Balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerSecurityGroups")]
    public IReadOnlyList<ManagedSecurityGroup>? LoadBalancerSecurityGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificate")]
    public ManagedCertificate? Certificate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listener")]
    public ManagedListener? Listener { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rule")]
    public ManagedListenerRule? Rule { get; init; }

    /// <summary>
    /// The target groups associated with the Application Load Balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetGroups")]
    public IReadOnlyList<ManagedTargetGroup>? TargetGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedIngressPath? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessType.ValueEquals(other.AccessType)
            && Endpoint.ValueEquals(other.Endpoint)
            && LoadBalancer.ValueEquals(other.LoadBalancer)
            && LoadBalancerSecurityGroups.ValueEquals(other.LoadBalancerSecurityGroups)
            && Certificate.ValueEquals(other.Certificate)
            && Listener.ValueEquals(other.Listener)
            && Rule.ValueEquals(other.Rule)
            && TargetGroups.ValueEquals(other.TargetGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessType);
        hash.AddValue(Endpoint);
        hash.AddValue(LoadBalancer);
        hash.AddValue(LoadBalancerSecurityGroups);
        hash.AddValue(Certificate);
        hash.AddValue(Listener);
        hash.AddValue(Rule);
        hash.AddValue(TargetGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
