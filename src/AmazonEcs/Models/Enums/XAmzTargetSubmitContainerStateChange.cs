using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSubmitContainerStateChange>))]
public sealed class XAmzTargetSubmitContainerStateChange : OpenStringEnum<XAmzTargetSubmitContainerStateChange>
{
    private XAmzTargetSubmitContainerStateChange(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSubmitContainerStateChange AmazonEc2ContainerServiceV20141113SubmitContainerStateChange = new(
        "AmazonEC2ContainerServiceV20141113.SubmitContainerStateChange");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113SubmitContainerStateChange,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113SubmitContainerStateChange => onAmazonEc2ContainerServiceV20141113SubmitContainerStateChange(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113SubmitContainerStateChange, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113SubmitContainerStateChange) onAmazonEc2ContainerServiceV20141113SubmitContainerStateChange();
        else otherwise(Value);
    }
}
