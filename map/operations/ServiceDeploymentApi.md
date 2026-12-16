<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServiceDeploymentApi — operations

Accessor: `client.ServiceDeploymentApi` · Source: `src/AmazonEcs/Api/ServiceDeploymentApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeServiceDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServiceDeployments(DescribeServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeServiceDeploymentsError>> DescribeServiceDeploymentsAsResult(DescribeServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeServiceDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServiceDeploymentsOperationRequest` | `src/AmazonEcs/Requests/ServiceDeploymentApi/DescribeServiceDeploymentsOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi.cs` |
| `DescribeServiceDeploymentsError` | `src/AmazonEcs/Errors/DescribeServiceDeploymentsError.cs` |

### ListServiceDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceDeployments(ListServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListServiceDeploymentsError>> ListServiceDeploymentsAsResult(ListServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceDeploymentsOperationRequest` | `src/AmazonEcs/Requests/ServiceDeploymentApi/ListServiceDeploymentsOperationRequest.cs` |
| `XAmzTargetListServiceDeployments` | `src/AmazonEcs/Models/Enums/XAmzTargetListServiceDeployments.cs` |
| `ListServiceDeploymentsError` | `src/AmazonEcs/Errors/ListServiceDeploymentsError.cs` |

### StopServiceDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `StopServiceDeployment(StopServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopServiceDeploymentError>> StopServiceDeploymentAsResult(StopServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopServiceDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopServiceDeploymentOperationRequest` | `src/AmazonEcs/Requests/ServiceDeploymentApi/StopServiceDeploymentOperationRequest.cs` |
| `XAmzTargetStopServiceDeployment` | `src/AmazonEcs/Models/Enums/XAmzTargetStopServiceDeployment.cs` |
| `StopServiceDeploymentError` | `src/AmazonEcs/Errors/StopServiceDeploymentError.cs` |

