using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The container instance state to update the container instance with. The only valid values for this action are ACTIVE and DRAINING. A container instance can only be updated to DRAINING status once it has reached an ACTIVE state. If a container instance is in REGISTERING, DEREGISTERING, or REGISTRATION_FAILED state you can describe the container instance but can't update the container instance state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateContainerInstancesStateRequest>))]
public sealed class StatusUpdateContainerInstancesStateRequest : OpenStringEnum<StatusUpdateContainerInstancesStateRequest>
{
    private StatusUpdateContainerInstancesStateRequest(string value) : base(value)
    {
    }

    public static readonly StatusUpdateContainerInstancesStateRequest Active = new("ACTIVE");

    public static readonly StatusUpdateContainerInstancesStateRequest Draining = new("DRAINING");

    public static readonly StatusUpdateContainerInstancesStateRequest Registering = new("REGISTERING");

    public static readonly StatusUpdateContainerInstancesStateRequest Deregistering = new("DEREGISTERING");

    public static readonly StatusUpdateContainerInstancesStateRequest RegistrationFailed = new("REGISTRATION_FAILED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDraining,
        Func<TResult> onRegistering,
        Func<TResult> onDeregistering,
        Func<TResult> onRegistrationFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Draining => onDraining(),
            _ when this == Registering => onRegistering(),
            _ when this == Deregistering => onDeregistering(),
            _ when this == RegistrationFailed => onRegistrationFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onDraining,
        Action onRegistering,
        Action onDeregistering,
        Action onRegistrationFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Draining) onDraining();
        else if (this == Registering) onRegistering();
        else if (this == Deregistering) onDeregistering();
        else if (this == RegistrationFailed) onRegistrationFailed();
        else otherwise(Value);
    }
}
