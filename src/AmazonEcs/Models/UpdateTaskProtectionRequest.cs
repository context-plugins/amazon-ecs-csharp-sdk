using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record UpdateTaskProtectionRequest
{
    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the cluster that hosts the service that the task sets exist in.
    /// </summary>
    [JsonPropertyName("cluster")]
    public required string Cluster
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of up to 10 task IDs or full ARN entries.
    /// </summary>
    [JsonPropertyName("tasks")]
    public required IReadOnlyList<string> Tasks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specify true to mark a task for protection and false to unset protection, making it eligible for termination.
    /// </summary>
    [JsonPropertyName("protectionEnabled")]
    public required bool ProtectionEnabled { get; init; }

    /// <summary>
    /// If you set protectionEnabled to true, you can specify the duration for task protection in minutes. You can specify a value from 1 minute to up to 2,880 minutes (48 hours). During this time, your task will not be terminated by scale-in events from Service Auto Scaling or deployments. After this time period lapses, protectionEnabled will be reset to false. If you don’t specify the time, then the task is automatically protected for 120 minutes (2 hours).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiresInMinutes")]
    public int? ExpiresInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateTaskProtectionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cluster.ValueEquals(other.Cluster)
            && Tasks.ValueEquals(other.Tasks)
            && ProtectionEnabled.ValueEquals(other.ProtectionEnabled)
            && ExpiresInMinutes.ValueEquals(other.ExpiresInMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cluster);
        hash.AddValue(Tasks);
        hash.AddValue(ProtectionEnabled);
        hash.AddValue(ExpiresInMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
