using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DeleteDaemonRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the daemon to delete.
    /// </summary>
    [JsonPropertyName("daemonArn")]
    public required string DaemonArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
