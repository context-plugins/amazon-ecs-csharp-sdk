using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ManagedAgentStateChange
{
    /// <summary>
    /// The name of the container that's associated with the managed agent.
    /// </summary>
    [JsonPropertyName("containerName")]
    public required string ContainerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the managed agent.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("managedAgentName")]
    public string ManagedAgentName { get; private init; } = "ExecuteCommandAgent";

    /// <summary>
    /// The status of the managed agent.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the status of the managed agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
