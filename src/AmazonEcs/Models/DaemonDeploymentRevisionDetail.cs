using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DaemonDeploymentRevisionDetail
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The capacity providers associated with this daemon revision during the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviders")]
    public IReadOnlyList<DaemonDeploymentCapacityProvider>? CapacityProviders { get; init; }

    /// <summary>
    /// The total number of instances running daemon tasks for this revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalRunningInstanceCount")]
    public int? TotalRunningInstanceCount { get; init; }

    /// <summary>
    /// The total number of instances running without the daemon task for this revision, across all capacity providers. These instances aren't included in totalRunningInstanceCount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalWithoutDaemonInstanceCount")]
    public int? TotalWithoutDaemonInstanceCount { get; init; }

    /// <summary>
    /// The total number of instances being drained for this revision during the deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalDrainingInstanceCount")]
    public int? TotalDrainingInstanceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonDeploymentRevisionDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && CapacityProviders.ValueEquals(other.CapacityProviders)
            && TotalRunningInstanceCount.ValueEquals(other.TotalRunningInstanceCount)
            && TotalWithoutDaemonInstanceCount.ValueEquals(other.TotalWithoutDaemonInstanceCount)
            && TotalDrainingInstanceCount.ValueEquals(other.TotalDrainingInstanceCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(CapacityProviders);
        hash.AddValue(TotalRunningInstanceCount);
        hash.AddValue(TotalWithoutDaemonInstanceCount);
        hash.AddValue(TotalDrainingInstanceCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
