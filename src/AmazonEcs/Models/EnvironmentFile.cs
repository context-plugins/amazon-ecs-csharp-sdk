using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record EnvironmentFile
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon S3 object containing the environment variable file.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file type to use. Environment files are objects in Amazon S3. The only supported value is s3.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("type")]
    public string Type { get; private init; } = "s3";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
