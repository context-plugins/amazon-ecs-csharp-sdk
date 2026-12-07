using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AttributeApi;

/// <summary>
/// The inputs of the PutAttributes operation.
/// </summary>
public sealed record PutAttributesOperationRequest
{
    public required XAmzTargetPutAttributes XAmzTarget { get; init; }
}
