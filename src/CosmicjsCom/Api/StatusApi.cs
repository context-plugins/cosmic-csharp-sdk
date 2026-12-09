using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CosmicjsCom.Core;
using CosmicjsCom.Core.Authentication;
using CosmicjsCom.Core.Exceptions;
using CosmicjsCom.Core.Request;
using CosmicjsCom.Core.Response;
using CosmicjsCom.Errors;
using CosmicjsCom.Models;

namespace CosmicjsCom.Api;

/// <summary>
/// Service health.
/// </summary>
public sealed class StatusApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal StatusApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// getOpenApiSpec
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="OpenapiJsonResponseGetOpenApiSpec"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOpenApiSpecError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve the machine-readable description of this API. Requires no authentication. Also served from <c>https://www.cosmicjs.com/openapi.json</c>, which proxies this endpoint.
    /// </remarks>
    public Task<OpenapiJsonResponseGetOpenApiSpec> GetOpenApiSpec(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/openapi.json"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<OpenapiJsonResponseGetOpenApiSpec>(),
            GetOpenApiSpecError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// getStatus
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Confirm the API is reachable and learn which AWS region served the request. Requires no authentication, so it is safe to use as a connectivity check before supplying keys.
    /// </remarks>
    public Task<StatusResponse> GetStatus(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/status"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StatusResponse>(),
            GetStatusError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
