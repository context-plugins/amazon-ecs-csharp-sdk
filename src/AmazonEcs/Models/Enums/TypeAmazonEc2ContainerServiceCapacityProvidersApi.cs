using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of capacity provider. For Amazon ECS Managed Instances, this value is MANAGED_INSTANCES, indicating that Amazon ECS manages the underlying Amazon EC2 instances on your behalf.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonEc2ContainerServiceCapacityProvidersApi>))]
public sealed class TypeAmazonEc2ContainerServiceCapacityProvidersApi : OpenStringEnum<TypeAmazonEc2ContainerServiceCapacityProvidersApi>
{
    private TypeAmazonEc2ContainerServiceCapacityProvidersApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonEc2ContainerServiceCapacityProvidersApi Ec2Autoscaling = new("EC2_AUTOSCALING");

    public static readonly TypeAmazonEc2ContainerServiceCapacityProvidersApi ManagedInstances = new(
        "MANAGED_INSTANCES");

    public static readonly TypeAmazonEc2ContainerServiceCapacityProvidersApi Fargate = new("FARGATE");

    public static readonly TypeAmazonEc2ContainerServiceCapacityProvidersApi FargateSpot = new("FARGATE_SPOT");

    public TResult Match<TResult>(Func<TResult> onEc2Autoscaling,
        Func<TResult> onManagedInstances,
        Func<TResult> onFargate,
        Func<TResult> onFargateSpot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2Autoscaling => onEc2Autoscaling(),
            _ when this == ManagedInstances => onManagedInstances(),
            _ when this == Fargate => onFargate(),
            _ when this == FargateSpot => onFargateSpot(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2Autoscaling,
        Action onManagedInstances,
        Action onFargate,
        Action onFargateSpot,
        Action<string> otherwise)
    {
        if (this == Ec2Autoscaling) onEc2Autoscaling();
        else if (this == ManagedInstances) onManagedInstances();
        else if (this == Fargate) onFargate();
        else if (this == FargateSpot) onFargateSpot();
        else otherwise(Value);
    }
}
