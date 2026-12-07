using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The connectivity status of a task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Connectivity>))]
public sealed class Connectivity : OpenStringEnum<Connectivity>
{
    private Connectivity(string value) : base(value)
    {
    }

    public static readonly Connectivity Connected = new("CONNECTED");

    public static readonly Connectivity Disconnected = new("DISCONNECTED");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onDisconnected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == Disconnected => onDisconnected(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected, Action onDisconnected, Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == Disconnected) onDisconnected();
        else otherwise(Value);
    }
}
