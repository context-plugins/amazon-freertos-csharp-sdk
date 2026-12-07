using System.Net.Http;

namespace AmazonFreertos.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
