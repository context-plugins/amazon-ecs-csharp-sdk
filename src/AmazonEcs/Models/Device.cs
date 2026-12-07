using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record Device
{
    /// <summary>
    /// The path for the device on the host container instance.
    /// </summary>
    [JsonPropertyName("hostPath")]
    public required string HostPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The path inside the container at which to expose the host device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerPath")]
    public string? ContainerPath { get; init; }

    /// <summary>
    /// The explicit permissions to provide to the container for the device. By default, the container has permissions for read, write, and mknod for the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("permissions")]
    public IReadOnlyList<Permission>? Permissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Device? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HostPath.ValueEquals(other.HostPath)
            && ContainerPath.ValueEquals(other.ContainerPath)
            && Permissions.ValueEquals(other.Permissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HostPath);
        hash.AddValue(ContainerPath);
        hash.AddValue(Permissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
