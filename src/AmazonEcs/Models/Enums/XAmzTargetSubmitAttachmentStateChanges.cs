using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSubmitAttachmentStateChanges>))]
public sealed class XAmzTargetSubmitAttachmentStateChanges : OpenStringEnum<XAmzTargetSubmitAttachmentStateChanges>
{
    private XAmzTargetSubmitAttachmentStateChanges(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSubmitAttachmentStateChanges AmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges = new(
        "AmazonEC2ContainerServiceV20141113.SubmitAttachmentStateChanges");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges => onAmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges, Action<string> otherwise)
    {
        if (this ==
            AmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges) onAmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges();
        else otherwise(Value);
    }
}
