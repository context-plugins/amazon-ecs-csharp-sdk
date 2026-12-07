using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ExecuteCommandLogConfiguration
{
    /// <summary>
    /// The name of the CloudWatch log group to send logs to. The CloudWatch log group must already be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchLogGroupName")]
    public string? CloudWatchLogGroupName { get; init; }

    /// <summary>
    /// Determines whether to use encryption on the CloudWatch logs. If not specified, encryption will be off.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchEncryptionEnabled")]
    public bool? CloudWatchEncryptionEnabled { get; init; }

    /// <summary>
    /// The name of the S3 bucket to send logs to. The S3 bucket must already be created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3BucketName")]
    public string? S3BucketName { get; init; }

    /// <summary>
    /// Determines whether to use encryption on the S3 logs. If not specified, encryption is not used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3EncryptionEnabled")]
    public bool? S3EncryptionEnabled { get; init; }

    /// <summary>
    /// An optional folder in the S3 bucket to place logs in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3KeyPrefix")]
    public string? S3KeyPrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
