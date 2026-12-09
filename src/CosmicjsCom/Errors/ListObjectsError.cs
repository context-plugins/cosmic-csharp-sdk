using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CosmicjsCom.Core.ErrorResponse;
using CosmicjsCom.Core.Models;
using CosmicjsCom.Models;

namespace CosmicjsCom.Errors;

public sealed class ListObjectsError : ApiError
{
    private readonly Optional<BucketsObjects400ErrorModel> _bucketsObjects400ErrorModelValue;

    private readonly Optional<BucketsObjects401ErrorModel> _bucketsObjects401ErrorModelValue;

    private readonly Optional<BucketsObjects402ErrorModel> _bucketsObjects402ErrorModelValue;

    private readonly Optional<BucketsObjects404ErrorModel> _bucketsObjects404ErrorModelValue;

    private readonly Optional<BucketsObjects413ErrorListObjects> _bucketsObjects413ErrorListObjectsValue;

    private readonly Optional<BucketsObjects429ErrorModel> _bucketsObjects429ErrorModelValue;

    private readonly Optional<BucketsObjects500ErrorModel> _bucketsObjects500ErrorModelValue;

    private ListObjectsError(Optional<BucketsObjects400ErrorModel> bucketsObjects400ErrorModelValue,
        Optional<BucketsObjects401ErrorModel> bucketsObjects401ErrorModelValue,
        Optional<BucketsObjects402ErrorModel> bucketsObjects402ErrorModelValue,
        Optional<BucketsObjects404ErrorModel> bucketsObjects404ErrorModelValue,
        Optional<BucketsObjects413ErrorListObjects> bucketsObjects413ErrorListObjectsValue,
        Optional<BucketsObjects429ErrorModel> bucketsObjects429ErrorModelValue,
        Optional<BucketsObjects500ErrorModel> bucketsObjects500ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _bucketsObjects400ErrorModelValue = bucketsObjects400ErrorModelValue;
        _bucketsObjects401ErrorModelValue = bucketsObjects401ErrorModelValue;
        _bucketsObjects402ErrorModelValue = bucketsObjects402ErrorModelValue;
        _bucketsObjects404ErrorModelValue = bucketsObjects404ErrorModelValue;
        _bucketsObjects413ErrorListObjectsValue = bucketsObjects413ErrorListObjectsValue;
        _bucketsObjects429ErrorModelValue = bucketsObjects429ErrorModelValue;
        _bucketsObjects500ErrorModelValue = bucketsObjects500ErrorModelValue;
    }

