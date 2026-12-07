using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of action the lifecycle hook performs. Valid values are: AWS_LAMBDA - Invokes a Lambda function at the specified lifecycle stage. This is the default value. PAUSE - Pauses the deployment at the specified lifecycle stage until you call ContinueServiceDeployment to continue or roll back. This field is optional. If not specified, the default value is AWS_LAMBDA.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetType>))]
public sealed class TargetType : OpenStringEnum<TargetType>
{
    private TargetType(string value) : base(value)
    {
    }

    public static readonly TargetType AwsLambda = new("AWS_LAMBDA");

    public static readonly TargetType Pause = new("PAUSE");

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
