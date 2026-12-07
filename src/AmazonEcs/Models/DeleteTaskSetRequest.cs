using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DeleteTaskSetRequest
{
    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the cluster that hosts the service that the task set found in to delete.
    /// </summary>
    [JsonPropertyName("cluster")]
    public required string Cluster
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the service that hosts the task set to delete.
    /// </summary>
    [JsonPropertyName("service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The task set ID or full Amazon Resource Name (ARN) of the task set to delete.
    /// </summary>
    [JsonPropertyName("taskSet")]
    public required string TaskSet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, you can delete a task set even if it hasn't been scaled down to zero.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("force")]
    public bool? Force { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
