using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record UpdateServicePrimaryTaskSetRequest
{
    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the cluster that hosts the service that the task set exists in.
    /// </summary>
    [JsonPropertyName("cluster")]
    public required string Cluster
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the service that the task set exists in.
    /// </summary>
    [JsonPropertyName("service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the task set to set as the primary task set in the deployment.
    /// </summary>
    [JsonPropertyName("primaryTaskSet")]
    public required string PrimaryTaskSet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
