using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record SubmitContainerStateChangeRequest
{
    /// <summary>
    /// The short name or full ARN of the cluster that hosts the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster")]
    public string? Cluster { get; init; }

    /// <summary>
    /// The task ID or full Amazon Resource Name (ARN) of the task that hosts the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("task")]
    public string? Task { get; init; }

    /// <summary>
    /// The name of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerName")]
    public string? ContainerName { get; init; }

    /// <summary>
    /// The ID of the Docker container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeId")]
    public string? RuntimeId { get; init; }

    /// <summary>
    /// The status of the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The exit code that's returned for the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exitCode")]
    public int? ExitCode { get; init; }

    /// <summary>
    /// The reason for the state change request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The network bindings of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkBindings")]
    public IReadOnlyList<NetworkBinding>? NetworkBindings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubmitContainerStateChangeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cluster.ValueEquals(other.Cluster)
            && Task.ValueEquals(other.Task)
            && ContainerName.ValueEquals(other.ContainerName)
            && RuntimeId.ValueEquals(other.RuntimeId)
            && Status.ValueEquals(other.Status)
            && ExitCode.ValueEquals(other.ExitCode)
            && Reason.ValueEquals(other.Reason)
            && NetworkBindings.ValueEquals(other.NetworkBindings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cluster);
        hash.AddValue(Task);
        hash.AddValue(ContainerName);
        hash.AddValue(RuntimeId);
        hash.AddValue(Status);
        hash.AddValue(ExitCode);
        hash.AddValue(Reason);
        hash.AddValue(NetworkBindings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
