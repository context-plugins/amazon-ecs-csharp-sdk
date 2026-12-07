using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DescribeExpressGatewayServiceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Express service to describe. The ARN uniquely identifies the service within your Amazon Web Services account and region.
    /// </summary>
    [JsonPropertyName("serviceArn")]
    public required string ServiceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies additional information to include in the response. Valid values are TAGS to include resource tags associated with the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("include")]
    public IReadOnlyList<Include>? Include { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeExpressGatewayServiceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceArn.ValueEquals(other.ServiceArn)
            && Include.ValueEquals(other.Include)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceArn);
        hash.AddValue(Include);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
