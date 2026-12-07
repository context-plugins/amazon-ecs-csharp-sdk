using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAttributes>))]
public sealed class XAmzTargetPutAttributes : OpenStringEnum<XAmzTargetPutAttributes>
{
    private XAmzTargetPutAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAttributes AmazonEc2ContainerServiceV20141113PutAttributes = new(
        "AmazonEC2ContainerServiceV20141113.PutAttributes");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113PutAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113PutAttributes => onAmazonEc2ContainerServiceV20141113PutAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113PutAttributes, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113PutAttributes) onAmazonEc2ContainerServiceV20141113PutAttributes();
        else otherwise(Value);
    }
}
