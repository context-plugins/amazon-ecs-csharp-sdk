using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListServicesByNamespace>))]
public sealed class XAmzTargetListServicesByNamespace : OpenStringEnum<XAmzTargetListServicesByNamespace>
{
    private XAmzTargetListServicesByNamespace(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListServicesByNamespace AmazonEc2ContainerServiceV20141113ListServicesByNamespace = new(
        "AmazonEC2ContainerServiceV20141113.ListServicesByNamespace");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListServicesByNamespace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListServicesByNamespace => onAmazonEc2ContainerServiceV20141113ListServicesByNamespace(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListServicesByNamespace, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113ListServicesByNamespace) onAmazonEc2ContainerServiceV20141113ListServicesByNamespace();
        else otherwise(Value);
    }
}
