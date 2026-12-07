using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DaemonDeployment
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonDeploymentArn")]
    public string? DaemonDeploymentArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster that hosts the daemon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The status of the daemon deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusPending? Status { get; init; }

    /// <summary>
    /// Information about why the daemon deployment is in the current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetDaemonRevision")]
    public DaemonDeploymentRevisionDetail? TargetDaemonRevision { get; init; }

    /// <summary>
    /// The currently deployed daemon revisions that are being replaced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceDaemonRevisions")]
    public IReadOnlyList<DaemonDeploymentRevisionDetail>? SourceDaemonRevisions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("circuitBreaker")]
    public DaemonCircuitBreaker? CircuitBreaker { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarms")]
    public DaemonDeploymentAlarms? Alarms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollback")]
    public DaemonRollback? Rollback { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfiguration")]
    public DaemonDeploymentConfiguration? DeploymentConfiguration { get; init; }

    /// <summary>
    /// The time the daemon deployment was created. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The time the daemon deployment started. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The time the daemon deployment stopped. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppedAt")]
    public DateTimeOffset? StoppedAt { get; init; }

    /// <summary>
    /// The time the daemon deployment finished. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finishedAt")]
    public DateTimeOffset? FinishedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonDeployment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonDeploymentArn.ValueEquals(other.DaemonDeploymentArn)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && TargetDaemonRevision.ValueEquals(other.TargetDaemonRevision)
            && SourceDaemonRevisions.ValueEquals(other.SourceDaemonRevisions)
            && CircuitBreaker.ValueEquals(other.CircuitBreaker)
            && Alarms.ValueEquals(other.Alarms)
            && Rollback.ValueEquals(other.Rollback)
            && DeploymentConfiguration.ValueEquals(other.DeploymentConfiguration)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && StoppedAt.ValueEquals(other.StoppedAt)
            && FinishedAt.ValueEquals(other.FinishedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonDeploymentArn);
        hash.AddValue(ClusterArn);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(TargetDaemonRevision);
        hash.AddValue(SourceDaemonRevisions);
        hash.AddValue(CircuitBreaker);
        hash.AddValue(Alarms);
        hash.AddValue(Rollback);
        hash.AddValue(DeploymentConfiguration);
        hash.AddValue(CreatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(StoppedAt);
        hash.AddValue(FinishedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
