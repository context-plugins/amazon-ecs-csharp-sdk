using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The launch type the tasks in the service are using. For more information, see Amazon ECS Launch Types in the Amazon Elastic Container Service Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchTypeDeployment>))]
public sealed class LaunchTypeDeployment : OpenStringEnum<LaunchTypeDeployment>
{
    private LaunchTypeDeployment(string value) : base(value)
    {
    }

    public static readonly LaunchTypeDeployment Ec2 = new("EC2");

    public static readonly LaunchTypeDeployment Fargate = new("FARGATE");

    public static readonly LaunchTypeDeployment External = new("EXTERNAL");

    public static readonly LaunchTypeDeployment ManagedInstances = new("MANAGED_INSTANCES");

    public TResult Match<TResult>(Func<TResult> onEc2,
        Func<TResult> onFargate,
        Func<TResult> onExternal,
        Func<TResult> onManagedInstances,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2 => onEc2(),
            _ when this == Fargate => onFargate(),
            _ when this == External => onExternal(),
            _ when this == ManagedInstances => onManagedInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2,
        Action onFargate,
        Action onExternal,
        Action onManagedInstances,
        Action<string> otherwise)
    {
        if (this == Ec2) onEc2();
        else if (this == Fargate) onFargate();
        else if (this == External) onExternal();
        else if (this == ManagedInstances) onManagedInstances();
        else otherwise(Value);
    }
}
