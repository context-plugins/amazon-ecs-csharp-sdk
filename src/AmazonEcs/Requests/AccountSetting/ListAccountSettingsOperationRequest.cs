using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AccountSetting;

/// <summary>
/// The inputs of the ListAccountSettings operation.
/// </summary>
public sealed record ListAccountSettingsOperationRequest
{
    public required XAmzTargetListAccountSettings XAmzTarget { get; init; }
}
