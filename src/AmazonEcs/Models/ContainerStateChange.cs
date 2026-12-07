using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record ContainerStateChange
{
    /// <summary>
    /// The name of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerName")]
    public string? ContainerName { get; init; }

    /// <summary>
    /// The container image SHA 256 digest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageDigest")]
    public string? ImageDigest { get; init; }

    /// <summary>
    /// The ID of the Docker container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeId")]
    public string? RuntimeId { get; init; }

    /// <summary>
    /// The exit code for the container, if the state change is a result of the container exiting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exitCode")]
    public int? ExitCode { get; init; }

    /// <summary>
    /// Any network bindings that are associated with the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkBindings")]
    public IReadOnlyList<NetworkBinding>? NetworkBindings { get; init; }

    /// <summary>
    /// The reason for the state change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The status of the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContainerStateChange? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContainerName.ValueEquals(other.ContainerName)
            && ImageDigest.ValueEquals(other.ImageDigest)
            && RuntimeId.ValueEquals(other.RuntimeId)
            && ExitCode.ValueEquals(other.ExitCode)
            && NetworkBindings.ValueEquals(other.NetworkBindings)
            && Reason.ValueEquals(other.Reason)
            && Status.ValueEquals(other.Status)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContainerName);
        hash.AddValue(ImageDigest);
        hash.AddValue(RuntimeId);
        hash.AddValue(ExitCode);
        hash.AddValue(NetworkBindings);
        hash.AddValue(Reason);
        hash.AddValue(Status);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
