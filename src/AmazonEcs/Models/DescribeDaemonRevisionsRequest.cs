using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DescribeDaemonRevisionsRequest
{
    /// <summary>
    /// The ARN of the daemon revisions to describe. You can specify up to 20 ARNs.
    /// </summary>
    [JsonPropertyName("daemonRevisionArns")]
    public required IReadOnlyList<string> DaemonRevisionArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDaemonRevisionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonRevisionArns.ValueEquals(other.DaemonRevisionArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonRevisionArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
