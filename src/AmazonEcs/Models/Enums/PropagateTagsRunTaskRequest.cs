using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether to propagate the tags from the task definition to the task. If no value is specified, the tags aren't propagated. Tags can only be propagated to the task during task creation. To add tags to a task after task creation, use theTagResource API action. An error will be received if you specify the SERVICE option when running a task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsRunTaskRequest>))]
public sealed class PropagateTagsRunTaskRequest : OpenStringEnum<PropagateTagsRunTaskRequest>
{
    private PropagateTagsRunTaskRequest(string value) : base(value)
    {
    }

    public static readonly PropagateTagsRunTaskRequest TaskDefinition = new("TASK_DEFINITION");

    public static readonly PropagateTagsRunTaskRequest Service = new("SERVICE");

    public static readonly PropagateTagsRunTaskRequest None = new("NONE");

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
