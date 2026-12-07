using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record SubmitTaskStateChangeRequest
{
    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the cluster that hosts the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster")]
    public string? Cluster { get; init; }

    /// <summary>
    /// The task ID or full ARN of the task in the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("task")]
    public string? Task { get; init; }

    /// <summary>
    /// The status of the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The reason for the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Any containers that's associated with the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containers")]
    public IReadOnlyList<ContainerStateChange>? Containers { get; init; }

    /// <summary>
    /// Any attachments associated with the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public IReadOnlyList<AttachmentStateChange>? Attachments { get; init; }

    /// <summary>
    /// The details for the managed agent that's associated with the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedAgents")]
    public IReadOnlyList<ManagedAgentStateChange>? ManagedAgents { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the container image pull started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullStartedAt")]
    public DateTimeOffset? PullStartedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the container image pull completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullStoppedAt")]
    public DateTimeOffset? PullStoppedAt { get; init; }

    /// <summary>
    /// The Unix timestamp for the time when the task execution stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStoppedAt")]
    public DateTimeOffset? ExecutionStoppedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubmitTaskStateChangeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cluster.ValueEquals(other.Cluster)
            && Task.ValueEquals(other.Task)
            && Status.ValueEquals(other.Status)
            && Reason.ValueEquals(other.Reason)
            && Containers.ValueEquals(other.Containers)
            && Attachments.ValueEquals(other.Attachments)
            && ManagedAgents.ValueEquals(other.ManagedAgents)
            && PullStartedAt.ValueEquals(other.PullStartedAt)
            && PullStoppedAt.ValueEquals(other.PullStoppedAt)
            && ExecutionStoppedAt.ValueEquals(other.ExecutionStoppedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cluster);
        hash.AddValue(Task);
        hash.AddValue(Status);
        hash.AddValue(Reason);
        hash.AddValue(Containers);
        hash.AddValue(Attachments);
        hash.AddValue(ManagedAgents);
        hash.AddValue(PullStartedAt);
        hash.AddValue(PullStoppedAt);
        hash.AddValue(ExecutionStoppedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
