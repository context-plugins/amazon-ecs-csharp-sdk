using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<LifecycleStage>))]
public sealed class LifecycleStage : OpenStringEnum<LifecycleStage>
{
    private LifecycleStage(string value) : base(value)
    {
    }

    public static readonly LifecycleStage ReconcileService = new("RECONCILE_SERVICE");

    public static readonly LifecycleStage PreScaleUp = new("PRE_SCALE_UP");

    public static readonly LifecycleStage PostScaleUp = new("POST_SCALE_UP");

    public static readonly LifecycleStage TestTrafficShift = new("TEST_TRAFFIC_SHIFT");

    public static readonly LifecycleStage PostTestTrafficShift = new("POST_TEST_TRAFFIC_SHIFT");

    public static readonly LifecycleStage PreProductionTrafficShift = new("PRE_PRODUCTION_TRAFFIC_SHIFT");

    public static readonly LifecycleStage ProductionTrafficShift = new("PRODUCTION_TRAFFIC_SHIFT");

    public static readonly LifecycleStage PostProductionTrafficShift = new("POST_PRODUCTION_TRAFFIC_SHIFT");

    public TResult Match<TResult>(Func<TResult> onReconcileService,
        Func<TResult> onPreScaleUp,
        Func<TResult> onPostScaleUp,
        Func<TResult> onTestTrafficShift,
        Func<TResult> onPostTestTrafficShift,
        Func<TResult> onPreProductionTrafficShift,
        Func<TResult> onProductionTrafficShift,
        Func<TResult> onPostProductionTrafficShift,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReconcileService => onReconcileService(),
            _ when this == PreScaleUp => onPreScaleUp(),
            _ when this == PostScaleUp => onPostScaleUp(),
            _ when this == TestTrafficShift => onTestTrafficShift(),
            _ when this == PostTestTrafficShift => onPostTestTrafficShift(),
            _ when this == PreProductionTrafficShift => onPreProductionTrafficShift(),
            _ when this == ProductionTrafficShift => onProductionTrafficShift(),
            _ when this == PostProductionTrafficShift => onPostProductionTrafficShift(),
            _ => otherwise(Value)
        };

    public void Match(Action onReconcileService,
        Action onPreScaleUp,
        Action onPostScaleUp,
        Action onTestTrafficShift,
        Action onPostTestTrafficShift,
        Action onPreProductionTrafficShift,
        Action onProductionTrafficShift,
        Action onPostProductionTrafficShift,
        Action<string> otherwise)
    {
        if (this == ReconcileService) onReconcileService();
        else if (this == PreScaleUp) onPreScaleUp();
        else if (this == PostScaleUp) onPostScaleUp();
        else if (this == TestTrafficShift) onTestTrafficShift();
        else if (this == PostTestTrafficShift) onPostTestTrafficShift();
        else if (this == PreProductionTrafficShift) onPreProductionTrafficShift();
        else if (this == ProductionTrafficShift) onProductionTrafficShift();
        else if (this == PostProductionTrafficShift) onPostProductionTrafficShift();
        else otherwise(Value);
    }
}
