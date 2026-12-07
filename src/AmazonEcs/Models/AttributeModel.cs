using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record AttributeModel
{
    /// <summary>
    /// The name of the attribute. The name must contain between 1 and 128 characters. The name may contain letters (uppercase and lowercase), numbers, hyphens (-), underscores (_), forward slashes (/), back slashes (\), or periods (.).
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the attribute. The value must contain between 1 and 128 characters. It can contain letters (uppercase and lowercase), numbers, hyphens (-), underscores (_), periods (.), at signs (@), forward slashes (/), back slashes (\), colons (:), or spaces. The value can't start or end with a space.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>
    /// The type of the target to attach the attribute with. This parameter is required if you use the short form ID for a resource instead of the full ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetType")]
    public TargetTypeAmazonEc2ContainerServiceAttributeApi? TargetType { get; init; }

    /// <summary>
    /// The ID of the target. You can specify the short form ID for a resource or the full Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetId")]
    public string? TargetId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
