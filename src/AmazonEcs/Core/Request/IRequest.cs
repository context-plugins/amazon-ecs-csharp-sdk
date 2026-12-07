using System.Net.Http;

namespace AmazonEcs.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
