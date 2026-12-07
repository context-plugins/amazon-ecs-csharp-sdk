using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The deployment controller type to use. The deployment controller is the mechanism that determines how tasks are deployed for your service. The valid options are: ECS When you create a service which uses the ECS deployment controller, you can choose between the following deployment strategies: ROLLING: When you create a service which uses the rolling update (ROLLING) deployment strategy, the Amazon ECS service scheduler replaces the currently running tasks with new tasks. The number of tasks that Amazon ECS adds or removes from the service during a rolling update is controlled by the service de
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDeploymentController>))]
public sealed class TypeDeploymentController : OpenStringEnum<TypeDeploymentController>
{
    private TypeDeploymentController(string value) : base(value)
    {
    }

    public static readonly TypeDeploymentController Ecs = new("ECS");

    public static readonly TypeDeploymentController CodeDeploy = new("CODE_DEPLOY");

    public static readonly TypeDeploymentController External = new("EXTERNAL");

    public TResult Match<TResult>(Func<TResult> onEcs,
        Func<TResult> onCodeDeploy,
        Func<TResult> onExternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ecs => onEcs(),
            _ when this == CodeDeploy => onCodeDeploy(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onEcs, Action onCodeDeploy, Action onExternal, Action<string> otherwise)
    {
        if (this == Ecs) onEcs();
        else if (this == CodeDeploy) onCodeDeploy();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
