using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record LogDriverVolumeConfiguration
{
    /// <summary>
    /// The log driver whose log files the volume contains. The only supported value is json-file.
    /// </summary>
    [JsonPropertyName("driver")]
    public required Driver Driver
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
