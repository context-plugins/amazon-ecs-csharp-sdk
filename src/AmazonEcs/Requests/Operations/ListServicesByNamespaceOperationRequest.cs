using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Operations;

/// <summary>
/// The inputs of the ListServicesByNamespace operation.
/// </summary>
public sealed record ListServicesByNamespaceOperationRequest
{
    public required XAmzTargetListServicesByNamespace XAmzTarget { get; init; }
}
