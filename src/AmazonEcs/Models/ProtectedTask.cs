using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ProtectedTask
{
    /// <summary>
    /// The task ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskArn")]
    public string? TaskArn { get; init; }

    /// <summary>
    /// The protection status of the task. If scale-in protection is on for a task, the value is true. Otherwise, it is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protectionEnabled")]
    public bool? ProtectionEnabled { get; init; }

    /// <summary>
    /// The epoch time when protection for the task will expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
