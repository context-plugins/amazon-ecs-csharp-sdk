using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record GatewayElbAccessLogS3Destination
{
    /// <summary>
    /// The name of the Amazon S3 bucket where access logs are delivered.
    /// </summary>
    [JsonPropertyName("bucket")]
    public required string Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The object key prefix for the access logs in the Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefix")]
    public string? Prefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
