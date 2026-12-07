using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// Specifies whether to propagate tags from the capacity provider to the Amazon ECS Managed Instances. When enabled, tags applied to the capacity provider are automatically applied to all instances launched by this provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsCreateManagedInstancesProviderConfiguration>))]
public sealed class PropagateTagsCreateManagedInstancesProviderConfiguration : OpenStringEnum<PropagateTagsCreateManagedInstancesProviderConfiguration>
{
    private PropagateTagsCreateManagedInstancesProviderConfiguration(string value) : base(value)
    {
    }

    public static readonly PropagateTagsCreateManagedInstancesProviderConfiguration CapacityProvider = new(
        "CAPACITY_PROVIDER");

    public static readonly PropagateTagsCreateManagedInstancesProviderConfiguration None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onCapacityProvider,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityProvider => onCapacityProvider(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityProvider, Action onNone, Action<string> otherwise)
    {
        if (this == CapacityProvider) onCapacityProvider();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
