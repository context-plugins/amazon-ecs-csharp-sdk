using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDaemons>))]
public sealed class XAmzTargetListDaemons : OpenStringEnum<XAmzTargetListDaemons>
{
    private XAmzTargetListDaemons(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDaemons AmazonEc2ContainerServiceV20141113ListDaemons = new(
        "AmazonEC2ContainerServiceV20141113.ListDaemons");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListDaemons,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListDaemons => onAmazonEc2ContainerServiceV20141113ListDaemons(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListDaemons, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113ListDaemons) onAmazonEc2ContainerServiceV20141113ListDaemons();
        else otherwise(Value);
    }
}
