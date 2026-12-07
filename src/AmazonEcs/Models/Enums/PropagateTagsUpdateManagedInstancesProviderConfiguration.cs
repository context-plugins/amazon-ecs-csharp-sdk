using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The updated tag propagation setting. When changed, this affects only new instances launched after the update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTagsUpdateManagedInstancesProviderConfiguration>))]
public sealed class PropagateTagsUpdateManagedInstancesProviderConfiguration : OpenStringEnum<PropagateTagsUpdateManagedInstancesProviderConfiguration>
{
    private PropagateTagsUpdateManagedInstancesProviderConfiguration(string value) : base(value)
    {
    }

    public static readonly PropagateTagsUpdateManagedInstancesProviderConfiguration CapacityProvider = new(
        "CAPACITY_PROVIDER");

    public static readonly PropagateTagsUpdateManagedInstancesProviderConfiguration None = new("NONE");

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
