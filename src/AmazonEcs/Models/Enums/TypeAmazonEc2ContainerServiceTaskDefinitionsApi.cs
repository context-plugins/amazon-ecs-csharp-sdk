using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of resource to assign to a container.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonEc2ContainerServiceTaskDefinitionsApi>))]
public sealed class TypeAmazonEc2ContainerServiceTaskDefinitionsApi : OpenStringEnum<TypeAmazonEc2ContainerServiceTaskDefinitionsApi>
{
    private TypeAmazonEc2ContainerServiceTaskDefinitionsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonEc2ContainerServiceTaskDefinitionsApi Gpu = new("GPU");

    public static readonly TypeAmazonEc2ContainerServiceTaskDefinitionsApi InferenceAccelerator = new(
        "InferenceAccelerator");

    public static readonly TypeAmazonEc2ContainerServiceTaskDefinitionsApi NeuronDevice = new("NeuronDevice");

    public TResult Match<TResult>(Func<TResult> onGpu,
        Func<TResult> onInferenceAccelerator,
        Func<TResult> onNeuronDevice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gpu => onGpu(),
            _ when this == InferenceAccelerator => onInferenceAccelerator(),
            _ when this == NeuronDevice => onNeuronDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onGpu, Action onInferenceAccelerator, Action onNeuronDevice, Action<string> otherwise)
    {
        if (this == Gpu) onGpu();
        else if (this == InferenceAccelerator) onInferenceAccelerator();
        else if (this == NeuronDevice) onNeuronDevice();
        else otherwise(Value);
    }
}
