using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ServiceDeploymentAlarms
{
    /// <summary>
    /// The status of the alarms check. Amazon ECS is not using alarms for service deployment failures when the status is DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusServiceDeploymentAlarms? Status { get; init; }

    /// <summary>
    /// The name of the CloudWatch alarms that determine when a service deployment failed. A "," separates the alarms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarmNames")]
    public IReadOnlyList<string>? AlarmNames { get; init; }

    /// <summary>
    /// One or more CloudWatch alarm names that have been triggered during the service deployment. A "," separates the alarm names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggeredAlarmNames")]
    public IReadOnlyList<string>? TriggeredAlarmNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceDeploymentAlarms? other)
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
