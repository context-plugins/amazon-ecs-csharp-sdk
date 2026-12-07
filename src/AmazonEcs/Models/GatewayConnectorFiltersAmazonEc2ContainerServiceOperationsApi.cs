using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record GatewayConnectorFiltersAmazonEc2ContainerServiceOperationsApi
{
    /// <summary>
    /// The access types of the gateway ingress paths that the connector applies to. The access type can be one of the following values: PUBLIC - The ingress path is publicly accessible. PRIVATE - The ingress path is only accessible privately.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessTypes")]
    public IReadOnlyList<AccessTypeGatewayConnectorFilters>? AccessTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewayConnectorFiltersAmazonEc2ContainerServiceOperationsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessTypes.ValueEquals(other.AccessTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
