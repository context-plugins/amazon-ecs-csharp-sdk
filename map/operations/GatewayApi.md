<!-- Generated file — do not edit; regenerated with the SDK. -->

# GatewayApi — operations

Accessor: `client.GatewayApi` · Source: `src/AmazonEcs/Api/GatewayApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateGatewayWithCluster

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateGatewayWithCluster(AssociateGatewayWithClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateGatewayWithClusterError>> AssociateGatewayWithClusterAsResult(AssociateGatewayWithClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateGatewayWithClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateGatewayWithClusterOperationRequest` | `src/AmazonEcs/Requests/GatewayApi/AssociateGatewayWithClusterOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceGatewayApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceGatewayApi.cs` |
| `AssociateGatewayWithClusterError` | `src/AmazonEcs/Errors/AssociateGatewayWithClusterError.cs` |

### CreateGateway

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGateway(CreateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateGatewayError>> CreateGatewayAsResult(CreateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGatewayOperationRequest` | `src/AmazonEcs/Requests/GatewayApi/CreateGatewayOperationRequest.cs` |
| `XAmzTargetCreateGateway` | `src/AmazonEcs/Models/Enums/XAmzTargetCreateGateway.cs` |
| `CreateGatewayError` | `src/AmazonEcs/Errors/CreateGatewayError.cs` |

### DeleteGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGateway(DeleteGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteGatewayError>> DeleteGatewayAsResult(DeleteGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGatewayOperationRequest` | `src/AmazonEcs/Requests/GatewayApi/DeleteGatewayOperationRequest.cs` |
| `XAmzTargetDeleteGateway` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteGateway.cs` |
| `DeleteGatewayError` | `src/AmazonEcs/Errors/DeleteGatewayError.cs` |

### DescribeGateway

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGateway(DescribeGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeGatewayError>> DescribeGatewayAsResult(DescribeGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGatewayOperationRequest` | `src/AmazonEcs/Requests/GatewayApi/DescribeGatewayOperationRequest.cs` |
| `XAmzTargetDescribeGateway` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeGateway.cs` |
| `DescribeGatewayError` | `src/AmazonEcs/Errors/DescribeGatewayError.cs` |

### DisassociateGatewayFromCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateGatewayFromCluster(DisassociateGatewayFromClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateGatewayFromClusterError>> DisassociateGatewayFromClusterAsResult(DisassociateGatewayFromClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateGatewayFromClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateGatewayFromClusterOperationRequest` | `src/AmazonEcs/Requests/GatewayApi/DisassociateGatewayFromClusterOperationRequest.cs` |
| `XAmzTargetDisassociateGatewayFromCluster` | `src/AmazonEcs/Models/Enums/XAmzTargetDisassociateGatewayFromCluster.cs` |
| `DisassociateGatewayFromClusterError` | `src/AmazonEcs/Errors/DisassociateGatewayFromClusterError.cs` |

### ListGateways

- **Auth**: `options.Sigv4`
- **Signature**: `ListGateways(ListGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListGatewaysError>> ListGatewaysAsResult(ListGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGatewaysError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGatewaysOperationRequest` | `src/AmazonEcs/Requests/GatewayApi/ListGatewaysOperationRequest.cs` |
| `XAmzTargetListGateways` | `src/AmazonEcs/Models/Enums/XAmzTargetListGateways.cs` |
| `ListGatewaysError` | `src/AmazonEcs/Errors/ListGatewaysError.cs` |

### UpdateGateway

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGateway(UpdateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateGatewayError>> UpdateGatewayAsResult(UpdateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateGatewayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGatewayOperationRequest` | `src/AmazonEcs/Requests/GatewayApi/UpdateGatewayOperationRequest.cs` |
| `XAmzTargetUpdateGateway` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateGateway.cs` |
| `UpdateGatewayError` | `src/AmazonEcs/Errors/UpdateGatewayError.cs` |

