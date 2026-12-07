using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DaemonAlarmConfiguration
{
    /// <summary>
    /// The CloudWatch alarm names to monitor during a daemon deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarmNames")]
    public IReadOnlyList<string>? AlarmNames { get; init; }

    /// <summary>
    /// Determines whether to use the CloudWatch alarm option in the daemon deployment process. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enable")]
    public bool? Enable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonAlarmConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlarmNames.ValueEquals(other.AlarmNames)
            && Enable.ValueEquals(other.Enable)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlarmNames);
        hash.AddValue(Enable);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
