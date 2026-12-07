using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AttributeApi;

/// <summary>
/// The inputs of the DeleteAttributes operation.
/// </summary>
public sealed record DeleteAttributesOperationRequest
{
    public required XAmzTargetDeleteAttributes XAmzTarget { get; init; }
}
