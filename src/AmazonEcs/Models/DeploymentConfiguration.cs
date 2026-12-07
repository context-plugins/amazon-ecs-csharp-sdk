using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Extensions;
using AmazonEcs.Core.Models;
using AmazonEcs.Models.Enums;

namespace AmazonEcs.Models;

public record DeploymentConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentCircuitBreaker")]
    public DeploymentCircuitBreaker? DeploymentCircuitBreaker { get; init; }

    /// <summary>
    /// If a service is using the rolling update (ECS) deployment type, the maximumPercent parameter represents an upper limit on the number of your service's tasks that are allowed in the RUNNING or PENDING state during a deployment, as a percentage of the desiredCount (rounded down to the nearest integer). This parameter enables you to define the deployment batch size. For example, if your service is using the REPLICA service scheduler and has a desiredCount of four tasks and a maximumPercent value of 200%, the scheduler may start four new tasks before stopping the four older tasks (provided that th
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumPercent")]
    public int? MaximumPercent { get; init; }

    /// <summary>
    /// If a service is using the rolling update (ECS) deployment type, the minimumHealthyPercent represents a lower limit on the number of your service's tasks that must remain in the RUNNING state during a deployment, as a percentage of the desiredCount (rounded up to the nearest integer). This parameter enables you to deploy without using additional cluster capacity. For example, if your service has a desiredCount of four tasks and a minimumHealthyPercent of 50%, the service scheduler may stop two existing tasks to free up cluster capacity before starting two new tasks. If any tasks are unhealthy a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimumHealthyPercent")]
    public int? MinimumHealthyPercent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarms")]
    public DeploymentAlarms? Alarms { get; init; }

    /// <summary>
    /// The deployment strategy for the service. Choose from these valid values: ROLLING - When you create a service which uses the rolling update (ROLLING) deployment strategy, the Amazon ECS service scheduler replaces the currently running tasks with new tasks. The number of tasks that Amazon ECS adds or removes from the service during a rolling update is controlled by the service deployment configuration. BLUE_GREEN - A blue/green deployment strategy (BLUE_GREEN) is a release methodology that reduces downtime and risk by running two identical production environments called blue and green. With Amaz
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strategy")]
    public Strategy? Strategy { get; init; }

    /// <summary>
    /// The time period when both blue and green service revisions are running simultaneously after the production traffic has shifted. You must provide this parameter when you use the BLUE_GREEN deployment strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bakeTimeInMinutes")]
    public int? BakeTimeInMinutes { get; init; }

    /// <summary>
    /// An array of deployment lifecycle hook objects to run custom logic or pause the deployment at specific stages of the deployment lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleHooks")]
    public IReadOnlyList<DeploymentLifecycleHook>? LifecycleHooks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linearConfiguration")]
    public LinearConfiguration? LinearConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canaryConfiguration")]
    public CanaryConfiguration? CanaryConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("earlySuccessCriteria")]
    public DeploymentEarlySuccessCriteria? EarlySuccessCriteria { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeploymentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeploymentCircuitBreaker.ValueEquals(other.DeploymentCircuitBreaker)
            && MaximumPercent.ValueEquals(other.MaximumPercent)
            && MinimumHealthyPercent.ValueEquals(other.MinimumHealthyPercent)
            && Alarms.ValueEquals(other.Alarms)
            && Strategy.ValueEquals(other.Strategy)
            && BakeTimeInMinutes.ValueEquals(other.BakeTimeInMinutes)
            && LifecycleHooks.ValueEquals(other.LifecycleHooks)
            && LinearConfiguration.ValueEquals(other.LinearConfiguration)
            && CanaryConfiguration.ValueEquals(other.CanaryConfiguration)
            && EarlySuccessCriteria.ValueEquals(other.EarlySuccessCriteria)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeploymentCircuitBreaker);
        hash.AddValue(MaximumPercent);
        hash.AddValue(MinimumHealthyPercent);
        hash.AddValue(Alarms);
        hash.AddValue(Strategy);
        hash.AddValue(BakeTimeInMinutes);
        hash.AddValue(LifecycleHooks);
        hash.AddValue(LinearConfiguration);
        hash.AddValue(CanaryConfiguration);
        hash.AddValue(EarlySuccessCriteria);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
