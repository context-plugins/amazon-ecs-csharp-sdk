using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record ServiceDeployment
{
    /// <summary>
    /// The ARN of the service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceDeploymentArn")]
    public string? ServiceDeploymentArn { get; init; }

    /// <summary>
    /// The ARN of the service for this service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceArn")]
    public string? ServiceArn { get; init; }

    /// <summary>
    /// The ARN of the cluster that hosts the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterArn")]
    public string? ClusterArn { get; init; }

    /// <summary>
    /// The time the service deployment was created. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The time the service deployment statred. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The time the service deployment finished. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finishedAt")]
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>
    /// The time the service deployment stopped. The format is yyyy-MM-dd HH:mm:ss.SSSSSS. The service deployment stops when any of the following actions happen: A user manually stops the deployment The rollback option is not in use for the failure detection mechanism (the circuit breaker or alarm-based) and the service fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stoppedAt")]
    public DateTimeOffset? StoppedAt { get; init; }

    /// <summary>
    /// The time that the service deployment was last updated. The format is yyyy-MM-dd HH:mm:ss.SSSSSS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The currently deployed workload configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceServiceRevisions")]
    public IReadOnlyList<ServiceRevisionSummary>? SourceServiceRevisions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetServiceRevision")]
    public ServiceRevisionSummary? TargetServiceRevision { get; init; }

    /// <summary>
    /// The service deployment state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusServiceDeployment? Status { get; init; }

    /// <summary>
    /// Information about why the service deployment is in the current status. For example, the circuit breaker detected a failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The current lifecycle stage of the deployment. Possible values include: RECONCILE_SERVICE The reconciliation stage that only happens when you start a new service deployment with more than 1 service revision in an ACTIVE state. PRE_SCALE_UP The green service revision has not started. The blue service revision is handling 100% of the production traffic. There is no test traffic. SCALE_UP The stage when the green service revision scales up to 100% and launches new tasks. The green service revision is not serving any traffic at this point. POST_SCALE_UP The green service revision has started. The
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStage")]
    public LifecycleStageServiceDeployment? LifecycleStage { get; init; }

    /// <summary>
    /// The details of the lifecycle hooks for the current service deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleHookDetails")]
    public IReadOnlyList<DeploymentLifecycleHookDetail>? LifecycleHookDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfiguration")]
    public DeploymentConfiguration? DeploymentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollback")]
    public Rollback? Rollback { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentCircuitBreaker")]
    public ServiceDeploymentCircuitBreaker? DeploymentCircuitBreaker { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarms")]
    public ServiceDeploymentAlarms? Alarms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceDeployment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceDeploymentArn.ValueEquals(other.ServiceDeploymentArn)
            && ServiceArn.ValueEquals(other.ServiceArn)
            && ClusterArn.ValueEquals(other.ClusterArn)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && FinishedAt.ValueEquals(other.FinishedAt)
            && StoppedAt.ValueEquals(other.StoppedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && SourceServiceRevisions.ValueEquals(other.SourceServiceRevisions)
            && TargetServiceRevision.ValueEquals(other.TargetServiceRevision)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && LifecycleStage.ValueEquals(other.LifecycleStage)
            && LifecycleHookDetails.ValueEquals(other.LifecycleHookDetails)
            && DeploymentConfiguration.ValueEquals(other.DeploymentConfiguration)
            && Rollback.ValueEquals(other.Rollback)
            && DeploymentCircuitBreaker.ValueEquals(other.DeploymentCircuitBreaker)
            && Alarms.ValueEquals(other.Alarms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceDeploymentArn);
        hash.AddValue(ServiceArn);
        hash.AddValue(ClusterArn);
        hash.AddValue(CreatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(FinishedAt);
        hash.AddValue(StoppedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(SourceServiceRevisions);
        hash.AddValue(TargetServiceRevision);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(LifecycleStage);
        hash.AddValue(LifecycleHookDetails);
        hash.AddValue(DeploymentConfiguration);
        hash.AddValue(Rollback);
        hash.AddValue(DeploymentCircuitBreaker);
        hash.AddValue(Alarms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
