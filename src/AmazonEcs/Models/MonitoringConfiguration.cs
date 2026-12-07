using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record MonitoringConfiguration
{
    /// <summary>
    /// The list of metric configurations for the service monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricConfigurations")]
    public IReadOnlyList<MetricConfiguration>? MetricConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MonitoringConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricConfigurations.ValueEquals(other.MetricConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
