using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The operating system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatingSystemFamily>))]
public sealed class OperatingSystemFamily : OpenStringEnum<OperatingSystemFamily>
{
    private OperatingSystemFamily(string value) : base(value)
    {
    }

    public static readonly OperatingSystemFamily WindowsServer2019Full = new("WINDOWS_SERVER_2019_FULL");

    public static readonly OperatingSystemFamily WindowsServer2019Core = new("WINDOWS_SERVER_2019_CORE");

    public static readonly OperatingSystemFamily WindowsServer2016Full = new("WINDOWS_SERVER_2016_FULL");

    public static readonly OperatingSystemFamily WindowsServer2004Core = new("WINDOWS_SERVER_2004_CORE");

    public static readonly OperatingSystemFamily WindowsServer2022Core = new("WINDOWS_SERVER_2022_CORE");

    public static readonly OperatingSystemFamily WindowsServer2022Full = new("WINDOWS_SERVER_2022_FULL");

    public static readonly OperatingSystemFamily WindowsServer2025Core = new("WINDOWS_SERVER_2025_CORE");

    public static readonly OperatingSystemFamily WindowsServer2025Full = new("WINDOWS_SERVER_2025_FULL");

    public static readonly OperatingSystemFamily WindowsServer20H2Core = new("WINDOWS_SERVER_20H2_CORE");

    public static readonly OperatingSystemFamily Linux = new("LINUX");

    public TResult Match<TResult>(Func<TResult> onWindowsServer2019Full,
        Func<TResult> onWindowsServer2019Core,
        Func<TResult> onWindowsServer2016Full,
        Func<TResult> onWindowsServer2004Core,
        Func<TResult> onWindowsServer2022Core,
        Func<TResult> onWindowsServer2022Full,
        Func<TResult> onWindowsServer2025Core,
        Func<TResult> onWindowsServer2025Full,
        Func<TResult> onWindowsServer20H2Core,
        Func<TResult> onLinux,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WindowsServer2019Full => onWindowsServer2019Full(),
            _ when this == WindowsServer2019Core => onWindowsServer2019Core(),
            _ when this == WindowsServer2016Full => onWindowsServer2016Full(),
            _ when this == WindowsServer2004Core => onWindowsServer2004Core(),
            _ when this == WindowsServer2022Core => onWindowsServer2022Core(),
            _ when this == WindowsServer2022Full => onWindowsServer2022Full(),
            _ when this == WindowsServer2025Core => onWindowsServer2025Core(),
            _ when this == WindowsServer2025Full => onWindowsServer2025Full(),
            _ when this == WindowsServer20H2Core => onWindowsServer20H2Core(),
            _ when this == Linux => onLinux(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindowsServer2019Full,
        Action onWindowsServer2019Core,
        Action onWindowsServer2016Full,
        Action onWindowsServer2004Core,
        Action onWindowsServer2022Core,
        Action onWindowsServer2022Full,
        Action onWindowsServer2025Core,
        Action onWindowsServer2025Full,
        Action onWindowsServer20H2Core,
        Action onLinux,
        Action<string> otherwise)
    {
        if (this == WindowsServer2019Full) onWindowsServer2019Full();
        else if (this == WindowsServer2019Core) onWindowsServer2019Core();
        else if (this == WindowsServer2016Full) onWindowsServer2016Full();
        else if (this == WindowsServer2004Core) onWindowsServer2004Core();
        else if (this == WindowsServer2022Core) onWindowsServer2022Core();
        else if (this == WindowsServer2022Full) onWindowsServer2022Full();
        else if (this == WindowsServer2025Core) onWindowsServer2025Core();
        else if (this == WindowsServer2025Full) onWindowsServer2025Full();
        else if (this == WindowsServer20H2Core) onWindowsServer20H2Core();
        else if (this == Linux) onLinux();
        else otherwise(Value);
    }
}
