using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class ListMediaError : ApiError
{
    private readonly Optional<BucketsMedia400ErrorModel> _bucketsMedia400ErrorModelValue;

    private readonly Optional<BucketsMedia401ErrorModel> _bucketsMedia401ErrorModelValue;

    private readonly Optional<BucketsMedia402ErrorModel> _bucketsMedia402ErrorModelValue;

    private readonly Optional<BucketsMedia404ErrorModel> _bucketsMedia404ErrorModelValue;

    private readonly Optional<BucketsMedia413ErrorListMedia> _bucketsMedia413ErrorListMediaValue;

    private readonly Optional<BucketsMedia429ErrorModel> _bucketsMedia429ErrorModelValue;

    private readonly Optional<BucketsMedia500ErrorModel> _bucketsMedia500ErrorModelValue;

    private ListMediaError(Optional<BucketsMedia400ErrorModel> bucketsMedia400ErrorModelValue,
        Optional<BucketsMedia401ErrorModel> bucketsMedia401ErrorModelValue,
        Optional<BucketsMedia402ErrorModel> bucketsMedia402ErrorModelValue,
        Optional<BucketsMedia404ErrorModel> bucketsMedia404ErrorModelValue,
        Optional<BucketsMedia413ErrorListMedia> bucketsMedia413ErrorListMediaValue,
        Optional<BucketsMedia429ErrorModel> bucketsMedia429ErrorModelValue,
        Optional<BucketsMedia500ErrorModel> bucketsMedia500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bucketsMedia400ErrorModelValue = bucketsMedia400ErrorModelValue;
        _bucketsMedia401ErrorModelValue = bucketsMedia401ErrorModelValue;
        _bucketsMedia402ErrorModelValue = bucketsMedia402ErrorModelValue;
        _bucketsMedia404ErrorModelValue = bucketsMedia404ErrorModelValue;
        _bucketsMedia413ErrorListMediaValue = bucketsMedia413ErrorListMediaValue;
        _bucketsMedia429ErrorModelValue = bucketsMedia429ErrorModelValue;
        _bucketsMedia500ErrorModelValue = bucketsMedia500ErrorModelValue;
    }

    private static ListMediaError AsBucketsMedia400ErrorModel(BucketsMedia400ErrorModel value) =>
        new(
            Optional<BucketsMedia400ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static ListMediaError AsBucketsMedia401ErrorModel(BucketsMedia401ErrorModel value) =>
        new(
            default,
            Optional<BucketsMedia401ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static ListMediaError AsBucketsMedia402ErrorModel(BucketsMedia402ErrorModel value) =>
        new(
            default,
            default,
            Optional<BucketsMedia402ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static ListMediaError AsBucketsMedia404ErrorModel(BucketsMedia404ErrorModel value) =>
        new(
            default,
            default,
            default,
            Optional<BucketsMedia404ErrorModel>.Some(value),
            default,
            default,
            default,
            default);

    private static ListMediaError AsBucketsMedia413ErrorListMedia(BucketsMedia413ErrorListMedia value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<BucketsMedia413ErrorListMedia>.Some(value),
            default,
            default,
            default);

    private static ListMediaError AsBucketsMedia429ErrorModel(BucketsMedia429ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsMedia429ErrorModel>.Some(value),
            default,
            default);

    private static ListMediaError AsBucketsMedia500ErrorModel(BucketsMedia500ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsMedia500ErrorModel>.Some(value),
            default);

    private static ListMediaError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBucketsMedia400ErrorModel([NotNullWhen(true)] out BucketsMedia400ErrorModel? value) =>
        _bucketsMedia400ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsMedia401ErrorModel([NotNullWhen(true)] out BucketsMedia401ErrorModel? value) =>
        _bucketsMedia401ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsMedia402ErrorModel([NotNullWhen(true)] out BucketsMedia402ErrorModel? value) =>
        _bucketsMedia402ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsMedia404ErrorModel([NotNullWhen(true)] out BucketsMedia404ErrorModel? value) =>
        _bucketsMedia404ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsMedia413ErrorListMedia([NotNullWhen(true)] out BucketsMedia413ErrorListMedia? value) =>
        _bucketsMedia413ErrorListMediaValue.TryGetValue(out value);

    public bool TryGetBucketsMedia429ErrorModel([NotNullWhen(true)] out BucketsMedia429ErrorModel? value) =>
        _bucketsMedia429ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsMedia500ErrorModel([NotNullWhen(true)] out BucketsMedia500ErrorModel? value) =>
        _bucketsMedia500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BucketsMedia400ErrorModel, TResult> onBucketsMedia400ErrorModel,
        Func<BucketsMedia401ErrorModel, TResult> onBucketsMedia401ErrorModel,
        Func<BucketsMedia402ErrorModel, TResult> onBucketsMedia402ErrorModel,
        Func<BucketsMedia404ErrorModel, TResult> onBucketsMedia404ErrorModel,
        Func<BucketsMedia413ErrorListMedia, TResult> onBucketsMedia413ErrorListMedia,
        Func<BucketsMedia429ErrorModel, TResult> onBucketsMedia429ErrorModel,
        Func<BucketsMedia500ErrorModel, TResult> onBucketsMedia500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBucketsMedia400ErrorModel(
                out var bucketsMedia400ErrorModelValue) => onBucketsMedia400ErrorModel(bucketsMedia400ErrorModelValue),
            _ when TryGetBucketsMedia401ErrorModel(
                out var bucketsMedia401ErrorModelValue) => onBucketsMedia401ErrorModel(bucketsMedia401ErrorModelValue),
            _ when TryGetBucketsMedia402ErrorModel(
                out var bucketsMedia402ErrorModelValue) => onBucketsMedia402ErrorModel(bucketsMedia402ErrorModelValue),
            _ when TryGetBucketsMedia404ErrorModel(
                out var bucketsMedia404ErrorModelValue) => onBucketsMedia404ErrorModel(bucketsMedia404ErrorModelValue),
            _ when TryGetBucketsMedia413ErrorListMedia(
                out var bucketsMedia413ErrorListMediaValue) => onBucketsMedia413ErrorListMedia(
                bucketsMedia413ErrorListMediaValue),
            _ when TryGetBucketsMedia429ErrorModel(
                out var bucketsMedia429ErrorModelValue) => onBucketsMedia429ErrorModel(bucketsMedia429ErrorModelValue),
            _ when TryGetBucketsMedia500ErrorModel(
                out var bucketsMedia500ErrorModelValue) => onBucketsMedia500ErrorModel(bucketsMedia500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListMediaError)} holds no value.")
        };

    public void Match(Action<BucketsMedia400ErrorModel> onBucketsMedia400ErrorModel,
        Action<BucketsMedia401ErrorModel> onBucketsMedia401ErrorModel,
        Action<BucketsMedia402ErrorModel> onBucketsMedia402ErrorModel,
        Action<BucketsMedia404ErrorModel> onBucketsMedia404ErrorModel,
        Action<BucketsMedia413ErrorListMedia> onBucketsMedia413ErrorListMedia,
        Action<BucketsMedia429ErrorModel> onBucketsMedia429ErrorModel,
        Action<BucketsMedia500ErrorModel> onBucketsMedia500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetBucketsMedia400ErrorModel(out var bucketsMedia400ErrorModelValue)) onBucketsMedia400ErrorModel(
            bucketsMedia400ErrorModelValue);
        else if (TryGetBucketsMedia401ErrorModel(out var bucketsMedia401ErrorModelValue)) onBucketsMedia401ErrorModel(
            bucketsMedia401ErrorModelValue);
        else if (TryGetBucketsMedia402ErrorModel(out var bucketsMedia402ErrorModelValue)) onBucketsMedia402ErrorModel(
            bucketsMedia402ErrorModelValue);
        else if (TryGetBucketsMedia404ErrorModel(out var bucketsMedia404ErrorModelValue)) onBucketsMedia404ErrorModel(
            bucketsMedia404ErrorModelValue);
        else if (TryGetBucketsMedia413ErrorListMedia(
            out var bucketsMedia413ErrorListMediaValue)) onBucketsMedia413ErrorListMedia(
            bucketsMedia413ErrorListMediaValue);
        else if (TryGetBucketsMedia429ErrorModel(out var bucketsMedia429ErrorModelValue)) onBucketsMedia429ErrorModel(
            bucketsMedia429ErrorModelValue);
        else if (TryGetBucketsMedia500ErrorModel(out var bucketsMedia500ErrorModelValue)) onBucketsMedia500ErrorModel(
            bucketsMedia500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListMediaError)} holds no value.");
    }

    private static Task<ListMediaError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BucketsMedia400ErrorModel>().As(AsBucketsMedia400ErrorModel),
            401 => response.Json<BucketsMedia401ErrorModel>().As(AsBucketsMedia401ErrorModel),
            402 => response.Json<BucketsMedia402ErrorModel>().As(AsBucketsMedia402ErrorModel),
            404 => response.Json<BucketsMedia404ErrorModel>().As(AsBucketsMedia404ErrorModel),
            413 => response.Json<BucketsMedia413ErrorListMedia>().As(AsBucketsMedia413ErrorListMedia),
            429 => response.Json<BucketsMedia429ErrorModel>().As(AsBucketsMedia429ErrorModel),
            500 => response.Json<BucketsMedia500ErrorModel>().As(AsBucketsMedia500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListMediaError> Response { get; } = new(Create);
}
