using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record DaemonLinuxParameters
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capabilities")]
    public KernelCapabilities? Capabilities { get; init; }

    /// <summary>
    /// Any host devices to expose to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("devices")]
    public IReadOnlyList<Device>? Devices { get; init; }

    /// <summary>
    /// Run an init process inside the container that forwards signals and reaps processes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initProcessEnabled")]
    public bool? InitProcessEnabled { get; init; }

    /// <summary>
    /// The container path, mount options, and size (in MiB) of the tmpfs mount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tmpfs")]
    public IReadOnlyList<Tmpfs>? Tmpfs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DaemonLinuxParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Capabilities.ValueEquals(other.Capabilities)
            && Devices.ValueEquals(other.Devices)
            && InitProcessEnabled.ValueEquals(other.InitProcessEnabled)
            && Tmpfs.ValueEquals(other.Tmpfs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Capabilities);
        hash.AddValue(Devices);
        hash.AddValue(InitProcessEnabled);
        hash.AddValue(Tmpfs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
