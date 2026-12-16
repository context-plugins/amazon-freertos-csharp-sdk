<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoftwareConfigurations — operations

Accessor: `client.SoftwareConfigurations` · Source: `src/AmazonFreertos/Api/SoftwareConfigurations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSoftwareConfiguration

- **Auth**: `options.AwsSigV4`
- **Signature**: `CreateSoftwareConfiguration(CreateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SoftwareConfiguration`
- **Result**: `Task<ApiResult<SoftwareConfiguration, CreateSoftwareConfigurationError>> CreateSoftwareConfigurationAsResult(CreateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSoftwareConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSoftwareConfigurationOperationRequest` | `src/AmazonFreertos/Requests/SoftwareConfigurations/CreateSoftwareConfigurationOperationRequest.cs` |
| `CreateSoftwareConfigurationRequest` | `src/AmazonFreertos/Models/CreateSoftwareConfigurationRequest.cs` |
| `SoftwareConfiguration` | `src/AmazonFreertos/Models/SoftwareConfiguration.cs` |
| `CreateSoftwareConfigurationError` | `src/AmazonFreertos/Errors/CreateSoftwareConfigurationError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### DeleteSoftwareConfiguration

- **Auth**: `options.AwsSigV4`
- **Signature**: `DeleteSoftwareConfiguration(DeleteSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigId`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSoftwareConfigurationError>> DeleteSoftwareConfigurationAsResult(DeleteSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSoftwareConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSoftwareConfigurationRequest` | `src/AmazonFreertos/Requests/SoftwareConfigurations/DeleteSoftwareConfigurationRequest.cs` |
| `DeleteSoftwareConfigurationError` | `src/AmazonFreertos/Errors/DeleteSoftwareConfigurationError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### DescribeSoftwareConfiguration

- **Auth**: `options.AwsSigV4`
- **Signature**: `DescribeSoftwareConfiguration(DescribeSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigId`
- **Returns**: `SoftwareConfiguration`
- **Result**: `Task<ApiResult<SoftwareConfiguration, DescribeSoftwareConfigurationError>> DescribeSoftwareConfigurationAsResult(DescribeSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSoftwareConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSoftwareConfigurationRequest` | `src/AmazonFreertos/Requests/SoftwareConfigurations/DescribeSoftwareConfigurationRequest.cs` |
| `SoftwareConfiguration` | `src/AmazonFreertos/Models/SoftwareConfiguration.cs` |
| `DescribeSoftwareConfigurationError` | `src/AmazonFreertos/Errors/DescribeSoftwareConfigurationError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### ListSoftwareConfigurations

- **Auth**: `options.AwsSigV4`
- **Signature**: `ListSoftwareConfigurations(ListSoftwareConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `SoftwareConfigurationRecordsResponse`
- **Result**: `Task<ApiResult<SoftwareConfigurationRecordsResponse, ListSoftwareConfigurationsError>> ListSoftwareConfigurationsAsResult(ListSoftwareConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSoftwareConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSoftwareConfigurationsRequest` | `src/AmazonFreertos/Requests/SoftwareConfigurations/ListSoftwareConfigurationsRequest.cs` |
| `SoftwareConfigurationRecordsResponse` | `src/AmazonFreertos/Models/SoftwareConfigurationRecordsResponse.cs` |
| `ListSoftwareConfigurationsError` | `src/AmazonFreertos/Errors/ListSoftwareConfigurationsError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

### UpdateSoftwareConfiguration

- **Auth**: `options.AwsSigV4`
- **Signature**: `UpdateSoftwareConfiguration(UpdateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ConfigId`, `Body`
- **Returns**: `SoftwareConfiguration`
- **Result**: `Task<ApiResult<SoftwareConfiguration, UpdateSoftwareConfigurationError>> UpdateSoftwareConfigurationAsResult(UpdateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSoftwareConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSoftwareConfigurationOperationRequest` | `src/AmazonFreertos/Requests/SoftwareConfigurations/UpdateSoftwareConfigurationOperationRequest.cs` |
| `UpdateSoftwareConfigurationRequest` | `src/AmazonFreertos/Models/UpdateSoftwareConfigurationRequest.cs` |
| `SoftwareConfiguration` | `src/AmazonFreertos/Models/SoftwareConfiguration.cs` |
| `UpdateSoftwareConfigurationError` | `src/AmazonFreertos/Errors/UpdateSoftwareConfigurationError.cs` |
| `ErrorResponseModel` | `src/AmazonFreertos/Models/ErrorResponseModel.cs` |

