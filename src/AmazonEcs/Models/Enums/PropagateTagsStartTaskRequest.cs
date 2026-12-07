using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether to propagate the tags from the task definition or the service to the task. If no value is specified, the tags aren't propagated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsStartTaskRequest>))]
public sealed class PropagateTagsStartTaskRequest : OpenStringEnum<PropagateTagsStartTaskRequest>
{
    private PropagateTagsStartTaskRequest(string value) : base(value)
    {
    }

    public static readonly PropagateTagsStartTaskRequest TaskDefinition = new("TASK_DEFINITION");

    public static readonly PropagateTagsStartTaskRequest Service = new("SERVICE");

    public static readonly PropagateTagsStartTaskRequest None = new("NONE");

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
