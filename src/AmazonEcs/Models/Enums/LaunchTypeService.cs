using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The launch type the service is using. When using the DescribeServices API, this field is omitted if the service was created using a capacity provider strategy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchTypeService>))]
public sealed class LaunchTypeService : OpenStringEnum<LaunchTypeService>
{
    private LaunchTypeService(string value) : base(value)
    {
    }

    public static readonly LaunchTypeService Ec2 = new("EC2");

    public static readonly LaunchTypeService Fargate = new("FARGATE");

    public static readonly LaunchTypeService External = new("EXTERNAL");

    public static readonly LaunchTypeService ManagedInstances = new("MANAGED_INSTANCES");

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
