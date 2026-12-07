using System;
using System.Text.Json.Serialization;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Models;

public record FSxWindowsFileServerVolumeConfiguration
{
    /// <summary>
    /// The Amazon FSx for Windows File Server file system ID to use.
    /// </summary>
    [JsonPropertyName("fileSystemId")]
    public required string FileSystemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The directory within the Amazon FSx for Windows File Server file system to mount as the root directory inside the host.
    /// </summary>
    [JsonPropertyName("rootDirectory")]
    public required string RootDirectory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("authorizationConfig")]
    public required FSxWindowsFileServerAuthorizationConfig AuthorizationConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
