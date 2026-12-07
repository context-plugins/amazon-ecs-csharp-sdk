using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AccountSetting;

/// <summary>
/// The inputs of the PutAccountSetting operation.
/// </summary>
public sealed record PutAccountSettingOperationRequest
{
    public required XAmzTargetPutAccountSetting XAmzTarget { get; init; }
}
