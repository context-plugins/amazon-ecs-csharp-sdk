using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The action to take on the paused lifecycle hook. Valid values are: CONTINUE - Proceeds the deployment to the next lifecycle stage. ROLLBACK - Rolls back the deployment to the previous service revision. If no value is specified, the default action is CONTINUE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAmazonEc2ContainerServiceOperationsApi>))]
public sealed class ActionAmazonEc2ContainerServiceOperationsApi : OpenStringEnum<ActionAmazonEc2ContainerServiceOperationsApi>
{
    private ActionAmazonEc2ContainerServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly ActionAmazonEc2ContainerServiceOperationsApi Rollback = new("ROLLBACK");

    public static readonly ActionAmazonEc2ContainerServiceOperationsApi Continue = new("CONTINUE");

    public TResult Match<TResult>(Func<TResult> onRollback,
        Func<TResult> onContinue,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rollback => onRollback(),
            _ when this == Continue => onContinue(),
            _ => otherwise(Value)
        };

    public void Match(Action onRollback, Action onContinue, Action<string> otherwise)
    {
        if (this == Rollback) onRollback();
        else if (this == Continue) onContinue();
        else otherwise(Value);
    }
}
