using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record MetricConfiguration
{
    /// <summary>
    /// The list of metric names to configure. The supported metric names are CPUUtilization and MemoryUtilization.
    /// </summary>
    [JsonPropertyName("metricNames")]
    public required IReadOnlyList<string> MetricNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resolution, in seconds, at which to collect the metrics. The valid values are 20 and 60.
    /// </summary>
    [JsonPropertyName("resolutionSeconds")]
    public required int ResolutionSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricNames.ValueEquals(other.MetricNames)
            && ResolutionSeconds.ValueEquals(other.ResolutionSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricNames);
        hash.AddValue(ResolutionSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
