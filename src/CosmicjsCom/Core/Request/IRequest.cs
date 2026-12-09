using System.Net.Http;

namespace CosmicjsCom.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
