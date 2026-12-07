using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Determines whether to propagate the tags from the task definition or the service to the task. If no value is specified, the tags aren't propagated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsService>))]
public sealed class PropagateTagsService : OpenStringEnum<PropagateTagsService>
{
    private PropagateTagsService(string value) : base(value)
    {
    }

    public static readonly PropagateTagsService TaskDefinition = new("TASK_DEFINITION");

    public static readonly PropagateTagsService Service = new("SERVICE");

    public static readonly PropagateTagsService None = new("NONE");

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
