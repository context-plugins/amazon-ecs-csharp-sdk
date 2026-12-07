using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AccountSetting;

/// <summary>
/// The inputs of the DeleteAccountSetting operation.
/// </summary>
public sealed record DeleteAccountSettingOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
