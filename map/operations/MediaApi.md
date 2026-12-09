<!-- Generated file — do not edit; regenerated with the SDK. -->

# MediaApi — operations

Accessor: `client.MediaApi` · Source: `src/CosmicjsCom/Api/MediaApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteMedia

- **Auth**: `options.WriteKey`
- **Signature**: `DeleteMedia(DeleteMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `MediaId`
- **Query params (wire ← C#)**: `trigger_webhook` ← `TriggerWebhook`
- **Returns**: `BucketsMediaResponse`
- **Error**: `ApiException<DeleteMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsMedia401ErrorModel([NotNullWhen(true)] out BucketsMedia401ErrorModel? value)` [401] · `TryGetBucketsMedia402ErrorModel([NotNullWhen(true)] out BucketsMedia402ErrorModel? value)` [402] · `TryGetBucketsMedia404ErrorModel([NotNullWhen(true)] out BucketsMedia404ErrorModel? value)` [404] · `TryGetBucketsMedia429ErrorModel([NotNullWhen(true)] out BucketsMedia429ErrorModel? value)` [429] · `TryGetBucketsMedia500ErrorModel([NotNullWhen(true)] out BucketsMedia500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMediaRequest` | `src/CosmicjsCom/Requests/MediaApi/DeleteMediaRequest.cs` |
| `BucketsMediaResponse` | `src/CosmicjsCom/Models/BucketsMediaResponse.cs` |
| `DeleteMediaError` | `src/CosmicjsCom/Errors/DeleteMediaError.cs` |
| `BucketsMedia401ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia401ErrorModel.cs` |
| `BucketsMedia402ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia402ErrorModel.cs` |
| `BucketsMedia404ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia404ErrorModel.cs` |
| `BucketsMedia429ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia429ErrorModel.cs` |
| `BucketsMedia500ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia500ErrorModel.cs` |

### GetMedia

- **Auth**: `options.ReadKey`
- **Signature**: `GetMedia(GetMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `MediaId`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `props` ← `Props`, `useCache` ← `UseCache`, `pretty` ← `Pretty`
- **Returns**: `MediaResponse`
- **Error**: `ApiException<GetMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsMedia400ErrorModel([NotNullWhen(true)] out BucketsMedia400ErrorModel? value)` [400] · `TryGetBucketsMedia401ErrorModel([NotNullWhen(true)] out BucketsMedia401ErrorModel? value)` [401] · `TryGetBucketsMedia402ErrorModel([NotNullWhen(true)] out BucketsMedia402ErrorModel? value)` [402] · `TryGetBucketsMedia404ErrorModel([NotNullWhen(true)] out BucketsMedia404ErrorModel? value)` [404] · `TryGetBucketsMedia429ErrorModel([NotNullWhen(true)] out BucketsMedia429ErrorModel? value)` [429] · `TryGetBucketsMedia500ErrorModel([NotNullWhen(true)] out BucketsMedia500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMediaRequest` | `src/CosmicjsCom/Requests/MediaApi/GetMediaRequest.cs` |
| `MediaResponse` | `src/CosmicjsCom/Models/MediaResponse.cs` |
| `GetMediaError` | `src/CosmicjsCom/Errors/GetMediaError.cs` |
| `BucketsMedia400ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia400ErrorModel.cs` |
| `BucketsMedia401ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia401ErrorModel.cs` |
| `BucketsMedia402ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia402ErrorModel.cs` |
| `BucketsMedia404ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia404ErrorModel.cs` |
| `BucketsMedia429ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia429ErrorModel.cs` |
| `BucketsMedia500ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia500ErrorModel.cs` |

### ListMedia

- **Auth**: `options.ReadKey`
- **Signature**: `ListMedia(ListMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `query` ← `Query`, `props` ← `Props`, `sort` ← `Sort`, `limit` ← `Limit`, `skip` ← `Skip`, `useCache` ← `UseCache`, `pretty` ← `Pretty`
- **Returns**: `MediaListResponse`
- **Error**: `ApiException<ListMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsMedia400ErrorModel([NotNullWhen(true)] out BucketsMedia400ErrorModel? value)` [400] · `TryGetBucketsMedia401ErrorModel([NotNullWhen(true)] out BucketsMedia401ErrorModel? value)` [401] · `TryGetBucketsMedia402ErrorModel([NotNullWhen(true)] out BucketsMedia402ErrorModel? value)` [402] · `TryGetBucketsMedia404ErrorModel([NotNullWhen(true)] out BucketsMedia404ErrorModel? value)` [404] · `TryGetBucketsMedia413ErrorListMedia([NotNullWhen(true)] out BucketsMedia413ErrorListMedia? value)` [413] · `TryGetBucketsMedia429ErrorModel([NotNullWhen(true)] out BucketsMedia429ErrorModel? value)` [429] · `TryGetBucketsMedia500ErrorModel([NotNullWhen(true)] out BucketsMedia500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMediaRequest` | `src/CosmicjsCom/Requests/MediaApi/ListMediaRequest.cs` |
| `SortListMedia` | `src/CosmicjsCom/Models/Enums/SortListMedia.cs` |
| `MediaListResponse` | `src/CosmicjsCom/Models/MediaListResponse.cs` |
| `ListMediaError` | `src/CosmicjsCom/Errors/ListMediaError.cs` |
| `BucketsMedia400ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia400ErrorModel.cs` |
| `BucketsMedia401ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia401ErrorModel.cs` |
| `BucketsMedia402ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia402ErrorModel.cs` |
| `BucketsMedia404ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia404ErrorModel.cs` |
| `BucketsMedia413ErrorListMedia` | `src/CosmicjsCom/Models/BucketsMedia413ErrorListMedia.cs` |
| `BucketsMedia429ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia429ErrorModel.cs` |
| `BucketsMedia500ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia500ErrorModel.cs` |

### UpdateMedia

- **Auth**: `options.WriteKey`
- **Signature**: `UpdateMedia(UpdateMediaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `MediaId`, `Body`
- **Returns**: `MediaResponse`
- **Error**: `ApiException<UpdateMediaError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsMedia400ErrorModel([NotNullWhen(true)] out BucketsMedia400ErrorModel? value)` [400] · `TryGetBucketsMedia401ErrorModel([NotNullWhen(true)] out BucketsMedia401ErrorModel? value)` [401] · `TryGetBucketsMedia402ErrorModel([NotNullWhen(true)] out BucketsMedia402ErrorModel? value)` [402] · `TryGetBucketsMedia404ErrorModel([NotNullWhen(true)] out BucketsMedia404ErrorModel? value)` [404] · `TryGetBucketsMedia429ErrorModel([NotNullWhen(true)] out BucketsMedia429ErrorModel? value)` [429] · `TryGetBucketsMedia500ErrorModel([NotNullWhen(true)] out BucketsMedia500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMediaRequest` | `src/CosmicjsCom/Requests/MediaApi/UpdateMediaRequest.cs` |
| `BucketsMediaRequest` | `src/CosmicjsCom/Models/BucketsMediaRequest.cs` |
| `MediaResponse` | `src/CosmicjsCom/Models/MediaResponse.cs` |
| `UpdateMediaError` | `src/CosmicjsCom/Errors/UpdateMediaError.cs` |
| `BucketsMedia400ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia400ErrorModel.cs` |
| `BucketsMedia401ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia401ErrorModel.cs` |
| `BucketsMedia402ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia402ErrorModel.cs` |
| `BucketsMedia404ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia404ErrorModel.cs` |
| `BucketsMedia429ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia429ErrorModel.cs` |
| `BucketsMedia500ErrorModel` | `src/CosmicjsCom/Models/BucketsMedia500ErrorModel.cs` |

