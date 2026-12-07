using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record UpdateClusterRequest
{
    /// <summary>
    /// The name of the cluster to modify the settings for.
    /// </summary>
    [JsonPropertyName("cluster")]
    public required string Cluster
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The cluster settings for your cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public IReadOnlyList<ClusterSetting>? Settings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public ClusterConfiguration? Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceConnectDefaults")]
    public ClusterServiceConnectDefaultsRequest? ServiceConnectDefaults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateClusterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Cluster.ValueEquals(other.Cluster)
            && Settings.ValueEquals(other.Settings)
            && Configuration.ValueEquals(other.Configuration)
            && ServiceConnectDefaults.ValueEquals(other.ServiceConnectDefaults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Cluster);
        hash.AddValue(Settings);
        hash.AddValue(Configuration);
        hash.AddValue(ServiceConnectDefaults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
