using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DescribeDaemonDeploymentsRequest
{
    /// <summary>
    /// The ARN of the daemon deployments to describe. You can specify up to 20 ARNs.
    /// </summary>
    [JsonPropertyName("daemonDeploymentArns")]
    public required IReadOnlyList<string> DaemonDeploymentArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDaemonDeploymentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonDeploymentArns.ValueEquals(other.DaemonDeploymentArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonDeploymentArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
