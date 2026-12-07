using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record RegisterContainerInstanceRequest
{
    /// <summary>
    /// The short name or full Amazon Resource Name (ARN) of the cluster to register your container instance with. If you do not specify a cluster, the default cluster is assumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cluster")]
    public string? Cluster { get; init; }

    /// <summary>
    /// The instance identity document for the EC2 instance to register. This document can be found by running the following command from the instance: curl http://169.254.169.254/latest/dynamic/instance-identity/document/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceIdentityDocument")]
    public string? InstanceIdentityDocument { get; init; }

    /// <summary>
    /// The instance identity document signature for the EC2 instance to register. This signature can be found by running the following command from the instance: curl http://169.254.169.254/latest/dynamic/instance-identity/signature/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceIdentityDocumentSignature")]
    public string? InstanceIdentityDocumentSignature { get; init; }

    /// <summary>
    /// The resources available on the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalResources")]
    public IReadOnlyList<Resource>? TotalResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("versionInfo")]
    public VersionInfo? VersionInfo { get; init; }

    /// <summary>
    /// The ARN of the container instance (if it was previously registered).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerInstanceArn")]
    public string? ContainerInstanceArn { get; init; }

    /// <summary>
    /// The container instance attributes that this container instance supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyList<AttributeModel>? Attributes { get; init; }

    /// <summary>
    /// The devices that are available on the container instance. The supported device types are GPUs and Neuron devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformDevices")]
    public IReadOnlyList<PlatformDevice>? PlatformDevices { get; init; }

    /// <summary>
    /// The metadata that you apply to the container instance to help you categorize and organize them. Each tag consists of a key and an optional value. You define both. The following basic restrictions apply to tags: Maximum number of tags per resource - 50 For each resource, each tag key must be unique, and each tag key can have only one value. Maximum key length - 128 Unicode characters in UTF-8 Maximum value length - 256 Unicode characters in UTF-8 If your tagging schema is used across multiple services and resources, remember that other services may have restrictions on allowed characters. Gener
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegisterContainerInstanceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cluster.ValueEquals(other.Cluster)
            && InstanceIdentityDocument.ValueEquals(other.InstanceIdentityDocument)
            && InstanceIdentityDocumentSignature.ValueEquals(other.InstanceIdentityDocumentSignature)
            && TotalResources.ValueEquals(other.TotalResources)
            && VersionInfo.ValueEquals(other.VersionInfo)
            && ContainerInstanceArn.ValueEquals(other.ContainerInstanceArn)
            && Attributes.ValueEquals(other.Attributes)
            && PlatformDevices.ValueEquals(other.PlatformDevices)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cluster);
        hash.AddValue(InstanceIdentityDocument);
        hash.AddValue(InstanceIdentityDocumentSignature);
        hash.AddValue(TotalResources);
        hash.AddValue(VersionInfo);
        hash.AddValue(ContainerInstanceArn);
        hash.AddValue(Attributes);
        hash.AddValue(PlatformDevices);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
