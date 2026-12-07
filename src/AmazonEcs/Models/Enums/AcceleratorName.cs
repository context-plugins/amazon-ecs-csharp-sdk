using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AcceleratorName>))]
public sealed class AcceleratorName : OpenStringEnum<AcceleratorName>
{
    private AcceleratorName(string value) : base(value)
    {
    }

    public static readonly AcceleratorName A100 = new("a100");

    public static readonly AcceleratorName Inferentia = new("inferentia");

    public static readonly AcceleratorName K520 = new("k520");

    public static readonly AcceleratorName K80 = new("k80");

    public static readonly AcceleratorName M60 = new("m60");

    public static readonly AcceleratorName RadeonProV520 = new("radeon-pro-v520");

    public static readonly AcceleratorName T4 = new("t4");

    public static readonly AcceleratorName Vu9P = new("vu9p");

    public static readonly AcceleratorName V100 = new("v100");

    public static readonly AcceleratorName A10G = new("a10g");

    public static readonly AcceleratorName H100 = new("h100");

    public static readonly AcceleratorName T4G = new("t4g");

    public static readonly AcceleratorName L40S = new("l40s");

    public static readonly AcceleratorName L4 = new("l4");

    public TResult Match<TResult>(Func<TResult> onA100,
        Func<TResult> onInferentia,
        Func<TResult> onK520,
        Func<TResult> onK80,
        Func<TResult> onM60,
        Func<TResult> onRadeonProV520,
        Func<TResult> onT4,
        Func<TResult> onVu9P,
        Func<TResult> onV100,
        Func<TResult> onA10G,
        Func<TResult> onH100,
        Func<TResult> onT4G,
        Func<TResult> onL40S,
        Func<TResult> onL4,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A100 => onA100(),
            _ when this == Inferentia => onInferentia(),
            _ when this == K520 => onK520(),
            _ when this == K80 => onK80(),
            _ when this == M60 => onM60(),
            _ when this == RadeonProV520 => onRadeonProV520(),
            _ when this == T4 => onT4(),
            _ when this == Vu9P => onVu9P(),
            _ when this == V100 => onV100(),
            _ when this == A10G => onA10G(),
            _ when this == H100 => onH100(),
            _ when this == T4G => onT4G(),
            _ when this == L40S => onL40S(),
            _ when this == L4 => onL4(),
            _ => otherwise(Value)
        };

    public void Match(Action onA100,
        Action onInferentia,
        Action onK520,
        Action onK80,
        Action onM60,
        Action onRadeonProV520,
        Action onT4,
        Action onVu9P,
        Action onV100,
        Action onA10G,
        Action onH100,
        Action onT4G,
        Action onL40S,
        Action onL4,
        Action<string> otherwise)
    {
        if (this == A100) onA100();
        else if (this == Inferentia) onInferentia();
        else if (this == K520) onK520();
        else if (this == K80) onK80();
        else if (this == M60) onM60();
        else if (this == RadeonProV520) onRadeonProV520();
        else if (this == T4) onT4();
        else if (this == Vu9P) onVu9P();
        else if (this == V100) onV100();
        else if (this == A10G) onA10G();
        else if (this == H100) onH100();
        else if (this == T4G) onT4G();
        else if (this == L40S) onL40S();
        else if (this == L4) onL4();
        else otherwise(Value);
    }
}
