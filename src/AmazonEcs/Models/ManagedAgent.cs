using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ManagedAgent
{
    /// <summary>
    /// The Unix timestamp for the time when the managed agent was last started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStartedAt")]
    public DateTimeOffset? LastStartedAt { get; init; }

    /// <summary>
    /// The name of the managed agent. When the execute command feature is turned on, the managed agent name is ExecuteCommandAgent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public NameAmazonEc2ContainerServiceTasksApi? Name { get; init; }

    /// <summary>
    /// The reason for why the managed agent is in the state it is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The last known status of the managed agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatus")]
    public string? LastStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
