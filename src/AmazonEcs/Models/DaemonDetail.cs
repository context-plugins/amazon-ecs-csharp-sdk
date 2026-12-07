using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DaemonDetail
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonArn")]
    public string? DaemonArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the cluster that the daemon is running in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The status of the daemon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonEc2ContainerServiceDaemonApi? Status { get; init; }

    /// <summary>
    /// The current daemon revision details, including the running task counts per capacity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentRevisions")]
    public IReadOnlyList<DaemonRevisionDetail>? CurrentRevisions { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the most recent daemon deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentArn")]
    public string? DeploymentArn { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the daemon was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the daemon was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DaemonArn.ValueEquals(other.DaemonArn)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && Status.ValueEquals(other.Status)
            && CurrentRevisions.ValueEquals(other.CurrentRevisions)
            && DeploymentArn.ValueEquals(other.DeploymentArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DaemonArn);
        hash.AddValue(ClusterArn);
        hash.AddValue(Status);
        hash.AddValue(CurrentRevisions);
        hash.AddValue(DeploymentArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
