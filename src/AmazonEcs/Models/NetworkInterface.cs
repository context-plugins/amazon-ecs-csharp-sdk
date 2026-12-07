using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record NetworkInterface
{
    /// <summary>
    /// The attachment ID for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachmentId")]
    public string? AttachmentId { get; init; }

    /// <summary>
    /// The private IPv4 address for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateIpv4Address")]
    public string? PrivateIpv4Address { get; init; }

    /// <summary>
    /// The private IPv6 address for the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipv6Address")]
    public string? Ipv6Address { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
