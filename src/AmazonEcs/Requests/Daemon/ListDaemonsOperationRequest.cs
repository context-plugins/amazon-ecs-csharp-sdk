using AmazonEcs.Models.Enums;

namespace AmazonEcs.Requests.Daemon;

/// <summary>
/// The inputs of the ListDaemons operation.
/// </summary>
public sealed record ListDaemonsOperationRequest
{
    public required XAmzTargetListDaemons XAmzTarget { get; init; }
}
