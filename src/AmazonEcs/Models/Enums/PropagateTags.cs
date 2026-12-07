using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether to propagate the tags from the task definition to the task. If no value is specified, the tags aren't propagated. Tags can only be propagated to the task during task creation. To add tags to a task after task creation, use the TagResource API action. You must set this to a value other than NONE when you use Cost Explorer. For more information, see Amazon ECS usage reports in the Amazon Elastic Container Service Developer Guide. The default is NONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTags>))]
public sealed class PropagateTags : OpenStringEnum<PropagateTags>
{
    private PropagateTags(string value) : base(value)
    {
    }

    public static readonly PropagateTags TaskDefinition = new("TASK_DEFINITION");

    public static readonly PropagateTags Service = new("SERVICE");

    public static readonly PropagateTags None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onTaskDefinition,
        Func<TResult> onService,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TaskDefinition => onTaskDefinition(),
            _ when this == Service => onService(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onTaskDefinition, Action onService, Action onNone, Action<string> otherwise)
    {
        if (this == TaskDefinition) onTaskDefinition();
        else if (this == Service) onService();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
