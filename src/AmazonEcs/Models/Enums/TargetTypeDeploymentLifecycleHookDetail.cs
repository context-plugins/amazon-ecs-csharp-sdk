using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of action the lifecycle hook performs, such as AWS_LAMBDA or PAUSE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTypeDeploymentLifecycleHookDetail>))]
public sealed class TargetTypeDeploymentLifecycleHookDetail : OpenStringEnum<TargetTypeDeploymentLifecycleHookDetail>
{
    private TargetTypeDeploymentLifecycleHookDetail(string value) : base(value)
    {
    }

    public static readonly TargetTypeDeploymentLifecycleHookDetail AwsLambda = new("AWS_LAMBDA");

    public static readonly TargetTypeDeploymentLifecycleHookDetail Pause = new("PAUSE");

    public TResult Match<TResult>(Func<TResult> onAwsLambda, Func<TResult> onPause, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsLambda => onAwsLambda(),
            _ when this == Pause => onPause(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsLambda, Action onPause, Action<string> otherwise)
    {
        if (this == AwsLambda) onAwsLambda();
        else if (this == Pause) onPause();
        else otherwise(Value);
    }
}
