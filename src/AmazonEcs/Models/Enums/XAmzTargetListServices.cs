using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListServices>))]
public sealed class XAmzTargetListServices : OpenStringEnum<XAmzTargetListServices>
{
    private XAmzTargetListServices(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListServices AmazonEc2ContainerServiceV20141113ListServices = new(
        "AmazonEC2ContainerServiceV20141113.ListServices");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListServices,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListServices => onAmazonEc2ContainerServiceV20141113ListServices(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListServices, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113ListServices) onAmazonEc2ContainerServiceV20141113ListServices();
        else otherwise(Value);
    }
}
