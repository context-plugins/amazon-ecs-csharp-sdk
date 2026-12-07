using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSubmitTaskStateChange>))]
public sealed class XAmzTargetSubmitTaskStateChange : OpenStringEnum<XAmzTargetSubmitTaskStateChange>
{
    private XAmzTargetSubmitTaskStateChange(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSubmitTaskStateChange AmazonEc2ContainerServiceV20141113SubmitTaskStateChange = new(
        "AmazonEC2ContainerServiceV20141113.SubmitTaskStateChange");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113SubmitTaskStateChange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113SubmitTaskStateChange => onAmazonEc2ContainerServiceV20141113SubmitTaskStateChange(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113SubmitTaskStateChange, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113SubmitTaskStateChange) onAmazonEc2ContainerServiceV20141113SubmitTaskStateChange();
        else otherwise(Value);
    }
}
