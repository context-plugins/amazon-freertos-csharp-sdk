using System.Threading;
using System.Threading.Tasks;
using AmazonFreertos.Core.Models;

namespace AmazonFreertos.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
