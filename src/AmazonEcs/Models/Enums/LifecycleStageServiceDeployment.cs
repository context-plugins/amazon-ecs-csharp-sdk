using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The current lifecycle stage of the deployment. Possible values include: RECONCILE_SERVICE The reconciliation stage that only happens when you start a new service deployment with more than 1 service revision in an ACTIVE state. PRE_SCALE_UP The green service revision has not started. The blue service revision is handling 100% of the production traffic. There is no test traffic. SCALE_UP The stage when the green service revision scales up to 100% and launches new tasks. The green service revision is not serving any traffic at this point. POST_SCALE_UP The green service revision has started. The
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleStageServiceDeployment>))]
public sealed class LifecycleStageServiceDeployment : OpenStringEnum<LifecycleStageServiceDeployment>
{
    private LifecycleStageServiceDeployment(string value) : base(value)
    {
    }

    public static readonly LifecycleStageServiceDeployment ReconcileService = new("RECONCILE_SERVICE");

    public static readonly LifecycleStageServiceDeployment PreScaleUp = new("PRE_SCALE_UP");

    public static readonly LifecycleStageServiceDeployment ScaleUp = new("SCALE_UP");

    public static readonly LifecycleStageServiceDeployment PostScaleUp = new("POST_SCALE_UP");

    public static readonly LifecycleStageServiceDeployment TestTrafficShift = new("TEST_TRAFFIC_SHIFT");

    public static readonly LifecycleStageServiceDeployment PostTestTrafficShift = new("POST_TEST_TRAFFIC_SHIFT");

    public static readonly LifecycleStageServiceDeployment ProductionTrafficShift = new("PRODUCTION_TRAFFIC_SHIFT");

    public static readonly LifecycleStageServiceDeployment PostProductionTrafficShift = new(
        "POST_PRODUCTION_TRAFFIC_SHIFT");

    public static readonly LifecycleStageServiceDeployment BakeTime = new("BAKE_TIME");

    public static readonly LifecycleStageServiceDeployment CleanUp = new("CLEAN_UP");

    public TResult Match<TResult>(Func<TResult> onReconcileService,
        Func<TResult> onPreScaleUp,
        Func<TResult> onScaleUp,
        Func<TResult> onPostScaleUp,
        Func<TResult> onTestTrafficShift,
        Func<TResult> onPostTestTrafficShift,
        Func<TResult> onProductionTrafficShift,
        Func<TResult> onPostProductionTrafficShift,
        Func<TResult> onBakeTime,
        Func<TResult> onCleanUp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReconcileService => onReconcileService(),
            _ when this == PreScaleUp => onPreScaleUp(),
            _ when this == ScaleUp => onScaleUp(),
            _ when this == PostScaleUp => onPostScaleUp(),
            _ when this == TestTrafficShift => onTestTrafficShift(),
            _ when this == PostTestTrafficShift => onPostTestTrafficShift(),
            _ when this == ProductionTrafficShift => onProductionTrafficShift(),
            _ when this == PostProductionTrafficShift => onPostProductionTrafficShift(),
            _ when this == BakeTime => onBakeTime(),
            _ when this == CleanUp => onCleanUp(),
            _ => otherwise(Value)
        };

    public void Match(Action onReconcileService,
        Action onPreScaleUp,
        Action onScaleUp,
        Action onPostScaleUp,
        Action onTestTrafficShift,
        Action onPostTestTrafficShift,
        Action onProductionTrafficShift,
        Action onPostProductionTrafficShift,
        Action onBakeTime,
        Action onCleanUp,
        Action<string> otherwise)
    {
        if (this == ReconcileService) onReconcileService();
        else if (this == PreScaleUp) onPreScaleUp();
        else if (this == ScaleUp) onScaleUp();
        else if (this == PostScaleUp) onPostScaleUp();
        else if (this == TestTrafficShift) onTestTrafficShift();
        else if (this == PostTestTrafficShift) onPostTestTrafficShift();
        else if (this == ProductionTrafficShift) onProductionTrafficShift();
        else if (this == PostProductionTrafficShift) onPostProductionTrafficShift();
        else if (this == BakeTime) onBakeTime();
        else if (this == CleanUp) onCleanUp();
        else otherwise(Value);
    }
}
