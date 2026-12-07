using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAttributes>))]
public sealed class XAmzTargetDeleteAttributes : OpenStringEnum<XAmzTargetDeleteAttributes>
{
    private XAmzTargetDeleteAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAttributes AmazonEc2ContainerServiceV20141113DeleteAttributes = new(
        "AmazonEC2ContainerServiceV20141113.DeleteAttributes");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113DeleteAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113DeleteAttributes => onAmazonEc2ContainerServiceV20141113DeleteAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113DeleteAttributes, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113DeleteAttributes) onAmazonEc2ContainerServiceV20141113DeleteAttributes();
        else otherwise(Value);
    }
}
