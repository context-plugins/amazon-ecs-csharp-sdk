<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContainerInstances — operations

Accessor: `client.ContainerInstances` · Source: `src/AmazonEcs/Api/ContainerInstances.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterContainerInstance

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterContainerInstance(DeregisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeregisterContainerInstanceError>> DeregisterContainerInstanceAsResult(DeregisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterContainerInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterContainerInstanceOperationRequest` | `src/AmazonEcs/Requests/ContainerInstances/DeregisterContainerInstanceOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi.cs` |
| `DeregisterContainerInstanceError` | `src/AmazonEcs/Errors/DeregisterContainerInstanceError.cs` |

### DescribeContainerInstances

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeContainerInstances(DescribeContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeContainerInstancesError>> DescribeContainerInstancesAsResult(DescribeContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeContainerInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeContainerInstancesOperationRequest` | `src/AmazonEcs/Requests/ContainerInstances/DescribeContainerInstancesOperationRequest.cs` |
| `XAmzTargetDescribeContainerInstances` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeContainerInstances.cs` |
| `DescribeContainerInstancesError` | `src/AmazonEcs/Errors/DescribeContainerInstancesError.cs` |

### ListContainerInstances

- **Auth**: `options.Sigv4`
- **Signature**: `ListContainerInstances(ListContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListContainerInstancesError>> ListContainerInstancesAsResult(ListContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListContainerInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListContainerInstancesOperationRequest` | `src/AmazonEcs/Requests/ContainerInstances/ListContainerInstancesOperationRequest.cs` |
| `XAmzTargetListContainerInstances` | `src/AmazonEcs/Models/Enums/XAmzTargetListContainerInstances.cs` |
| `ListContainerInstancesError` | `src/AmazonEcs/Errors/ListContainerInstancesError.cs` |

### RegisterContainerInstance

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterContainerInstance(RegisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RegisterContainerInstanceError>> RegisterContainerInstanceAsResult(RegisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterContainerInstanceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterContainerInstanceOperationRequest` | `src/AmazonEcs/Requests/ContainerInstances/RegisterContainerInstanceOperationRequest.cs` |
| `XAmzTargetRegisterContainerInstance` | `src/AmazonEcs/Models/Enums/XAmzTargetRegisterContainerInstance.cs` |
| `RegisterContainerInstanceError` | `src/AmazonEcs/Errors/RegisterContainerInstanceError.cs` |

