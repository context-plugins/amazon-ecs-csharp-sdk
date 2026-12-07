using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Permission>))]
public sealed class Permission : OpenStringEnum<Permission>
{
    private Permission(string value) : base(value)
    {
    }

    public static readonly Permission Read = new("read");

    public static readonly Permission Write = new("write");

    public static readonly Permission Mknod = new("mknod");

    public TResult Match<TResult>(Func<TResult> onRead,
        Func<TResult> onWrite,
        Func<TResult> onMknod,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Read => onRead(),
            _ when this == Write => onWrite(),
            _ when this == Mknod => onMknod(),
            _ => otherwise(Value)
        };

    public void Match(Action onRead, Action onWrite, Action onMknod, Action<string> otherwise)
    {
        if (this == Read) onRead();
        else if (this == Write) onWrite();
        else if (this == Mknod) onMknod();
        else otherwise(Value);
    }
}
