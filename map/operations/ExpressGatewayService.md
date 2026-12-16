<!-- Generated file — do not edit; regenerated with the SDK. -->

# ExpressGatewayService — operations

Accessor: `client.ExpressGatewayService` · Source: `src/AmazonEcs/Api/ExpressGatewayService.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateExpressGatewayService

- **Auth**: `options.Sigv4`
- **Signature**: `CreateExpressGatewayService(CreateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateExpressGatewayServiceError>> CreateExpressGatewayServiceAsResult(CreateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateExpressGatewayServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateExpressGatewayServiceOperationRequest` | `src/AmazonEcs/Requests/ExpressGatewayService/CreateExpressGatewayServiceOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi.cs` |
| `CreateExpressGatewayServiceError` | `src/AmazonEcs/Errors/CreateExpressGatewayServiceError.cs` |

### DeleteExpressGatewayService

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteExpressGatewayService(DeleteExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteExpressGatewayServiceError>> DeleteExpressGatewayServiceAsResult(DeleteExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteExpressGatewayServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteExpressGatewayServiceOperationRequest` | `src/AmazonEcs/Requests/ExpressGatewayService/DeleteExpressGatewayServiceOperationRequest.cs` |
| `XAmzTargetDeleteExpressGatewayService` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteExpressGatewayService.cs` |
| `DeleteExpressGatewayServiceError` | `src/AmazonEcs/Errors/DeleteExpressGatewayServiceError.cs` |

### DescribeExpressGatewayService

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExpressGatewayService(DescribeExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeExpressGatewayServiceError>> DescribeExpressGatewayServiceAsResult(DescribeExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeExpressGatewayServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExpressGatewayServiceOperationRequest` | `src/AmazonEcs/Requests/ExpressGatewayService/DescribeExpressGatewayServiceOperationRequest.cs` |
| `XAmzTargetDescribeExpressGatewayService` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeExpressGatewayService.cs` |
| `DescribeExpressGatewayServiceError` | `src/AmazonEcs/Errors/DescribeExpressGatewayServiceError.cs` |

### UpdateExpressGatewayService

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateExpressGatewayService(UpdateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateExpressGatewayServiceError>> UpdateExpressGatewayServiceAsResult(UpdateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateExpressGatewayServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateExpressGatewayServiceOperationRequest` | `src/AmazonEcs/Requests/ExpressGatewayService/UpdateExpressGatewayServiceOperationRequest.cs` |
| `XAmzTargetUpdateExpressGatewayService` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateExpressGatewayService.cs` |
| `UpdateExpressGatewayServiceError` | `src/AmazonEcs/Errors/UpdateExpressGatewayServiceError.cs` |

