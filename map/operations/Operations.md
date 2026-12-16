<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonEcs/Api/Operations.cs` · 27 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ContinueServiceDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `ContinueServiceDeployment(ContinueServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ContinueServiceDeploymentError>> ContinueServiceDeploymentAsResult(ContinueServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ContinueServiceDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContinueServiceDeploymentOperationRequest` | `src/AmazonEcs/Requests/Operations/ContinueServiceDeploymentOperationRequest.cs` |
| `XAmzTargetAmazonEc2ContainerServiceOperationsApi` | `src/AmazonEcs/Models/Enums/XAmzTargetAmazonEc2ContainerServiceOperationsApi.cs` |
| `ContinueServiceDeploymentError` | `src/AmazonEcs/Errors/ContinueServiceDeploymentError.cs` |

### DescribeDaemonDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDaemonDeployments(DescribeDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDaemonDeploymentsError>> DescribeDaemonDeploymentsAsResult(DescribeDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDaemonDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDaemonDeploymentsOperationRequest` | `src/AmazonEcs/Requests/Operations/DescribeDaemonDeploymentsOperationRequest.cs` |
| `XAmzTargetDescribeDaemonDeployments` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeDaemonDeployments.cs` |
| `DescribeDaemonDeploymentsError` | `src/AmazonEcs/Errors/DescribeDaemonDeploymentsError.cs` |

### DescribeDaemonRevisions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDaemonRevisions(DescribeDaemonRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDaemonRevisionsError>> DescribeDaemonRevisionsAsResult(DescribeDaemonRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDaemonRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDaemonRevisionsOperationRequest` | `src/AmazonEcs/Requests/Operations/DescribeDaemonRevisionsOperationRequest.cs` |
| `XAmzTargetDescribeDaemonRevisions` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeDaemonRevisions.cs` |
| `DescribeDaemonRevisionsError` | `src/AmazonEcs/Errors/DescribeDaemonRevisionsError.cs` |

### DescribeGatewayResources

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGatewayResources(DescribeGatewayResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeGatewayResourcesError>> DescribeGatewayResourcesAsResult(DescribeGatewayResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGatewayResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGatewayResourcesOperationRequest` | `src/AmazonEcs/Requests/Operations/DescribeGatewayResourcesOperationRequest.cs` |
| `XAmzTargetDescribeGatewayResources` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeGatewayResources.cs` |
| `DescribeGatewayResourcesError` | `src/AmazonEcs/Errors/DescribeGatewayResourcesError.cs` |

### DescribeGatewayRoute

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGatewayRoute(DescribeGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeGatewayRouteError>> DescribeGatewayRouteAsResult(DescribeGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGatewayRouteError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGatewayRouteOperationRequest` | `src/AmazonEcs/Requests/Operations/DescribeGatewayRouteOperationRequest.cs` |
| `XAmzTargetDescribeGatewayRoute` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeGatewayRoute.cs` |
| `DescribeGatewayRouteError` | `src/AmazonEcs/Errors/DescribeGatewayRouteError.cs` |

### DescribeServiceRevisions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServiceRevisions(DescribeServiceRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeServiceRevisionsError>> DescribeServiceRevisionsAsResult(DescribeServiceRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeServiceRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServiceRevisionsOperationRequest` | `src/AmazonEcs/Requests/Operations/DescribeServiceRevisionsOperationRequest.cs` |
| `XAmzTargetDescribeServiceRevisions` | `src/AmazonEcs/Models/Enums/XAmzTargetDescribeServiceRevisions.cs` |
| `DescribeServiceRevisionsError` | `src/AmazonEcs/Errors/DescribeServiceRevisionsError.cs` |

### DiscoverPollEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DiscoverPollEndpoint(DiscoverPollEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DiscoverPollEndpointError>> DiscoverPollEndpointAsResult(DiscoverPollEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DiscoverPollEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DiscoverPollEndpointOperationRequest` | `src/AmazonEcs/Requests/Operations/DiscoverPollEndpointOperationRequest.cs` |
| `XAmzTargetDiscoverPollEndpoint` | `src/AmazonEcs/Models/Enums/XAmzTargetDiscoverPollEndpoint.cs` |
| `DiscoverPollEndpointError` | `src/AmazonEcs/Errors/DiscoverPollEndpointError.cs` |

### ExecuteCommand

- **Auth**: `options.Sigv4`
- **Signature**: `ExecuteCommand(ExecuteCommandOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ExecuteCommandError>> ExecuteCommandAsResult(ExecuteCommandOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExecuteCommandError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteCommandOperationRequest` | `src/AmazonEcs/Requests/Operations/ExecuteCommandOperationRequest.cs` |
| `XAmzTargetExecuteCommand` | `src/AmazonEcs/Models/Enums/XAmzTargetExecuteCommand.cs` |
| `ExecuteCommandError` | `src/AmazonEcs/Errors/ExecuteCommandError.cs` |

### GetTaskProtection

- **Auth**: `options.Sigv4`
- **Signature**: `GetTaskProtection(GetTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetTaskProtectionError>> GetTaskProtectionAsResult(GetTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetTaskProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskProtectionOperationRequest` | `src/AmazonEcs/Requests/Operations/GetTaskProtectionOperationRequest.cs` |
| `XAmzTargetGetTaskProtection` | `src/AmazonEcs/Models/Enums/XAmzTargetGetTaskProtection.cs` |
| `GetTaskProtectionError` | `src/AmazonEcs/Errors/GetTaskProtectionError.cs` |

### ListDaemonDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListDaemonDeployments(ListDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDaemonDeploymentsError>> ListDaemonDeploymentsAsResult(ListDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDaemonDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDaemonDeploymentsOperationRequest` | `src/AmazonEcs/Requests/Operations/ListDaemonDeploymentsOperationRequest.cs` |
| `XAmzTargetListDaemonDeployments` | `src/AmazonEcs/Models/Enums/XAmzTargetListDaemonDeployments.cs` |
| `ListDaemonDeploymentsError` | `src/AmazonEcs/Errors/ListDaemonDeploymentsError.cs` |

### ListGatewayClusterAssociations

- **Auth**: `options.Sigv4`
- **Signature**: `ListGatewayClusterAssociations(ListGatewayClusterAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListGatewayClusterAssociationsError>> ListGatewayClusterAssociationsAsResult(ListGatewayClusterAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGatewayClusterAssociationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGatewayClusterAssociationsOperationRequest` | `src/AmazonEcs/Requests/Operations/ListGatewayClusterAssociationsOperationRequest.cs` |
| `XAmzTargetListGatewayClusterAssociations` | `src/AmazonEcs/Models/Enums/XAmzTargetListGatewayClusterAssociations.cs` |
| `ListGatewayClusterAssociationsError` | `src/AmazonEcs/Errors/ListGatewayClusterAssociationsError.cs` |

### ListGatewayRoutes

- **Auth**: `options.Sigv4`
- **Signature**: `ListGatewayRoutes(ListGatewayRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListGatewayRoutesError>> ListGatewayRoutesAsResult(ListGatewayRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGatewayRoutesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGatewayRoutesOperationRequest` | `src/AmazonEcs/Requests/Operations/ListGatewayRoutesOperationRequest.cs` |
| `XAmzTargetListGatewayRoutes` | `src/AmazonEcs/Models/Enums/XAmzTargetListGatewayRoutes.cs` |
| `ListGatewayRoutesError` | `src/AmazonEcs/Errors/ListGatewayRoutesError.cs` |

### ListServicesByNamespace

- **Auth**: `options.Sigv4`
- **Signature**: `ListServicesByNamespace(ListServicesByNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListServicesByNamespaceError>> ListServicesByNamespaceAsResult(ListServicesByNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServicesByNamespaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServicesByNamespaceOperationRequest` | `src/AmazonEcs/Requests/Operations/ListServicesByNamespaceOperationRequest.cs` |
| `XAmzTargetListServicesByNamespace` | `src/AmazonEcs/Models/Enums/XAmzTargetListServicesByNamespace.cs` |
| `ListServicesByNamespaceError` | `src/AmazonEcs/Errors/ListServicesByNamespaceError.cs` |

### ListTagsForResource2

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResource2Error>> ListTagsForResource2AsResult(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource2Request` | `src/AmazonEcs/Requests/Operations/ListTagsForResource2Request.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonEcs/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResource2Error` | `src/AmazonEcs/Errors/ListTagsForResource2Error.cs` |

### ListTaskDefinitionFamilies

- **Auth**: `options.Sigv4`
- **Signature**: `ListTaskDefinitionFamilies(ListTaskDefinitionFamiliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTaskDefinitionFamiliesError>> ListTaskDefinitionFamiliesAsResult(ListTaskDefinitionFamiliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTaskDefinitionFamiliesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTaskDefinitionFamiliesOperationRequest` | `src/AmazonEcs/Requests/Operations/ListTaskDefinitionFamiliesOperationRequest.cs` |
| `XAmzTargetListTaskDefinitionFamilies` | `src/AmazonEcs/Models/Enums/XAmzTargetListTaskDefinitionFamilies.cs` |
| `ListTaskDefinitionFamiliesError` | `src/AmazonEcs/Errors/ListTaskDefinitionFamiliesError.cs` |

### PutAccountSettingDefault

- **Auth**: `options.Sigv4`
- **Signature**: `PutAccountSettingDefault(PutAccountSettingDefaultOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAccountSettingDefaultError>> PutAccountSettingDefaultAsResult(PutAccountSettingDefaultOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAccountSettingDefaultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccountSettingDefaultOperationRequest` | `src/AmazonEcs/Requests/Operations/PutAccountSettingDefaultOperationRequest.cs` |
| `XAmzTargetPutAccountSettingDefault` | `src/AmazonEcs/Models/Enums/XAmzTargetPutAccountSettingDefault.cs` |
| `PutAccountSettingDefaultError` | `src/AmazonEcs/Errors/PutAccountSettingDefaultError.cs` |

### PutClusterCapacityProviders

- **Auth**: `options.Sigv4`
- **Signature**: `PutClusterCapacityProviders(PutClusterCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutClusterCapacityProvidersError>> PutClusterCapacityProvidersAsResult(PutClusterCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutClusterCapacityProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutClusterCapacityProvidersOperationRequest` | `src/AmazonEcs/Requests/Operations/PutClusterCapacityProvidersOperationRequest.cs` |
| `XAmzTargetPutClusterCapacityProviders` | `src/AmazonEcs/Models/Enums/XAmzTargetPutClusterCapacityProviders.cs` |
| `PutClusterCapacityProvidersError` | `src/AmazonEcs/Errors/PutClusterCapacityProvidersError.cs` |

### SubmitAttachmentStateChanges

- **Auth**: `options.Sigv4`
- **Signature**: `SubmitAttachmentStateChanges(SubmitAttachmentStateChangesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SubmitAttachmentStateChangesError>> SubmitAttachmentStateChangesAsResult(SubmitAttachmentStateChangesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitAttachmentStateChangesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitAttachmentStateChangesOperationRequest` | `src/AmazonEcs/Requests/Operations/SubmitAttachmentStateChangesOperationRequest.cs` |
| `XAmzTargetSubmitAttachmentStateChanges` | `src/AmazonEcs/Models/Enums/XAmzTargetSubmitAttachmentStateChanges.cs` |
| `SubmitAttachmentStateChangesError` | `src/AmazonEcs/Errors/SubmitAttachmentStateChangesError.cs` |

### SubmitContainerStateChange

- **Auth**: `options.Sigv4`
- **Signature**: `SubmitContainerStateChange(SubmitContainerStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SubmitContainerStateChangeError>> SubmitContainerStateChangeAsResult(SubmitContainerStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitContainerStateChangeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitContainerStateChangeOperationRequest` | `src/AmazonEcs/Requests/Operations/SubmitContainerStateChangeOperationRequest.cs` |
| `XAmzTargetSubmitContainerStateChange` | `src/AmazonEcs/Models/Enums/XAmzTargetSubmitContainerStateChange.cs` |
| `SubmitContainerStateChangeError` | `src/AmazonEcs/Errors/SubmitContainerStateChangeError.cs` |

### SubmitTaskStateChange

- **Auth**: `options.Sigv4`
- **Signature**: `SubmitTaskStateChange(SubmitTaskStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SubmitTaskStateChangeError>> SubmitTaskStateChangeAsResult(SubmitTaskStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SubmitTaskStateChangeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitTaskStateChangeOperationRequest` | `src/AmazonEcs/Requests/Operations/SubmitTaskStateChangeOperationRequest.cs` |
| `XAmzTargetSubmitTaskStateChange` | `src/AmazonEcs/Models/Enums/XAmzTargetSubmitTaskStateChange.cs` |
| `SubmitTaskStateChangeError` | `src/AmazonEcs/Errors/SubmitTaskStateChangeError.cs` |

### TagResource2

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResource2Error>> TagResource2AsResult(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource2Request` | `src/AmazonEcs/Requests/Operations/TagResource2Request.cs` |
| `XAmzTargetTagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResource2Error` | `src/AmazonEcs/Errors/TagResource2Error.cs` |

### UntagResource2

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResource2Error>> UntagResource2AsResult(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource2Request` | `src/AmazonEcs/Requests/Operations/UntagResource2Request.cs` |
| `XAmzTargetUntagResource` | `src/AmazonEcs/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResource2Error` | `src/AmazonEcs/Errors/UntagResource2Error.cs` |

### UpdateClusterSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateClusterSettings(UpdateClusterSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateClusterSettingsError>> UpdateClusterSettingsAsResult(UpdateClusterSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateClusterSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateClusterSettingsOperationRequest` | `src/AmazonEcs/Requests/Operations/UpdateClusterSettingsOperationRequest.cs` |
| `XAmzTargetUpdateClusterSettings` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateClusterSettings.cs` |
| `UpdateClusterSettingsError` | `src/AmazonEcs/Errors/UpdateClusterSettingsError.cs` |

### UpdateContainerAgent

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContainerAgent(UpdateContainerAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateContainerAgentError>> UpdateContainerAgentAsResult(UpdateContainerAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContainerAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContainerAgentOperationRequest` | `src/AmazonEcs/Requests/Operations/UpdateContainerAgentOperationRequest.cs` |
| `XAmzTargetUpdateContainerAgent` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateContainerAgent.cs` |
| `UpdateContainerAgentError` | `src/AmazonEcs/Errors/UpdateContainerAgentError.cs` |

### UpdateContainerInstancesState

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateContainerInstancesState(UpdateContainerInstancesStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateContainerInstancesStateError>> UpdateContainerInstancesStateAsResult(UpdateContainerInstancesStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateContainerInstancesStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateContainerInstancesStateOperationRequest` | `src/AmazonEcs/Requests/Operations/UpdateContainerInstancesStateOperationRequest.cs` |
| `XAmzTargetUpdateContainerInstancesState` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateContainerInstancesState.cs` |
| `UpdateContainerInstancesStateError` | `src/AmazonEcs/Errors/UpdateContainerInstancesStateError.cs` |

### UpdateServicePrimaryTaskSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateServicePrimaryTaskSet(UpdateServicePrimaryTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateServicePrimaryTaskSetError>> UpdateServicePrimaryTaskSetAsResult(UpdateServicePrimaryTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateServicePrimaryTaskSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServicePrimaryTaskSetOperationRequest` | `src/AmazonEcs/Requests/Operations/UpdateServicePrimaryTaskSetOperationRequest.cs` |
| `XAmzTargetUpdateServicePrimaryTaskSet` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateServicePrimaryTaskSet.cs` |
| `UpdateServicePrimaryTaskSetError` | `src/AmazonEcs/Errors/UpdateServicePrimaryTaskSetError.cs` |

### UpdateTaskProtection

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTaskProtection(UpdateTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateTaskProtectionError>> UpdateTaskProtectionAsResult(UpdateTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateTaskProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTaskProtectionOperationRequest` | `src/AmazonEcs/Requests/Operations/UpdateTaskProtectionOperationRequest.cs` |
| `XAmzTargetUpdateTaskProtection` | `src/AmazonEcs/Models/Enums/XAmzTargetUpdateTaskProtection.cs` |
| `UpdateTaskProtectionError` | `src/AmazonEcs/Errors/UpdateTaskProtectionError.cs` |

