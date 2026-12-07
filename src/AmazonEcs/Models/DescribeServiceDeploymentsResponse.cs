using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DescribeServiceDeploymentsResponse
{
    /// <summary>
    /// The list of service deployments described.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceDeployments")]
    public IReadOnlyList<ServiceDeployment>? ServiceDeployments { get; init; }

    /// <summary>
    /// Any failures associated with the call. If you decsribe a deployment with a service revision created before October 25, 2024, the call fails. The failure includes the service revision ARN and the reason set to MISSING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failures")]
    public IReadOnlyList<Failure>? Failures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeServiceDeploymentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceDeployments.ValueEquals(other.ServiceDeployments)
            && Failures.ValueEquals(other.Failures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceDeployments);
        hash.AddValue(Failures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
