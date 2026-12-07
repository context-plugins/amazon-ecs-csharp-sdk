using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The name of the managed agent. When the execute command feature is turned on, the managed agent name is ExecuteCommandAgent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAmazonEc2ContainerServiceTasksApi>))]
public sealed class NameAmazonEc2ContainerServiceTasksApi : OpenStringEnum<NameAmazonEc2ContainerServiceTasksApi>
{
    private NameAmazonEc2ContainerServiceTasksApi(string value) : base(value)
    {
    }

    public static readonly NameAmazonEc2ContainerServiceTasksApi ExecuteCommandAgent = new("ExecuteCommandAgent");

    public TResult Match<TResult>(Func<TResult> onExecuteCommandAgent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExecuteCommandAgent => onExecuteCommandAgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onExecuteCommandAgent, Action<string> otherwise)
    {
        if (this == ExecuteCommandAgent) onExecuteCommandAgent();
        else otherwise(Value);
    }
}
