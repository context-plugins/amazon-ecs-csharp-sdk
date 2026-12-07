using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DaemonDeploymentAlarms
{
    /// <summary>
    /// The status of the alarms check. Amazon ECS is not using alarms for daemon deployment failures when the status is DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusDaemonDeploymentAlarms? Status { get; init; }

    /// <summary>
    /// The name of the CloudWatch alarms that determine when a daemon deployment failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarmNames")]
    public IReadOnlyList<string>? AlarmNames { get; init; }

    /// <summary>
    /// One or more CloudWatch alarm names that have been triggered during the daemon deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggeredAlarmNames")]
    public IReadOnlyList<string>? TriggeredAlarmNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonDeploymentAlarms? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && AlarmNames.ValueEquals(other.AlarmNames)
            && TriggeredAlarmNames.ValueEquals(other.TriggeredAlarmNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(AlarmNames);
        hash.AddValue(TriggeredAlarmNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
