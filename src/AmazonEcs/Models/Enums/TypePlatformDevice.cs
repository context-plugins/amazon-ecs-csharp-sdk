using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The type of device that's available on the container instance. The supported values are GPU and NEURON_DEVICE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePlatformDevice>))]
public sealed class TypePlatformDevice : OpenStringEnum<TypePlatformDevice>
{
    private TypePlatformDevice(string value) : base(value)
    {
    }

    public static readonly TypePlatformDevice Gpu = new("GPU");

    public static readonly TypePlatformDevice NeuronDevice = new("NEURON_DEVICE");

    public TResult Match<TResult>(Func<TResult> onGpu, Func<TResult> onNeuronDevice, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gpu => onGpu(),
            _ when this == NeuronDevice => onNeuronDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onGpu, Action onNeuronDevice, Action<string> otherwise)
    {
        if (this == Gpu) onGpu();
        else if (this == NeuronDevice) onNeuronDevice();
        else otherwise(Value);
    }
}
