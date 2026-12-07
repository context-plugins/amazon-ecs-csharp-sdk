using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DaemonRevisionDetail
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The capacity providers associated with this daemon revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityProviders")]
    public IReadOnlyList<DaemonCapacityProvider>? CapacityProviders { get; init; }

    /// <summary>
    /// The total number of daemon tasks running for this revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalRunningCount")]
    public int? TotalRunningCount { get; init; }

    /// <summary>
    /// The total number of instances running without the daemon task for this revision, across all capacity providers. These instances aren't included in totalRunningCount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalWithoutDaemonCount")]
    public int? TotalWithoutDaemonCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonRevisionDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && CapacityProviders.ValueEquals(other.CapacityProviders)
            && TotalRunningCount.ValueEquals(other.TotalRunningCount)
            && TotalWithoutDaemonCount.ValueEquals(other.TotalWithoutDaemonCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(CapacityProviders);
        hash.AddValue(TotalRunningCount);
        hash.AddValue(TotalWithoutDaemonCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
