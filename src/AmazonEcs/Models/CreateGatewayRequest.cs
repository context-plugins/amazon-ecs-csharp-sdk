using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record CreateGatewayRequest
{
    /// <summary>
    /// The name for the gateway. The name must be unique within your account and can be up to 255 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that the gateway assumes to create and manage infrastructure on your behalf.
    /// </summary>
    [JsonPropertyName("infrastructureRoleArn")]
    public required string InfrastructureRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure that the operation completes no more than one time. If this token matches a previous request, the service ignores the request, but does not return an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Specifies whether to enable deletion protection for the gateway. When enabled, the gateway can't be deleted, and the gateway propagates this setting to the load balancers it manages. The default is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletionProtection")]
    public bool? DeletionProtection { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("configuration")]
    public required GatewayConfiguration Configuration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The metadata that you apply to the gateway to help you categorize and organize it. Each tag consists of a key and an optional value. Depending on propagateTags, these tags can be applied to the infrastructure the gateway manages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Specifies whether to propagate the tags from the gateway to the infrastructure that the gateway manages. The default is GATEWAY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propagateTags")]
    public PropagateTagsAmazonEc2ContainerServiceGatewayApi? PropagateTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateGatewayRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && InfrastructureRoleArn.ValueEquals(other.InfrastructureRoleArn)
            && ClientToken.ValueEquals(other.ClientToken)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && Configuration.ValueEquals(other.Configuration)
            && Tags.ValueEquals(other.Tags)
            && PropagateTags.ValueEquals(other.PropagateTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(InfrastructureRoleArn);
        hash.AddValue(ClientToken);
        hash.AddValue(DeletionProtection);
        hash.AddValue(Configuration);
        hash.AddValue(Tags);
        hash.AddValue(PropagateTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
