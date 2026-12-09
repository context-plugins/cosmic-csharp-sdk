using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class GetOpenApiSpecError : ApiError
{
    private readonly Optional<OpenapiJson500ErrorGetOpenApiSpec> _openapiJson500ErrorGetOpenApiSpecValue;

    private GetOpenApiSpecError(Optional<OpenapiJson500ErrorGetOpenApiSpec> openapiJson500ErrorGetOpenApiSpecValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _openapiJson500ErrorGetOpenApiSpecValue = openapiJson500ErrorGetOpenApiSpecValue;
    }

    private static GetOpenApiSpecError AsOpenapiJson500ErrorGetOpenApiSpec(OpenapiJson500ErrorGetOpenApiSpec value) =>
        new(Optional<OpenapiJson500ErrorGetOpenApiSpec>.Some(value), default);

    private static GetOpenApiSpecError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetOpenapiJson500ErrorGetOpenApiSpec([NotNullWhen(true)] out OpenapiJson500ErrorGetOpenApiSpec? value) =>
        _openapiJson500ErrorGetOpenApiSpecValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OpenapiJson500ErrorGetOpenApiSpec, TResult> onOpenapiJson500ErrorGetOpenApiSpec,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOpenapiJson500ErrorGetOpenApiSpec(
                out var openapiJson500ErrorGetOpenApiSpecValue) => onOpenapiJson500ErrorGetOpenApiSpec(
                openapiJson500ErrorGetOpenApiSpecValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetOpenApiSpecError)} holds no value.")
        };

    public void Match(Action<OpenapiJson500ErrorGetOpenApiSpec> onOpenapiJson500ErrorGetOpenApiSpec,
        Action<RawError> otherwise)
    {
        if (TryGetOpenapiJson500ErrorGetOpenApiSpec(
            out var openapiJson500ErrorGetOpenApiSpecValue)) onOpenapiJson500ErrorGetOpenApiSpec(
            openapiJson500ErrorGetOpenApiSpecValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetOpenApiSpecError)} holds no value.");
    }

    private static Task<GetOpenApiSpecError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<OpenapiJson500ErrorGetOpenApiSpec>().As(AsOpenapiJson500ErrorGetOpenApiSpec),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetOpenApiSpecError> Response { get; } = new(Create);
}
