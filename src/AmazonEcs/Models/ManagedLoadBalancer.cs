using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ManagedLoadBalancer
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The status of the load balancer.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusManagedLoadBalancer Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about why the load balancer is in the current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The Unix timestamp for when this load balancer was most recently updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The scheme of the load balancer. By default, the scheme of the load balancer is internet-facing.
    /// </summary>
    [JsonPropertyName("scheme")]
    public required string Scheme
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IDs of the subnets associated with the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The IDs of the security groups associated with the load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedLoadBalancer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Scheme.ValueEquals(other.Scheme)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Scheme);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
