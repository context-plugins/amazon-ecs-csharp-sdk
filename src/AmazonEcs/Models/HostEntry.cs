using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record HostEntry
{
    /// <summary>
    /// The hostname to use in the /etc/hosts entry.
    /// </summary>
    [JsonPropertyName("hostname")]
    public required string Hostname
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP address to use in the /etc/hosts entry.
    /// </summary>
    [JsonPropertyName("ipAddress")]
    public required string IpAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
