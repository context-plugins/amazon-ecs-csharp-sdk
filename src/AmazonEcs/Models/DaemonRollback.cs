using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DaemonRollback
{
    /// <summary>
    /// The reason the rollback happened. For example, the circuit breaker initiated the rollback operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The time that the rollback started. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The ARN of the daemon revision deployed as part of the rollback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackTargetDaemonRevisionArn")]
    public string? RollbackTargetDaemonRevisionArn { get; init; }

    /// <summary>
    /// The capacity providers involved in the rollback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackCapacityProviders")]
    public IReadOnlyList<string>? RollbackCapacityProviders { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonRollback? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Reason.ValueEquals(other.Reason)
            && StartedAt.ValueEquals(other.StartedAt)
            && RollbackTargetDaemonRevisionArn.ValueEquals(other.RollbackTargetDaemonRevisionArn)
            && RollbackCapacityProviders.ValueEquals(other.RollbackCapacityProviders)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Reason);
        hash.AddValue(StartedAt);
        hash.AddValue(RollbackTargetDaemonRevisionArn);
        hash.AddValue(RollbackCapacityProviders);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
