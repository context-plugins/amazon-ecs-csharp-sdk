using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DeleteDaemonTaskDefinitionRequest
{
    /// <summary>
    /// The family and revision (family:revision) or full Amazon Resource Name (ARN) of the daemon task definition to delete.
    /// </summary>
    [JsonPropertyName("daemonTaskDefinition")]
    public required string DaemonTaskDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
