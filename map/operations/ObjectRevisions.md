<!-- Generated file — do not edit; regenerated with the SDK. -->

# ObjectRevisions — operations

Accessor: `client.ObjectRevisions` · Source: `src/CosmicjsCom/Api/ObjectRevisions.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateObjectRevision

- **Auth**: `options.WriteKey`
- **Signature**: `CreateObjectRevision(CreateObjectRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `ObjectId`, `Body`
- **Returns**: `RevisionResponse`
- **Error**: `ApiException<CreateObjectRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectsRevisions400ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions400ErrorModel? value)` [400] · `TryGetBucketsObjectsRevisions401ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions401ErrorModel? value)` [401] · `TryGetBucketsObjectsRevisions402ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions402ErrorModel? value)` [402] · `TryGetBucketsObjectsRevisions404ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions404ErrorModel? value)` [404] · `TryGetBucketsObjectsRevisions429ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions429ErrorModel? value)` [429] · `TryGetBucketsObjectsRevisions500ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateObjectRevisionRequest` | `src/CosmicjsCom/Requests/ObjectRevisions/CreateObjectRevisionRequest.cs` |
| `BucketsObjectsRevisionsRequest` | `src/CosmicjsCom/Models/BucketsObjectsRevisionsRequest.cs` |
| `RevisionResponse` | `src/CosmicjsCom/Models/RevisionResponse.cs` |
| `CreateObjectRevisionError` | `src/CosmicjsCom/Errors/CreateObjectRevisionError.cs` |
| `BucketsObjectsRevisions400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions400ErrorModel.cs` |
| `BucketsObjectsRevisions401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions401ErrorModel.cs` |
| `BucketsObjectsRevisions402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions402ErrorModel.cs` |
| `BucketsObjectsRevisions404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions404ErrorModel.cs` |
| `BucketsObjectsRevisions429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions429ErrorModel.cs` |
| `BucketsObjectsRevisions500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions500ErrorModel.cs` |

### GetObjectRevision

- **Auth**: `options.ReadKey`
- **Signature**: `GetObjectRevision(GetObjectRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `ObjectId`, `RevisionId`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `preview_token` ← `PreviewToken`, `props` ← `Props`, `useCache` ← `UseCache`, `pretty` ← `Pretty`
- **Returns**: `RevisionResponse`
- **Error**: `ApiException<GetObjectRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision? value)` [400] · `TryGetBucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision? value)` [401] · `TryGetBucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision? value)` [402] · `TryGetBucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision? value)` [404] · `TryGetBucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision? value)` [429] · `TryGetBucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision([NotNullWhen(true)] out BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetObjectRevisionRequest` | `src/CosmicjsCom/Requests/ObjectRevisions/GetObjectRevisionRequest.cs` |
| `RevisionResponse` | `src/CosmicjsCom/Models/RevisionResponse.cs` |
| `GetObjectRevisionError` | `src/CosmicjsCom/Errors/GetObjectRevisionError.cs` |
| `BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision` | `src/CosmicjsCom/Models/BucketsObjectsRevisionsRevisionId400ErrorGetObjectRevision.cs` |
| `BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision` | `src/CosmicjsCom/Models/BucketsObjectsRevisionsRevisionId401ErrorGetObjectRevision.cs` |
| `BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision` | `src/CosmicjsCom/Models/BucketsObjectsRevisionsRevisionId402ErrorGetObjectRevision.cs` |
| `BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision` | `src/CosmicjsCom/Models/BucketsObjectsRevisionsRevisionId404ErrorGetObjectRevision.cs` |
| `BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision` | `src/CosmicjsCom/Models/BucketsObjectsRevisionsRevisionId429ErrorGetObjectRevision.cs` |
| `BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision` | `src/CosmicjsCom/Models/BucketsObjectsRevisionsRevisionId500ErrorGetObjectRevision.cs` |

### ListObjectRevisions

- **Auth**: `options.ReadKey`
- **Signature**: `ListObjectRevisions(ListObjectRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Slug`, `ObjectId`
- **Query params (wire ← C#)**: `read_key` ← `ReadKey`, `preview_token` ← `PreviewToken`, `props` ← `Props`, `sort` ← `Sort`, `limit` ← `Limit`, `skip` ← `Skip`, `useCache` ← `UseCache`, `pretty` ← `Pretty`
- **Returns**: `RevisionListResponse`
- **Error**: `ApiException<ListObjectRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBucketsObjectsRevisions400ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions400ErrorModel? value)` [400] · `TryGetBucketsObjectsRevisions401ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions401ErrorModel? value)` [401] · `TryGetBucketsObjectsRevisions402ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions402ErrorModel? value)` [402] · `TryGetBucketsObjectsRevisions404ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions404ErrorModel? value)` [404] · `TryGetBucketsObjectsRevisions429ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions429ErrorModel? value)` [429] · `TryGetBucketsObjectsRevisions500ErrorModel([NotNullWhen(true)] out BucketsObjectsRevisions500ErrorModel? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListObjectRevisionsRequest` | `src/CosmicjsCom/Requests/ObjectRevisions/ListObjectRevisionsRequest.cs` |
| `Sort1ListObjectRevisions` | `src/CosmicjsCom/Models/Enums/Sort1ListObjectRevisions.cs` |
| `RevisionListResponse` | `src/CosmicjsCom/Models/RevisionListResponse.cs` |
| `ListObjectRevisionsError` | `src/CosmicjsCom/Errors/ListObjectRevisionsError.cs` |
| `BucketsObjectsRevisions400ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions400ErrorModel.cs` |
| `BucketsObjectsRevisions401ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions401ErrorModel.cs` |
| `BucketsObjectsRevisions402ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions402ErrorModel.cs` |
| `BucketsObjectsRevisions404ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions404ErrorModel.cs` |
| `BucketsObjectsRevisions429ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions429ErrorModel.cs` |
| `BucketsObjectsRevisions500ErrorModel` | `src/CosmicjsCom/Models/BucketsObjectsRevisions500ErrorModel.cs` |