    private static ListObjectsError AsBucketsObjects400ErrorModel(BucketsObjects400ErrorModel value) =>
        new(
            Optional<BucketsObjects400ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static ListObjectsError AsBucketsObjects401ErrorModel(BucketsObjects401ErrorModel value) =>
        new(
            default,
            Optional<BucketsObjects401ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static ListObjectsError AsBucketsObjects402ErrorModel(BucketsObjects402ErrorModel value) =>
        new(
            default,
            default,
            Optional<BucketsObjects402ErrorModel>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static ListObjectsError AsBucketsObjects404ErrorModel(BucketsObjects404ErrorModel value) =>
        new(
            default,
            default,
            default,
            Optional<BucketsObjects404ErrorModel>.Some(value),
            default,
            default,
            default,
            default);

    private static ListObjectsError AsBucketsObjects413ErrorListObjects(BucketsObjects413ErrorListObjects value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<BucketsObjects413ErrorListObjects>.Some(value),
            default,
            default,
            default);

    private static ListObjectsError AsBucketsObjects429ErrorModel(BucketsObjects429ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsObjects429ErrorModel>.Some(value),
            default,
            default);

    private static ListObjectsError AsBucketsObjects500ErrorModel(BucketsObjects500ErrorModel value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<BucketsObjects500ErrorModel>.Some(value),
            default);

    private static ListObjectsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBucketsObjects400ErrorModel([NotNullWhen(true)] out BucketsObjects400ErrorModel? value) =>
        _bucketsObjects400ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjects401ErrorModel([NotNullWhen(true)] out BucketsObjects401ErrorModel? value) =>
        _bucketsObjects401ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjects402ErrorModel([NotNullWhen(true)] out BucketsObjects402ErrorModel? value) =>
        _bucketsObjects402ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjects404ErrorModel([NotNullWhen(true)] out BucketsObjects404ErrorModel? value) =>
        _bucketsObjects404ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjects413ErrorListObjects([NotNullWhen(true)] out BucketsObjects413ErrorListObjects? value) =>
        _bucketsObjects413ErrorListObjectsValue.TryGetValue(out value);

    public bool TryGetBucketsObjects429ErrorModel([NotNullWhen(true)] out BucketsObjects429ErrorModel? value) =>
        _bucketsObjects429ErrorModelValue.TryGetValue(out value);

    public bool TryGetBucketsObjects500ErrorModel([NotNullWhen(true)] out BucketsObjects500ErrorModel? value) =>
        _bucketsObjects500ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BucketsObjects400ErrorModel, TResult> onBucketsObjects400ErrorModel,
        Func<BucketsObjects401ErrorModel, TResult> onBucketsObjects401ErrorModel,
        Func<BucketsObjects402ErrorModel, TResult> onBucketsObjects402ErrorModel,
        Func<BucketsObjects404ErrorModel, TResult> onBucketsObjects404ErrorModel,
        Func<BucketsObjects413ErrorListObjects, TResult> onBucketsObjects413ErrorListObjects,
        Func<BucketsObjects429ErrorModel, TResult> onBucketsObjects429ErrorModel,
        Func<BucketsObjects500ErrorModel, TResult> onBucketsObjects500ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBucketsObjects400ErrorModel(
                out var bucketsObjects400ErrorModelValue) => onBucketsObjects400ErrorModel(
                bucketsObjects400ErrorModelValue),
            _ when TryGetBucketsObjects401ErrorModel(
                out var bucketsObjects401ErrorModelValue) => onBucketsObjects401ErrorModel(
                bucketsObjects401ErrorModelValue),
            _ when TryGetBucketsObjects402ErrorModel(
                out var bucketsObjects402ErrorModelValue) => onBucketsObjects402ErrorModel(
                bucketsObjects402ErrorModelValue),
            _ when TryGetBucketsObjects404ErrorModel(
                out var bucketsObjects404ErrorModelValue) => onBucketsObjects404ErrorModel(
                bucketsObjects404ErrorModelValue),
            _ when TryGetBucketsObjects413ErrorListObjects(
                out var bucketsObjects413ErrorListObjectsValue) => onBucketsObjects413ErrorListObjects(
                bucketsObjects413ErrorListObjectsValue),
            _ when TryGetBucketsObjects429ErrorModel(
                out var bucketsObjects429ErrorModelValue) => onBucketsObjects429ErrorModel(
                bucketsObjects429ErrorModelValue),
            _ when TryGetBucketsObjects500ErrorModel(
                out var bucketsObjects500ErrorModelValue) => onBucketsObjects500ErrorModel(
                bucketsObjects500ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListObjectsError)} holds no value.")
        };

    public void Match(Action<BucketsObjects400ErrorModel> onBucketsObjects400ErrorModel,
        Action<BucketsObjects401ErrorModel> onBucketsObjects401ErrorModel,
        Action<BucketsObjects402ErrorModel> onBucketsObjects402ErrorModel,
        Action<BucketsObjects404ErrorModel> onBucketsObjects404ErrorModel,
        Action<BucketsObjects413ErrorListObjects> onBucketsObjects413ErrorListObjects,
        Action<BucketsObjects429ErrorModel> onBucketsObjects429ErrorModel,
        Action<BucketsObjects500ErrorModel> onBucketsObjects500ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetBucketsObjects400ErrorModel(out var bucketsObjects400ErrorModelValue)) onBucketsObjects400ErrorModel(
            bucketsObjects400ErrorModelValue);
        else if (TryGetBucketsObjects401ErrorModel(
            out var bucketsObjects401ErrorModelValue)) onBucketsObjects401ErrorModel(bucketsObjects401ErrorModelValue);
        else if (TryGetBucketsObjects402ErrorModel(
            out var bucketsObjects402ErrorModelValue)) onBucketsObjects402ErrorModel(bucketsObjects402ErrorModelValue);
        else if (TryGetBucketsObjects404ErrorModel(
            out var bucketsObjects404ErrorModelValue)) onBucketsObjects404ErrorModel(bucketsObjects404ErrorModelValue);
        else if (TryGetBucketsObjects413ErrorListObjects(
            out var bucketsObjects413ErrorListObjectsValue)) onBucketsObjects413ErrorListObjects(
            bucketsObjects413ErrorListObjectsValue);
        else if (TryGetBucketsObjects429ErrorModel(
            out var bucketsObjects429ErrorModelValue)) onBucketsObjects429ErrorModel(bucketsObjects429ErrorModelValue);
        else if (TryGetBucketsObjects500ErrorModel(
            out var bucketsObjects500ErrorModelValue)) onBucketsObjects500ErrorModel(bucketsObjects500ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListObjectsError)} holds no value.");
    }

    private static Task<ListObjectsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BucketsObjects400ErrorModel>().As(AsBucketsObjects400ErrorModel),
            401 => response.Json<BucketsObjects401ErrorModel>().As(AsBucketsObjects401ErrorModel),
            402 => response.Json<BucketsObjects402ErrorModel>().As(AsBucketsObjects402ErrorModel),
            404 => response.Json<BucketsObjects404ErrorModel>().As(AsBucketsObjects404ErrorModel),
            413 => response.Json<BucketsObjects413ErrorListObjects>().As(AsBucketsObjects413ErrorListObjects),
            429 => response.Json<BucketsObjects429ErrorModel>().As(AsBucketsObjects429ErrorModel),
            500 => response.Json<BucketsObjects500ErrorModel>().As(AsBucketsObjects500ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListObjectsError> Response { get; } = new(Create);
}
