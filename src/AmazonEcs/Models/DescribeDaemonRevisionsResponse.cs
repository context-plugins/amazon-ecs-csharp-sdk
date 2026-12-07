using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DescribeDaemonRevisionsResponse
{
    /// <summary>
    /// The list of daemon revisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonRevisions")]
    public IReadOnlyList<DaemonRevision>? DaemonRevisions { get; init; }

    /// <summary>
    /// Any failures associated with the call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failures")]
    public IReadOnlyList<Failure>? Failures { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDaemonRevisionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonRevisions.ValueEquals(other.DaemonRevisions)
            && Failures.ValueEquals(other.Failures)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonRevisions);
        hash.AddValue(Failures);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
