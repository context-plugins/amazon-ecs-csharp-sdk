using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Filters the container instances by status. For example, if you specify the DRAINING status, the results include only container instances that have been set to DRAINING using UpdateContainerInstancesState. If you don't specify this parameter, the The default is to include container instances set to all states other than INACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusListContainerInstancesRequest>))]
public sealed class StatusListContainerInstancesRequest : OpenStringEnum<StatusListContainerInstancesRequest>
{
    private StatusListContainerInstancesRequest(string value) : base(value)
    {
    }

    public static readonly StatusListContainerInstancesRequest Active = new("ACTIVE");

    public static readonly StatusListContainerInstancesRequest Draining = new("DRAINING");

    public static readonly StatusListContainerInstancesRequest Registering = new("REGISTERING");

    public static readonly StatusListContainerInstancesRequest Deregistering = new("DEREGISTERING");

    public static readonly StatusListContainerInstancesRequest RegistrationFailed = new("REGISTRATION_FAILED");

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
