<!-- Generated file — do not edit; regenerated with the SDK. -->

# OtaUpdates — operations

Accessor: `client.OtaUpdates` · Source: `src/AmazonFreertos/Api/OtaUpdates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateOtaUpdate

- **Auth**: `options.AwsSigV4`
- **Signature**: `CreateOtaUpdate(CreateOtaUpdateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `OtaUpdate`
- **Result**: `Task<ApiResult<OtaUpdate, CreateOtaUpdateError>> CreateOtaUpdateAsResult(CreateOtaUpdateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateOtaUpdateOperationRequest` | `src/AmazonFreertos/Requests/OtaUpdates/CreateOtaUpdateOperationRequest.cs` |
| `CreateOtaUpdateRequest` | `src/AmazonFreertos/Models/CreateOtaUpdateRequest.cs` |
| `OtaUpdate` | `src/AmazonFreertos/Models/OtaUpdate.cs` |
| `CreateOtaUpdateError` | `src/AmazonFreertos/Errors/CreateOtaUpdateError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### DeleteOtaUpdate

- **Auth**: `options.AwsSigV4`
- **Signature**: `DeleteOtaUpdate(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`
- **Query params (wire ← C#)**: `deleteStream` ← `DeleteStream`, `forceDeleteAWSJob` ← `ForceDeleteAwsJob`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteOtaUpdateError>> DeleteOtaUpdateAsResult(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOtaUpdateRequest` | `src/AmazonFreertos/Requests/OtaUpdates/DeleteOtaUpdateRequest.cs` |
| `DeleteOtaUpdateError` | `src/AmazonFreertos/Errors/DeleteOtaUpdateError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### GetOtaUpdate

- **Auth**: `options.AwsSigV4`
- **Signature**: `GetOtaUpdate(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OtaUpdateId`
- **Returns**: `OtaUpdateInfo`
- **Result**: `Task<ApiResult<OtaUpdateInfo, GetOtaUpdateError>> GetOtaUpdateAsResult(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOtaUpdateError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOtaUpdateRequest` | `src/AmazonFreertos/Requests/OtaUpdates/GetOtaUpdateRequest.cs` |
| `OtaUpdateInfo` | `src/AmazonFreertos/Models/OtaUpdateInfo.cs` |
| `GetOtaUpdateError` | `src/AmazonFreertos/Errors/GetOtaUpdateError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### ListOtaUpdates

- **Auth**: `options.AwsSigV4`
- **Signature**: `ListOtaUpdates(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `otaUpdateStatus` ← `OtaUpdateStatus`
- **Returns**: `OtaUpdatesResponse`
- **Result**: `Task<ApiResult<OtaUpdatesResponse, ListOtaUpdatesError>> ListOtaUpdatesAsResult(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListOtaUpdatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOtaUpdatesRequest` | `src/AmazonFreertos/Requests/OtaUpdates/ListOtaUpdatesRequest.cs` |
| `OtaUpdatesResponse` | `src/AmazonFreertos/Models/OtaUpdatesResponse.cs` |
| `ListOtaUpdatesError` | `src/AmazonFreertos/Errors/ListOtaUpdatesError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

