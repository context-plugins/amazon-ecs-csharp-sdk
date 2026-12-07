using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DeploymentAlarms
{
    /// <summary>
    /// One or more CloudWatch alarm names. Use a "," to separate the alarms.
    /// </summary>
    [JsonPropertyName("alarmNames")]
    public required IReadOnlyList<string> AlarmNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Determines whether to configure Amazon ECS to roll back the service if a service deployment fails. If rollback is used, when a service deployment fails, the service is rolled back to the last deployment that completed successfully.
    /// </summary>
    [JsonPropertyName("rollback")]
    public required bool Rollback { get; init; }

    /// <summary>
    /// Determines whether to use the CloudWatch alarm option in the service deployment process.
    /// </summary>
    [JsonPropertyName("enable")]
    public required bool Enable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeploymentAlarms? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AlarmNames.ValueEquals(other.AlarmNames)
            && Rollback.ValueEquals(other.Rollback)
            && Enable.ValueEquals(other.Enable)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AlarmNames);
        hash.AddValue(Rollback);
        hash.AddValue(Enable);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
