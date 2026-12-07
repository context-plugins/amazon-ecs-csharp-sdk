using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the SubmitAttachmentStateChanges operation.
/// </summary>
public sealed record SubmitAttachmentStateChangesOperationRequest
{
    public required XAmzTargetSubmitAttachmentStateChanges XAmzTarget { get; init; }
}
