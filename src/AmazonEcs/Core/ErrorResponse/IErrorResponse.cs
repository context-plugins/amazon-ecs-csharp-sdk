using System.Threading;
using System.Threading.Tasks;
using AmazonEcs.Core.Models;

namespace AmazonEcs.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
