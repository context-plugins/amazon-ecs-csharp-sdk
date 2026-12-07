using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ExpressGatewayServiceNetworkConfiguration
{
    /// <summary>
    /// The IDs of the security groups associated with the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    /// <summary>
    /// The IDs of the subnets associated with the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnets")]
    public IReadOnlyList<string>? Subnets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExpressGatewayServiceNetworkConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityGroups.ValueEquals(other.SecurityGroups)
            && Subnets.ValueEquals(other.Subnets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityGroups);
        hash.AddValue(Subnets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
