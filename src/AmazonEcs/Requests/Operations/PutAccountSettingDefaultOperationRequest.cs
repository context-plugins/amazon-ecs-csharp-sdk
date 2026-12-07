using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the PutAccountSettingDefault operation.
/// </summary>
public sealed record PutAccountSettingDefaultOperationRequest
{
    public required XAmzTargetPutAccountSettingDefault XAmzTarget { get; init; }
}
