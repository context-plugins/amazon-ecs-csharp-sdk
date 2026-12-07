using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record Ulimit
{
    /// <summary>
    /// The type of the ulimit.
    /// </summary>
    [JsonPropertyName("name")]
    public required NameAmazonEc2ContainerServiceDaemonTaskDefinitionApi Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The soft limit for the ulimit type. The value can be specified in bytes, seconds, or as a count, depending on the type of the ulimit.
    /// </summary>
    [JsonPropertyName("softLimit")]
    public required int SoftLimit { get; init; }

    /// <summary>
    /// The hard limit for the ulimit type. The value can be specified in bytes, seconds, or as a count, depending on the type of the ulimit.
    /// </summary>
    [JsonPropertyName("hardLimit")]
    public required int HardLimit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
