<!-- Generated file — do not edit; regenerated with the SDK. -->

# Objects — operations

Accessor: `client.Objects` · Source: `src/CosmicjsCom/Api/Objects.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchObjects

- **Auth**: `options.WriteKey`
- **Signature**: `BatchObjects(BatchObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `Body`
- **Returns**: `BucketsObjectsBatchResponse`
- **Error**: `ApiException<BatchObjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectsBatch400ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch400ErrorBatchObjects? value)` [400] · `TryGetBucketsObjectsBatch401ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch401ErrorBatchObjects? value)` [401] · `TryGetBucketsObjectsBatch402ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch402ErrorBatchObjects? value)` [402] · `TryGetBucketsObjectsBatch404ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch404ErrorBatchObjects? value)` [404] · `TryGetBucketsObjectsBatch429ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch429ErrorBatchObjects? value)` [429] · `TryGetBucketsObjectsBatch500ErrorBatchObjects([NotNullWhen(true)] out BucketsObjectsBatch500ErrorBatchObjects? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchObjectsRequest` | `src/CosmicjsCom/Requests/Objects/BatchObjectsRequest.cs` |
| `BatchRequest` | `src/CosmicjsCom/Models/BatchRequest.cs` |
| `BucketsObjectsBatchResponse` | `src/CosmicjsCom/Models/BucketsObjectsBatchResponse.cs` |
| `BatchObjectsError` | `src/CosmicjsCom/Errors/BatchObjectsError.cs` |
| `BucketsObjectsBatch400ErrorBatchObjects` | `src/CosmicjsCom/Models/BucketsObjectsBatch400ErrorBatchObjects.cs` |
| `BucketsObjectsBatch401ErrorBatchObjects` | `src/CosmicjsCom/Models/BucketsObjectsBatch401ErrorBatchObjects.cs` |
| `BucketsObjectsBatch402ErrorBatchObjects` | `src/CosmicjsCom/Models/BucketsObjectsBatch402ErrorBatchObjects.cs` |
| `BucketsObjectsBatch404ErrorBatchObjects` | `src/CosmicjsCom/Models/BucketsObjectsBatch404ErrorBatchObjects.cs` |
| `BucketsObjectsBatch429ErrorBatchObjects` | `src/CosmicjsCom/Models/BucketsObjectsBatch429ErrorBatchObjects.cs` |
| `BucketsObjectsBatch500ErrorBatchObjects` | `src/CosmicjsCom/Models/BucketsObjectsBatch500ErrorBatchObjects.cs` |

### CreateObject

- **Auth**: `options.WriteKey`
- **Signature**: `CreateObject(CreateObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `Body`
- **Returns**: `ObjectResponse`
- **Error**: `ApiException<CreateObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjects400ErrorModel([NotNullWhen(true)] out BucketsObjects400ErrorModel? value)` [400] · `TryGetBucketsObjects401ErrorModel([NotNullWhen(true)] out BucketsObjects401ErrorModel? value)` [401] · `TryGetBucketsObjects402ErrorModel([NotNullWhen(true)] out BucketsObjects402ErrorModel? value)` [402] · `TryGetBucketsObjects404ErrorModel([NotNullWhen(true)] out BucketsObjects404ErrorModel? value)` [404] · `TryGetBucketsObjects429ErrorModel([NotNullWhen(true)] out BucketsObjects429ErrorModel? value)` [429] · `TryGetBucketsObjects500ErrorModel([NotNullWhen(true)] out BucketsObjects500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateObjectRequest` | `src/CosmicjsCom/Requests/Objects/CreateObjectRequest.cs` |
| `ObjectCreate` | `src/CosmicjsCom/Models/ObjectCreate.cs` |
| `ObjectResponse` | `src/CosmicjsCom/Models/ObjectResponse.cs` |
| `CreateObjectError` | `src/CosmicjsCom/Errors/CreateObjectError.cs` |
| `BucketsObjects400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects400ErrorModel.cs` |
| `BucketsObjects401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects401ErrorModel.cs` |
| `BucketsObjects402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects402ErrorModel.cs` |
| `BucketsObjects404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects404ErrorModel.cs` |
| `BucketsObjects429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects429ErrorModel.cs` |
| `BucketsObjects500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects500ErrorModel.cs` |

### DeleteObject

- **Auth**: `options.WriteKey`
- **Signature**: `DeleteObject(DeleteObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `ObjectId`
- **Query params (wire ← C#)**: `trigger_webhook` ← `TriggerWebhook`
- **Returns**: `BucketsObjectsResponse`
- **Error**: `ApiException<DeleteObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjects401ErrorModel([NotNullWhen(true)] out BucketsObjects401ErrorModel? value)` [401] · `TryGetBucketsObjects402ErrorModel([NotNullWhen(true)] out BucketsObjects402ErrorModel? value)` [402] · `TryGetBucketsObjects404ErrorModel([NotNullWhen(true)] out BucketsObjects404ErrorModel? value)` [404] · `TryGetBucketsObjects429ErrorModel([NotNullWhen(true)] out BucketsObjects429ErrorModel? value)` [429] · `TryGetBucketsObjects500ErrorModel([NotNullWhen(true)] out BucketsObjects500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteObjectRequest` | `src/CosmicjsCom/Requests/Objects/DeleteObjectRequest.cs` |
| `BucketsObjectsResponse` | `src/CosmicjsCom/Models/BucketsObjectsResponse.cs` |
| `DeleteObjectError` | `src/CosmicjsCom/Errors/DeleteObjectError.cs` |
| `BucketsObjects401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects401ErrorModel.cs` |
| `BucketsObjects402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects402ErrorModel.cs` |
| `BucketsObjects404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects404ErrorModel.cs` |
| `BucketsObjects429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects429ErrorModel.cs` |
| `BucketsObjects500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects500ErrorModel.cs` |

### GetObject

- **Auth**: `options.ReadKey`
- **Signature**: `GetObject(GetObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `ObjectId`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `preview_token` ← `PreviewToken`, `props` ← `Props`, `status` ← `Status`, `depth` ← `Depth`, `useCache` ← `UseCache`, `pretty` ← `Pretty`
- **Returns**: `ObjectResponse`
- **Error**: `ApiException<GetObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjects400ErrorModel([NotNullWhen(true)] out BucketsObjects400ErrorModel? value)` [400] · `TryGetBucketsObjects401ErrorModel([NotNullWhen(true)] out BucketsObjects401ErrorModel? value)` [401] · `TryGetBucketsObjects402ErrorModel([NotNullWhen(true)] out BucketsObjects402ErrorModel? value)` [402] · `TryGetBucketsObjects404ErrorModel([NotNullWhen(true)] out BucketsObjects404ErrorModel? value)` [404] · `TryGetBucketsObjects429ErrorModel([NotNullWhen(true)] out BucketsObjects429ErrorModel? value)` [429] · `TryGetBucketsObjects500ErrorModel([NotNullWhen(true)] out BucketsObjects500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetObjectRequest` | `src/CosmicjsCom/Requests/Objects/GetObjectRequest.cs` |
| `Status4VariantPumbdl` | `src/CosmicjsCom/Models/Enums/Status4VariantPumbdl.cs` |
| `ObjectResponse` | `src/CosmicjsCom/Models/ObjectResponse.cs` |
| `GetObjectError` | `src/CosmicjsCom/Errors/GetObjectError.cs` |
| `BucketsObjects400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects400ErrorModel.cs` |
| `BucketsObjects401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects401ErrorModel.cs` |
| `BucketsObjects402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects402ErrorModel.cs` |
| `BucketsObjects404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects404ErrorModel.cs` |
| `BucketsObjects429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects429ErrorModel.cs` |
| `BucketsObjects500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects500ErrorModel.cs` |

### ListObjects

- **Auth**: `options.ReadKey`
- **Signature**: `ListObjects(ListObjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `preview_token` ← `PreviewToken`, `query` ← `Query`, `props` ← `Props`, `status` ← `Status`, `sort` ← `Sort`, `limit` ← `Limit`, `skip` ← `Skip`, `depth` ← `Depth`, `after` ← `After`, `useCache` ← `UseCache`, `pretty` ← `Pretty`
- **Returns**: `ObjectListResponse`
- **Error**: `ApiException<ListObjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjects400ErrorModel([NotNullWhen(true)] out BucketsObjects400ErrorModel? value)` [400] · `TryGetBucketsObjects401ErrorModel([NotNullWhen(true)] out BucketsObjects401ErrorModel? value)` [401] · `TryGetBucketsObjects402ErrorModel([NotNullWhen(true)] out BucketsObjects402ErrorModel? value)` [402] · `TryGetBucketsObjects404ErrorModel([NotNullWhen(true)] out BucketsObjects404ErrorModel? value)` [404] · `TryGetBucketsObjects413ErrorListObjects([NotNullWhen(true)] out BucketsObjects413ErrorListObjects? value)` [413] · `TryGetBucketsObjects429ErrorModel([NotNullWhen(true)] out BucketsObjects429ErrorModel? value)` [429] · `TryGetBucketsObjects500ErrorModel([NotNullWhen(true)] out BucketsObjects500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListObjectsRequest` | `src/CosmicjsCom/Requests/Objects/ListObjectsRequest.cs` |
| `Status4VariantPumbdl` | `src/CosmicjsCom/Models/Enums/Status4VariantPumbdl.cs` |
| `ObjectListResponse` | `src/CosmicjsCom/Models/ObjectListResponse.cs` |
| `ListObjectsError` | `src/CosmicjsCom/Errors/ListObjectsError.cs` |
| `BucketsObjects400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects400ErrorModel.cs` |
| `BucketsObjects401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects401ErrorModel.cs` |
| `BucketsObjects402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects402ErrorModel.cs` |
| `BucketsObjects404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects404ErrorModel.cs` |
| `BucketsObjects413ErrorListObjects` | `src/CosmicjsCom/Models/BucketsObjects413ErrorListObjects.cs` |
| `BucketsObjects429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects429ErrorModel.cs` |
| `BucketsObjects500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects500ErrorModel.cs` |

### UpdateObject

- **Auth**: `options.WriteKey`
- **Signature**: `UpdateObject(UpdateObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `ObjectId`, `Body`
- **Returns**: `ObjectResponse`
- **Error**: `ApiException<UpdateObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjects400ErrorModel([NotNullWhen(true)] out BucketsObjects400ErrorModel? value)` [400] · `TryGetBucketsObjects401ErrorModel([NotNullWhen(true)] out BucketsObjects401ErrorModel? value)` [401] · `TryGetBucketsObjects402ErrorModel([NotNullWhen(true)] out BucketsObjects402ErrorModel? value)` [402] · `TryGetBucketsObjects404ErrorModel([NotNullWhen(true)] out BucketsObjects404ErrorModel? value)` [404] · `TryGetBucketsObjects429ErrorModel([NotNullWhen(true)] out BucketsObjects429ErrorModel? value)` [429] · `TryGetBucketsObjects500ErrorModel([NotNullWhen(true)] out BucketsObjects500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateObjectRequest` | `src/CosmicjsCom/Requests/Objects/UpdateObjectRequest.cs` |
| `BucketsObjectsRequestUpdateObject` | `src/CosmicjsCom/Models/BucketsObjectsRequestUpdateObject.cs` |
| `ObjectResponse` | `src/CosmicjsCom/Models/ObjectResponse.cs` |
| `UpdateObjectError` | `src/CosmicjsCom/Errors/UpdateObjectError.cs` |
| `BucketsObjects400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects400ErrorModel.cs` |
| `BucketsObjects401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects401ErrorModel.cs` |
| `BucketsObjects402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects402ErrorModel.cs` |
| `BucketsObjects404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects404ErrorModel.cs` |
| `BucketsObjects429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects429ErrorModel.cs` |
| `BucketsObjects500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjects500ErrorModel.cs` |

