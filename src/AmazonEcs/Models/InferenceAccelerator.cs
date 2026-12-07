using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record InferenceAccelerator
{
    /// <summary>
    /// The Elastic Inference accelerator device name. The deviceName must also be referenced in a container definition as a ResourceRequirement.
    /// </summary>
    [JsonPropertyName("deviceName")]
    public required string DeviceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Elastic Inference accelerator type to use.
    /// </summary>
    [JsonPropertyName("deviceType")]
    public required string DeviceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
