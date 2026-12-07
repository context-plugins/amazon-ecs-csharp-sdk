using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record GatewayElbNetworkConfiguration
{
    /// <summary>
    /// The ID of a security group that you provide to control inbound traffic to the load balancers that the gateway manages. When you specify a security group, the gateway doesn't create inbound rules on the security group it manages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboundSecurityGroup")]
    public string? InboundSecurityGroup { get; init; }

    /// <summary>
    /// The subnets for the load balancers that the gateway manages. The default is the subnets in the default VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnets")]
    public IReadOnlyList<string>? Subnets { get; init; }

    /// <summary>
    /// The IP address type for the load balancers that the gateway manages. The default is dualstack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipAddressType")]
    public IpAddressType? IpAddressType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewayElbNetworkConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InboundSecurityGroup.ValueEquals(other.InboundSecurityGroup)
            && Subnets.ValueEquals(other.Subnets)
            && IpAddressType.ValueEquals(other.IpAddressType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InboundSecurityGroup);
        hash.AddValue(Subnets);
        hash.AddValue(IpAddressType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
