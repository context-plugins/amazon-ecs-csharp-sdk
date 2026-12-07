using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.AttributeApi;

/// <summary>
/// The inputs of the ListAttributes operation.
/// </summary>
public sealed record ListAttributesOperationRequest
{
    public required XAmzTargetAmazonEc2ContainerServiceAttributeApi XAmzTarget { get; init; }
}
