using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ServiceConnectTlsCertificateAuthority
{
    /// <summary>
    /// The ARN of the Amazon Web Services Private Certificate Authority certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsPcaAuthorityArn")]
    public string? AwsPcaAuthorityArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
