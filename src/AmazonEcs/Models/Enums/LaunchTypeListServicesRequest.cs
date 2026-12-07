using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The launch type to use when filtering the ListServices results.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchTypeListServicesRequest>))]
public sealed class LaunchTypeListServicesRequest : OpenStringEnum<LaunchTypeListServicesRequest>
{
    private LaunchTypeListServicesRequest(string value) : base(value)
    {
    }

    public static readonly LaunchTypeListServicesRequest Ec2 = new("EC2");

    public static readonly LaunchTypeListServicesRequest Fargate = new("FARGATE");

    public static readonly LaunchTypeListServicesRequest External = new("EXTERNAL");

    public static readonly LaunchTypeListServicesRequest ManagedInstances = new("MANAGED_INSTANCES");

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
