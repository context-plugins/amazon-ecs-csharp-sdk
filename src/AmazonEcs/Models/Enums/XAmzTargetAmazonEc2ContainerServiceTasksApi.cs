using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEc2ContainerServiceTasksApi>))]
public sealed class XAmzTargetAmazonEc2ContainerServiceTasksApi : OpenStringEnum<XAmzTargetAmazonEc2ContainerServiceTasksApi>
{
    private XAmzTargetAmazonEc2ContainerServiceTasksApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEc2ContainerServiceTasksApi AmazonEc2ContainerServiceV20141113ListTasks = new(
        "AmazonEC2ContainerServiceV20141113.ListTasks");

    public TResult Match<TResult>(Func<TResult> onAmazonEc2ContainerServiceV20141113ListTasks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AmazonEc2ContainerServiceV20141113ListTasks => onAmazonEc2ContainerServiceV20141113ListTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonEc2ContainerServiceV20141113ListTasks, Action<string> otherwise)
    {
        if (this == AmazonEc2ContainerServiceV20141113ListTasks) onAmazonEc2ContainerServiceV20141113ListTasks();
        else otherwise(Value);
    }
}
