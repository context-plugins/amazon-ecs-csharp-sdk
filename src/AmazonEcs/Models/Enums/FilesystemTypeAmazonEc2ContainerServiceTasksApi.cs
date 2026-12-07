using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Enum;

namespace AmazonEcs.Models.Enums;

/// <summary>
/// The Linux filesystem type for the volume. For volumes created from a snapshot, you must specify the same filesystem type that the volume was using when the snapshot was created. If there is a filesystem type mismatch, the task will fail to start. The available filesystem types are ext3, ext4, and xfs. If no value is specified, the xfs filesystem type is used by default.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FilesystemTypeAmazonEc2ContainerServiceTasksApi>))]
public sealed class FilesystemTypeAmazonEc2ContainerServiceTasksApi : OpenStringEnum<FilesystemTypeAmazonEc2ContainerServiceTasksApi>
{
    private FilesystemTypeAmazonEc2ContainerServiceTasksApi(string value) : base(value)
    {
    }

    public static readonly FilesystemTypeAmazonEc2ContainerServiceTasksApi Ext3 = new("ext3");

    public static readonly FilesystemTypeAmazonEc2ContainerServiceTasksApi Ext4 = new("ext4");

    public static readonly FilesystemTypeAmazonEc2ContainerServiceTasksApi Xfs = new("xfs");

    public static readonly FilesystemTypeAmazonEc2ContainerServiceTasksApi Ntfs = new("ntfs");

    public TResult Match<TResult>(Func<TResult> onExt3,
        Func<TResult> onExt4,
        Func<TResult> onXfs,
        Func<TResult> onNtfs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ext3 => onExt3(),
            _ when this == Ext4 => onExt4(),
            _ when this == Xfs => onXfs(),
            _ when this == Ntfs => onNtfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onExt3, Action onExt4, Action onXfs, Action onNtfs, Action<string> otherwise)
    {
        if (this == Ext3) onExt3();
        else if (this == Ext4) onExt4();
        else if (this == Xfs) onXfs();
        else if (this == Ntfs) onNtfs();
        else otherwise(Value);
    }
}
