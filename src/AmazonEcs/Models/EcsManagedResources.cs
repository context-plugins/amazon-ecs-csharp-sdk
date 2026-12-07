using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record EcsManagedResources
{
    /// <summary>
    /// The ingress paths and endpoints for the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingressPaths")]
    public IReadOnlyList<ManagedIngressPath>? IngressPaths { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScaling")]
    public ManagedAutoScaling? AutoScaling { get; init; }

    /// <summary>
    /// The CloudWatch metric alarms associated with the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricAlarms")]
    public IReadOnlyList<ManagedMetricAlarm>? MetricAlarms { get; init; }

    /// <summary>
    /// The security groups managed by the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceSecurityGroups")]
    public IReadOnlyList<ManagedSecurityGroup>? ServiceSecurityGroups { get; init; }

    /// <summary>
    /// The log groups managed by the Express service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroups")]
    public IReadOnlyList<ManagedLogGroup>? LogGroups { get; init; }

    /// <summary>
    /// The gateway-managed connections for the service revision, including the gateway routes and infrastructure that a gateway created for the service's connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gatewayConnections")]
    public IReadOnlyList<GatewayConnection>? GatewayConnections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsManagedResources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IngressPaths.ValueEquals(other.IngressPaths)
            && AutoScaling.ValueEquals(other.AutoScaling)
            && MetricAlarms.ValueEquals(other.MetricAlarms)
            && ServiceSecurityGroups.ValueEquals(other.ServiceSecurityGroups)
            && LogGroups.ValueEquals(other.LogGroups)
            && GatewayConnections.ValueEquals(other.GatewayConnections)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IngressPaths);
        hash.AddValue(AutoScaling);
        hash.AddValue(MetricAlarms);
        hash.AddValue(ServiceSecurityGroups);
        hash.AddValue(LogGroups);
        hash.AddValue(GatewayConnections);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
