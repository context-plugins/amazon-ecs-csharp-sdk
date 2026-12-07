using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ExecuteCommandRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or short name of the cluster the task is running in. If you do not specify a cluster, the default cluster is assumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster")]
    public string? Cluster { get; init; }

    /// <summary>
    /// The name of the container to execute the command on. A container name only needs to be specified for tasks containing multiple containers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("container")]
    public string? Container { get; init; }

    /// <summary>
    /// The command to run on the container.
    /// </summary>
    [JsonPropertyName("command")]
    public required string Command
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Use this flag to run your command in interactive mode.
    /// </summary>
    [JsonPropertyName("interactive")]
    public required bool Interactive { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) or ID of the task the container is part of.
    /// </summary>
    [JsonPropertyName("task")]
    public required string Task
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
