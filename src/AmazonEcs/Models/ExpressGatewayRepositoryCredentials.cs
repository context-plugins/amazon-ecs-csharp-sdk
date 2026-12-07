using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ExpressGatewayRepositoryCredentials
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the secret containing the private repository credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialsParameter")]
    public string? CredentialsParameter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
