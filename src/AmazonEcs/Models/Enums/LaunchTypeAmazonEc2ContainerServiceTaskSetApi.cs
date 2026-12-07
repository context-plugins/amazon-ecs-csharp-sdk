using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The launch type that new tasks in the task set uses. For more information, see Amazon ECS launch types in the Amazon Elastic Container Service Developer Guide. If a launchType is specified, the capacityProviderStrategy parameter must be omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchTypeAmazonEc2ContainerServiceTaskSetApi>))]
public sealed class LaunchTypeAmazonEc2ContainerServiceTaskSetApi : OpenStringEnum<LaunchTypeAmazonEc2ContainerServiceTaskSetApi>
{
    private LaunchTypeAmazonEc2ContainerServiceTaskSetApi(string value) : base(value)
    {
    }

    public static readonly LaunchTypeAmazonEc2ContainerServiceTaskSetApi Ec2 = new("EC2");

    public static readonly LaunchTypeAmazonEc2ContainerServiceTaskSetApi Fargate = new("FARGATE");

    public static readonly LaunchTypeAmazonEc2ContainerServiceTaskSetApi External = new("EXTERNAL");

    public static readonly LaunchTypeAmazonEc2ContainerServiceTaskSetApi ManagedInstances = new("MANAGED_INSTANCES");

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
