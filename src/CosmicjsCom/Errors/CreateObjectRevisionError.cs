using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class CreateObjectRevisionError : ApiError
{
    private readonly Optional<BucketsObjectsRevisions400ErrorModel> _bucketsObjectsRevisions400ErrorModelValue;

    private readonly Optional<BucketsObjectsRevisions401ErrorModel> _bucketsObjectsRevisions401ErrorModelValue;

    private readonly Optional<BucketsObjectsRevisions402ErrorModel> _bucketsObjectsRevisions402ErrorModelValue;

    private readonly Optional<BucketsObjectsRevisions404ErrorModel> _bucketsObjectsRevisions404ErrorModelValue;

    private readonly Optional<BucketsObjectsRevisions429ErrorModel> _bucketsObjectsRevisions429ErrorModelValue;

    private readonly Optional<BucketsObjectsRevisions500ErrorModel> _bucketsObjectsRevisions500ErrorModelValue;

    private CreateObjectRevisionError(Optional<BucketsObjectsRevisions400ErrorModel> bucketsObjectsRevisions400ErrorModelValue,
        Optional<BucketsObjectsRevisions401ErrorModel> bucketsObjectsRevisions401ErrorModelValue,
        Optional<BucketsObjectsRevisions402ErrorModel> bucketsObjectsRevisions402ErrorModelValue,
        Optional<BucketsObjectsRevisions404ErrorModel> bucketsObjectsRevisions404ErrorModelValue,
        Optional<BucketsObjectsRevisions429ErrorModel> bucketsObjectsRevisions429ErrorModelValue,
        Optional<BucketsObjectsRevisions500ErrorModel> bucketsObjectsRevisions500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bucketsObjectsRevisions400ErrorModelValue = bucketsObjectsRevisions400ErrorModelValue;
        _bucketsObjectsRevisions401ErrorModelValue = bucketsObjectsRevisions401ErrorModelValue;
        _bucketsObjectsRevisions402ErrorModelValue = bucketsObjectsRevisions402ErrorModelValue;
        _bucketsObjectsRevisions404ErrorModelValue = bucketsObjectsRevisions404ErrorModelValue;
        _bucketsObjectsRevisions429ErrorModelValue = bucketsObjectsRevisions429ErrorModelValue;
        _bucketsObjectsRevisions500ErrorModelValue = bucketsObjectsRevisions500ErrorModelValue;
    }

    private static CreateObjectRevisionError AsBucketsObjectsRevisions400ErrorModel(BucketsObjectsRevisions400ErrorModel value) =>
        new(
            Optional<BucketsObjectsRevisions400ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateObjectRevisionError AsBucketsObjectsRevisions401ErrorModel(BucketsObjectsRevisions401ErrorModel value) =>
        new(
            default,
            Optional<BucketsObjectsRevisions401ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static CreateObjectRevisionError AsBucketsObjectsRevisions402ErrorModel(BucketsObjectsRevisions402ErrorModel value) =>
        new(
            default,
            default,
            Optional<BucketsObjectsRevisions402ErrorModel>.Some(value),
            default,
            default,
            default,
            default);

    private static CreateObjectRevisionError AsBucketsObjectsRevisions404ErrorModel(BucketsObjectsRevisions404ErrorModel value) =>
        new(
            default,
            default,
            default,
            Optional<BucketsObjectsRevisions404ErrorModel>.Some(value),
            default,
            default,
            default);

    private static CreateObjectRevisionError AsBucketsObjectsRevisions429ErrorModel(BucketsObjectsRevisions429ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<BucketsObjectsRevisions429ErrorModel>.Some(value),
            default,
            default);

    private static CreateObjectRevisionError AsBucketsObjectsRevisions500ErrorModel(BucketsObjectsRevisions500ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsObjectsRevisions500ErrorModel>.Some(value),
            default);

    private static CreateObjectRevisionError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBucketsObjectsRevisions400ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions400ErrorModel? value) =>
        _bucketsObjectsRevisions400ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisions401ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions401ErrorModel? value) =>
        _bucketsObjectsRevisions401ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisions402ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions402ErrorModel? value) =>
        _bucketsObjectsRevisions402ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisions404ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions404ErrorModel? value) =>
        _bucketsObjectsRevisions404ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisions429ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions429ErrorModel? value) =>
        _bucketsObjectsRevisions429ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjectsRevisions500ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions500ErrorModel? value) =>
        _bucketsObjectsRevisions500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BucketsObjectsRevisions400ErrorModel, TResult> onBucketsObjectsRevisions400ErrorModel,
        Func<BucketsObjectsRevisions401ErrorModel, TResult> onBucketsObjectsRevisions401ErrorModel,
        Func<BucketsObjectsRevisions402ErrorModel, TResult> onBucketsObjectsRevisions402ErrorModel,
        Func<BucketsObjectsRevisions404ErrorModel, TResult> onBucketsObjectsRevisions404ErrorModel,
        Func<BucketsObjectsRevisions429ErrorModel, TResult> onBucketsObjectsRevisions429ErrorModel,
        Func<BucketsObjectsRevisions500ErrorModel, TResult> onBucketsObjectsRevisions500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBucketsObjectsRevisions400ErrorModel(
                out var bucketsObjectsRevisions400ErrorModelValue) => onBucketsObjectsRevisions400ErrorModel(
                bucketsObjectsRevisions400ErrorModelValue),
            _ when TryGetBucketsObjectsRevisions401ErrorModel(
                out var bucketsObjectsRevisions401ErrorModelValue) => onBucketsObjectsRevisions401ErrorModel(
                bucketsObjectsRevisions401ErrorModelValue),
            _ when TryGetBucketsObjectsRevisions402ErrorModel(
                out var bucketsObjectsRevisions402ErrorModelValue) => onBucketsObjectsRevisions402ErrorModel(
                bucketsObjectsRevisions402ErrorModelValue),
            _ when TryGetBucketsObjectsRevisions404ErrorModel(
                out var bucketsObjectsRevisions404ErrorModelValue) => onBucketsObjectsRevisions404ErrorModel(
                bucketsObjectsRevisions404ErrorModelValue),
            _ when TryGetBucketsObjectsRevisions429ErrorModel(
                out var bucketsObjectsRevisions429ErrorModelValue) => onBucketsObjectsRevisions429ErrorModel(
                bucketsObjectsRevisions429ErrorModelValue),
            _ when TryGetBucketsObjectsRevisions500ErrorModel(
                out var bucketsObjectsRevisions500ErrorModelValue) => onBucketsObjectsRevisions500ErrorModel(
                bucketsObjectsRevisions500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateObjectRevisionError)} holds no value.")
        };

    public void Match(Action<BucketsObjectsRevisions400ErrorModel> onBucketsObjectsRevisions400ErrorModel,
        Action<BucketsObjectsRevisions401ErrorModel> onBucketsObjectsRevisions401ErrorModel,
        Action<BucketsObjectsRevisions402ErrorModel> onBucketsObjectsRevisions402ErrorModel,
        Action<BucketsObjectsRevisions404ErrorModel> onBucketsObjectsRevisions404ErrorModel,
        Action<BucketsObjectsRevisions429ErrorModel> onBucketsObjectsRevisions429ErrorModel,
        Action<BucketsObjectsRevisions500ErrorModel> onBucketsObjectsRevisions500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetBucketsObjectsRevisions400ErrorModel(
            out var bucketsObjectsRevisions400ErrorModelValue)) onBucketsObjectsRevisions400ErrorModel(
            bucketsObjectsRevisions400ErrorModelValue);
        else if (TryGetBucketsObjectsRevisions401ErrorModel(
            out var bucketsObjectsRevisions401ErrorModelValue)) onBucketsObjectsRevisions401ErrorModel(
            bucketsObjectsRevisions401ErrorModelValue);
        else if (TryGetBucketsObjectsRevisions402ErrorModel(
            out var bucketsObjectsRevisions402ErrorModelValue)) onBucketsObjectsRevisions402ErrorModel(
            bucketsObjectsRevisions402ErrorModelValue);
        else if (TryGetBucketsObjectsRevisions404ErrorModel(
            out var bucketsObjectsRevisions404ErrorModelValue)) onBucketsObjectsRevisions404ErrorModel(
            bucketsObjectsRevisions404ErrorModelValue);
        else if (TryGetBucketsObjectsRevisions429ErrorModel(
            out var bucketsObjectsRevisions429ErrorModelValue)) onBucketsObjectsRevisions429ErrorModel(
            bucketsObjectsRevisions429ErrorModelValue);
        else if (TryGetBucketsObjectsRevisions500ErrorModel(
            out var bucketsObjectsRevisions500ErrorModelValue)) onBucketsObjectsRevisions500ErrorModel(
            bucketsObjectsRevisions500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateObjectRevisionError)} holds no value.");
    }

    private static Task<CreateObjectRevisionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BucketsObjectsRevisions400ErrorModel>().As(AsBucketsObjectsRevisions400ErrorModel),
            401 => response.Json<BucketsObjectsRevisions401ErrorModel>().As(AsBucketsObjectsRevisions401ErrorModel),
            402 => response.Json<BucketsObjectsRevisions402ErrorModel>().As(AsBucketsObjectsRevisions402ErrorModel),
            404 => response.Json<BucketsObjectsRevisions404ErrorModel>().As(AsBucketsObjectsRevisions404ErrorModel),
            429 => response.Json<BucketsObjectsRevisions429ErrorModel>().As(AsBucketsObjectsRevisions429ErrorModel),
            500 => response.Json<BucketsObjectsRevisions500ErrorModel>().As(AsBucketsObjectsRevisions500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateObjectRevisionError> Response { get; } = new(Create);
}
