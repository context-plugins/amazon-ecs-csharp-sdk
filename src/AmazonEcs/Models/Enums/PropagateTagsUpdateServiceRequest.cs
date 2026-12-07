using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Determines whether to propagate the tags from the task definition or the service to the task. If no value is specified, the tags aren't propagated. Only tasks launched after the update will reflect the update. To update the tags on all tasks, set forceNewDeployment to true, so that Amazon ECS starts new tasks with the updated tags. This parameter doesn't trigger a new service deployment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsUpdateServiceRequest>))]
public sealed class PropagateTagsUpdateServiceRequest : OpenStringEnum<PropagateTagsUpdateServiceRequest>
{
    private PropagateTagsUpdateServiceRequest(string value) : base(value)
    {
    }

    public static readonly PropagateTagsUpdateServiceRequest TaskDefinition = new("TASK_DEFINITION");

    public static readonly PropagateTagsUpdateServiceRequest Service = new("SERVICE");

    public static readonly PropagateTagsUpdateServiceRequest None = new("NONE");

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
