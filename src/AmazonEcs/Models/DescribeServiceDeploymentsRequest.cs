using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DescribeServiceDeploymentsRequest
{
    /// <summary>
    /// The ARN of the service deployment. You can specify a maximum of 20 ARNs.
    /// </summary>
    [JsonPropertyName("serviceDeploymentArns")]
    public required IReadOnlyList<string> ServiceDeploymentArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeServiceDeploymentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceDeploymentArns.ValueEquals(other.ServiceDeploymentArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceDeploymentArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
