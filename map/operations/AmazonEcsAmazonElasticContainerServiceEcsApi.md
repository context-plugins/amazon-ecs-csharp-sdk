<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonEcsAmazonElasticContainerServiceEcsApi — operations

Accessor: `client.AmazonEcsAmazonElasticContainerServiceEcsApi` · Source: `src/AmazonEcs/Api/AmazonEcsAmazonElasticContainerServiceEcsApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateService

- **Auth**: `options.Sigv4`
- **Signature**: `CreateService(CreateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateServiceError>> CreateServiceAsResult(CreateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServiceOperationRequest` | `src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/CreateServiceOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi.cs` |
| `CreateServiceError` | `src/AmazonEcs/Errors/CreateServiceError.cs` |

### DeleteService

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteService(DeleteServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteServiceError>> DeleteServiceAsResult(DeleteServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceOperationRequest` | `src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/DeleteServiceOperationRequest.cs` |
| `XAmzTargetDeleteService` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteService.cs` |
| `DeleteServiceError` | `src/AmazonEcs/Errors/DeleteServiceError.cs` |

### DescribeServices

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServices(DescribeServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeServicesError>> DescribeServicesAsResult(DescribeServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeServicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServicesOperationRequest` | `src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/DescribeServicesOperationRequest.cs` |
| `XAmzTargetDescribeServices` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeServices.cs` |
| `DescribeServicesError` | `src/AmazonEcs/Errors/DescribeServicesError.cs` |

### ListServices

- **Auth**: `options.Sigv4`
- **Signature**: `ListServices(ListServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListServicesError>> ListServicesAsResult(ListServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServicesOperationRequest` | `src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/ListServicesOperationRequest.cs` |
| `XAmzTargetListServices` | `src/AmazonEcs/Models/Enums/XAmzTargetListServices.cs` |
| `ListServicesError` | `src/AmazonEcs/Errors/ListServicesError.cs` |

### UpdateService

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateService(UpdateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateServiceError>> UpdateServiceAsResult(UpdateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceOperationRequest` | `src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/UpdateServiceOperationRequest.cs` |
| `XAmzTargetUpdateService` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateService.cs` |
| `UpdateServiceError` | `src/AmazonEcs/Errors/UpdateServiceError.cs` |

