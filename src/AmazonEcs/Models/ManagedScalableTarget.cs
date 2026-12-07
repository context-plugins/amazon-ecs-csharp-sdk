using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ManagedScalableTarget
{
    /// <summary>
    /// The ARN of the scalable target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The status of the scalable target.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusManagedScalableTarget Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about why the scalable target is in the current status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The Unix timestamp for when the target was most recently updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The minimum value to scale to in response to a scale-in activity.
    /// </summary>
    [JsonPropertyName("minCapacity")]
    public required int MinCapacity { get; init; }

    /// <summary>
    /// The maximum value to scale to in response to a scale-out activity.
    /// </summary>
    [JsonPropertyName("maxCapacity")]
    public required int MaxCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
