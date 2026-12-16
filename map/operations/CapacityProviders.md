<!-- Generated file — do not edit; regenerated with the SDK. -->

# CapacityProviders — operations

Accessor: `client.CapacityProviders` · Source: `src/AmazonEcs/Api/CapacityProviders.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCapacityProvider

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCapacityProvider(CreateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCapacityProviderError>> CreateCapacityProviderAsResult(CreateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCapacityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCapacityProviderOperationRequest` | `src/AmazonEcs/Requests/CapacityProviders/CreateCapacityProviderOperationRequest.cs` |
| `XAmzTargetCreateCapacityProvider` | `src/AmazonEcs/Models/Enums/XAmzTargetCreateCapacityProvider.cs` |
| `CreateCapacityProviderError` | `src/AmazonEcs/Errors/CreateCapacityProviderError.cs` |

### DeleteCapacityProvider

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCapacityProvider(DeleteCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCapacityProviderError>> DeleteCapacityProviderAsResult(DeleteCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCapacityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCapacityProviderOperationRequest` | `src/AmazonEcs/Requests/CapacityProviders/DeleteCapacityProviderOperationRequest.cs` |
| `XAmzTargetDeleteCapacityProvider` | `src/AmazonEcs/Models/Enums/XAmzTargetDeleteCapacityProvider.cs` |
| `DeleteCapacityProviderError` | `src/AmazonEcs/Errors/DeleteCapacityProviderError.cs` |

### DescribeCapacityProviders

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCapacityProviders(DescribeCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCapacityProvidersError>> DescribeCapacityProvidersAsResult(DescribeCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCapacityProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCapacityProvidersOperationRequest` | `src/AmazonEcs/Requests/CapacityProviders/DescribeCapacityProvidersOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi.cs` |
| `DescribeCapacityProvidersError` | `src/AmazonEcs/Errors/DescribeCapacityProvidersError.cs` |

### UpdateCapacityProvider

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCapacityProvider(UpdateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateCapacityProviderError>> UpdateCapacityProviderAsResult(UpdateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCapacityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCapacityProviderOperationRequest` | `src/AmazonEcs/Requests/CapacityProviders/UpdateCapacityProviderOperationRequest.cs` |
| `XAmzTargetUpdateCapacityProvider` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateCapacityProvider.cs` |
| `UpdateCapacityProviderError` | `src/AmazonEcs/Errors/UpdateCapacityProviderError.cs` |

