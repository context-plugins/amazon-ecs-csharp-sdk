using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AcceleratorManufacturer>))]
public sealed class AcceleratorManufacturer : OpenStringEnum<AcceleratorManufacturer>
{
    private AcceleratorManufacturer(string value) : base(value)
    {
    }

    public static readonly AcceleratorManufacturer AmazonWebServices = new("amazon-web-services");

    public static readonly AcceleratorManufacturer Amd = new("amd");

    public static readonly AcceleratorManufacturer Nvidia = new("nvidia");

    public static readonly AcceleratorManufacturer Xilinx = new("xilinx");

    public static readonly AcceleratorManufacturer Habana = new("habana");

    public TResult Match<TResult>(Func<TResult> onAmazonWebServices,
        Func<TResult> onAmd,
        Func<TResult> onNvidia,
        Func<TResult> onXilinx,
        Func<TResult> onHabana,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonWebServices => onAmazonWebServices(),
            _ when this == Amd => onAmd(),
            _ when this == Nvidia => onNvidia(),
            _ when this == Xilinx => onXilinx(),
            _ when this == Habana => onHabana(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonWebServices,
        Action onAmd,
        Action onNvidia,
        Action onXilinx,
        Action onHabana,
        Action<string> otherwise)
    {
        if (this == AmazonWebServices) onAmazonWebServices();
        else if (this == Amd) onAmd();
        else if (this == Nvidia) onNvidia();
        else if (this == Xilinx) onXilinx();
        else if (this == Habana) onHabana();
        else otherwise(Value);
    }
}
