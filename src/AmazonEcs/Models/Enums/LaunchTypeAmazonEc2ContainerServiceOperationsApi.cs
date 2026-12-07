using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The launch type the service revision uses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchTypeAmazonEc2ContainerServiceOperationsApi>))]
public sealed class LaunchTypeAmazonEc2ContainerServiceOperationsApi : OpenStringEnum<LaunchTypeAmazonEc2ContainerServiceOperationsApi>
{
    private LaunchTypeAmazonEc2ContainerServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly LaunchTypeAmazonEc2ContainerServiceOperationsApi Ec2 = new("EC2");

    public static readonly LaunchTypeAmazonEc2ContainerServiceOperationsApi Fargate = new("FARGATE");

    public static readonly LaunchTypeAmazonEc2ContainerServiceOperationsApi External = new("EXTERNAL");

    public static readonly LaunchTypeAmazonEc2ContainerServiceOperationsApi ManagedInstances = new("MANAGED_INSTANCES");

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
