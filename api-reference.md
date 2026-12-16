# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEcsClient](src/AmazonEcs/AmazonEcsClient.cs)

## AccountSetting

> Source: [AccountSetting](src/AmazonEcs/Api/AccountSetting.cs)

<details>
<summary><code>Task DeleteAccountSetting(DeleteAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables an account setting for a specified user, role, or the root user for an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountSetting.DeleteAccountSetting(new DeleteAccountSettingOperationRequest
    {
        XAmzTarget = XAmzTarget.AmazonEc2ContainerServiceV20141113DeleteAccountSetting,
    });
}
catch (ApiException<DeleteAccountSettingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountSetting.DeleteAccountSettingAsResult(new DeleteAccountSettingOperationRequest
{
    XAmzTarget = XAmzTarget.AmazonEc2ContainerServiceV20141113DeleteAccountSetting,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountSettingOperationRequest](src/AmazonEcs/Requests/AccountSetting/DeleteAccountSettingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteAccountSettingError](src/AmazonEcs/Errors/DeleteAccountSettingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAccountSettingError&gt;&gt; DeleteAccountSettingAsResult(DeleteAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccountSettings(ListAccountSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the account settings for a specified principal.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountSetting.ListAccountSettings(new ListAccountSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetListAccountSettings.AmazonEc2ContainerServiceV20141113ListAccountSettings,
    });
}
catch (ApiException<ListAccountSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountSetting.ListAccountSettingsAsResult(new ListAccountSettingsOperationRequest
{
    XAmzTarget = XAmzTargetListAccountSettings.AmazonEc2ContainerServiceV20141113ListAccountSettings,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccountSettingsOperationRequest](src/AmazonEcs/Requests/AccountSetting/ListAccountSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListAccountSettingsError](src/AmazonEcs/Errors/ListAccountSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAccountSettingsError&gt;&gt; ListAccountSettingsAsResult(ListAccountSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAccountSetting(PutAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an account setting. Account settings are set on a per-Region basis. If you change the root user account setting, the default settings are reset for users and roles that do not have specified individual account settings. For more information, see Account Settings in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AccountSetting.PutAccountSetting(new PutAccountSettingOperationRequest
    {
        XAmzTarget = XAmzTargetPutAccountSetting.AmazonEc2ContainerServiceV20141113PutAccountSetting,
    });
}
catch (ApiException<PutAccountSettingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccountSetting.PutAccountSettingAsResult(new PutAccountSettingOperationRequest
{
    XAmzTarget = XAmzTargetPutAccountSetting.AmazonEc2ContainerServiceV20141113PutAccountSetting,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccountSettingOperationRequest](src/AmazonEcs/Requests/AccountSetting/PutAccountSettingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[PutAccountSettingError](src/AmazonEcs/Errors/PutAccountSettingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAccountSettingError&gt;&gt; PutAccountSettingAsResult(PutAccountSettingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AmazonEcsAmazonElasticContainerServiceEcsApi

> Source: [AmazonEcsAmazonElasticContainerServiceEcsApi](src/AmazonEcs/Api/AmazonEcsAmazonElasticContainerServiceEcsApi.cs)

<details>
<summary><code>Task CreateService(CreateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Runs and maintains your desired number of tasks from a specified task definition. If the number of tasks running in a service drops below the desiredCount, Amazon ECS runs another copy of the task in the specified cluster. To update an existing service, use UpdateService. On March 21, 2024, a change was made to resolve the task definition revision before authorization. When a task definition revision is not specified, authorization will occur using the latest revision of a task definition. Amazon Elastic Inference (EI) is no longer available to customers. In addition to maintaining the desired count of tasks in your service, you can optionally run your service behind one or more load balancers. The load balancers distribute traffic across the tasks that are associated with the service. For more information, see Service load balancing in the Amazon Elastic Container Service Developer Guide. You can attach Amazon EBS volumes to Amazon ECS tasks by configuring the volume when creating or updating a service. volumeConfigurations is only supported for REPLICA service and not DAEMON service. For more information, see Amazon EBS volumes in the Amazon Elastic Container Service Developer Gu

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonEcsAmazonElasticContainerServiceEcsApi.CreateService(new CreateServiceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi.AmazonEc2ContainerServiceV20141113CreateService,
    });
}
catch (ApiException<CreateServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonEcsAmazonElasticContainerServiceEcsApi.CreateServiceAsResult(
    new CreateServiceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceAmazonEcsAmazonElasticContainerServiceEcsApiApi.AmazonEc2ContainerServiceV20141113CreateService,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServiceOperationRequest](src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/CreateServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[CreateServiceError](src/AmazonEcs/Errors/CreateServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateServiceError&gt;&gt; CreateServiceAsResult(CreateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteService(DeleteServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified service within a cluster. You can delete a service if you have no running tasks in it and the desired task count is zero. If the service is actively maintaining tasks, you can't delete it, and you must update the service to a desired task count of zero. For more information, see UpdateService. When you delete a service, if there are still running tasks that require cleanup, the service status moves from ACTIVE to DRAINING, and the service is no longer visible in the console or in the ListServices API operation. After all tasks have transitioned to either STOPPING or STOPPED status, the service status moves from DRAINING to INACTIVE. Services in the DRAINING or INACTIVE status can still be viewed with the DescribeServices API operation. However, in the future, INACTIVE services may be cleaned up and purged from Amazon ECS record keeping, and DescribeServices calls on those services return a ServiceNotFoundException error. If you attempt to create a new service with the same name as an existing service in either ACTIVE or DRAINING status, you receive an error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonEcsAmazonElasticContainerServiceEcsApi.DeleteService(new DeleteServiceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteService.AmazonEc2ContainerServiceV20141113DeleteService,
    });
}
catch (ApiException<DeleteServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonEcsAmazonElasticContainerServiceEcsApi.DeleteServiceAsResult(
    new DeleteServiceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteService.AmazonEc2ContainerServiceV20141113DeleteService,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServiceOperationRequest](src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/DeleteServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteServiceError](src/AmazonEcs/Errors/DeleteServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteServiceError&gt;&gt; DeleteServiceAsResult(DeleteServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServices(DescribeServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the specified services running in your cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonEcsAmazonElasticContainerServiceEcsApi.DescribeServices(new DescribeServicesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeServices.AmazonEc2ContainerServiceV20141113DescribeServices,
    });
}
catch (ApiException<DescribeServicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonEcsAmazonElasticContainerServiceEcsApi.DescribeServicesAsResult(
    new DescribeServicesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeServices.AmazonEc2ContainerServiceV20141113DescribeServices,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServicesOperationRequest](src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/DescribeServicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeServicesError](src/AmazonEcs/Errors/DescribeServicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeServicesError&gt;&gt; DescribeServicesAsResult(DescribeServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListServices(ListServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of services. You can filter the results by cluster, launch type, and scheduling strategy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonEcsAmazonElasticContainerServiceEcsApi.ListServices(new ListServicesOperationRequest
    {
        XAmzTarget = XAmzTargetListServices.AmazonEc2ContainerServiceV20141113ListServices,
    });
}
catch (ApiException<ListServicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonEcsAmazonElasticContainerServiceEcsApi.ListServicesAsResult(
    new ListServicesOperationRequest
    {
        XAmzTarget = XAmzTargetListServices.AmazonEc2ContainerServiceV20141113ListServices,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServicesOperationRequest](src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/ListServicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListServicesError](src/AmazonEcs/Errors/ListServicesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListServicesError&gt;&gt; ListServicesAsResult(ListServicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateService(UpdateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a service. On March 21, 2024, a change was made to resolve the task definition revision before authorization. When a task definition revision is not specified, authorization will occur using the latest revision of a task definition. For services using the rolling update (ECS) you can update the desired count, deployment configuration, network configuration, load balancers, service registries, enable ECS managed tags option, propagate tags option, task placement constraints and strategies, and task definition. When you update any of these parameters, Amazon ECS starts new tasks with the new configuration. You can attach Amazon EBS volumes to Amazon ECS tasks by configuring the volume when starting or running a task, or when creating or updating a service. For more information, see Amazon EBS volumes in the Amazon Elastic Container Service Developer Guide. You can update your volume configurations and trigger a new deployment. volumeConfigurations is only supported for REPLICA service and not DAEMON service. If you leave volumeConfigurations null, it doesn't trigger a new deployment. For more information on volumes, see Amazon EBS volumes in the Amazon Elas

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonEcsAmazonElasticContainerServiceEcsApi.UpdateService(new UpdateServiceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateService.AmazonEc2ContainerServiceV20141113UpdateService,
    });
}
catch (ApiException<UpdateServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonEcsAmazonElasticContainerServiceEcsApi.UpdateServiceAsResult(
    new UpdateServiceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateService.AmazonEc2ContainerServiceV20141113UpdateService,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServiceOperationRequest](src/AmazonEcs/Requests/AmazonEcsAmazonElasticContainerServiceEcsApi/UpdateServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateServiceError](src/AmazonEcs/Errors/UpdateServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateServiceError&gt;&gt; UpdateServiceAsResult(UpdateServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AttributeApi

> Source: [AttributeApi](src/AmazonEcs/Api/AttributeApi.cs)

<details>
<summary><code>Task DeleteAttributes(DeleteAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or more custom attributes from an Amazon ECS resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AttributeApi.DeleteAttributes(new DeleteAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAttributes.AmazonEc2ContainerServiceV20141113DeleteAttributes,
    });
}
catch (ApiException<DeleteAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AttributeApi.DeleteAttributesAsResult(new DeleteAttributesOperationRequest
{
    XAmzTarget = XAmzTargetDeleteAttributes.AmazonEc2ContainerServiceV20141113DeleteAttributes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAttributesOperationRequest](src/AmazonEcs/Requests/AttributeApi/DeleteAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteAttributesError](src/AmazonEcs/Errors/DeleteAttributesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAttributesError&gt;&gt; DeleteAttributesAsResult(DeleteAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAttributes(ListAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the attributes for Amazon ECS resources within a specified target type and cluster. When you specify a target type and cluster, ListAttributes returns a list of attribute objects, one for each attribute on each resource. You can filter the list of results to a single attribute name to only return results that have that name. You can also filter the results by attribute name and value. You can do this, for example, to see which container instances in a cluster are running a Linux AMI (ecs.os-type=linux).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AttributeApi.ListAttributes(new ListAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceAttributeApi.AmazonEc2ContainerServiceV20141113ListAttributes,
    });
}
catch (ApiException<ListAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AttributeApi.ListAttributesAsResult(new ListAttributesOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceAttributeApi.AmazonEc2ContainerServiceV20141113ListAttributes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAttributesOperationRequest](src/AmazonEcs/Requests/AttributeApi/ListAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListAttributesError](src/AmazonEcs/Errors/ListAttributesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAttributesError&gt;&gt; ListAttributesAsResult(ListAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAttributes(PutAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create or update an attribute on an Amazon ECS resource. If the attribute doesn't exist, it's created. If the attribute exists, its value is replaced with the specified value. To delete an attribute, use DeleteAttributes. For more information, see Attributes in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AttributeApi.PutAttributes(new PutAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetPutAttributes.AmazonEc2ContainerServiceV20141113PutAttributes,
    });
}
catch (ApiException<PutAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AttributeApi.PutAttributesAsResult(new PutAttributesOperationRequest
{
    XAmzTarget = XAmzTargetPutAttributes.AmazonEc2ContainerServiceV20141113PutAttributes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAttributesOperationRequest](src/AmazonEcs/Requests/AttributeApi/PutAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[PutAttributesError](src/AmazonEcs/Errors/PutAttributesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAttributesError&gt;&gt; PutAttributesAsResult(PutAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CapacityProviders

> Source: [CapacityProviders](src/AmazonEcs/Api/CapacityProviders.cs)

<details>
<summary><code>Task CreateCapacityProvider(CreateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a capacity provider. Capacity providers are associated with a cluster and are used in capacity provider strategies to facilitate cluster auto scaling. You can create capacity providers for Amazon ECS Managed Instances and EC2 instances. Fargate has the predefined FARGATE and FARGATE_SPOT capacity providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityProviders.CreateCapacityProvider(new CreateCapacityProviderOperationRequest
    {
        XAmzTarget = XAmzTargetCreateCapacityProvider.AmazonEc2ContainerServiceV20141113CreateCapacityProvider,
    });
}
catch (ApiException<CreateCapacityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityProviders.CreateCapacityProviderAsResult(new CreateCapacityProviderOperationRequest
{
    XAmzTarget = XAmzTargetCreateCapacityProvider.AmazonEc2ContainerServiceV20141113CreateCapacityProvider,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCapacityProviderOperationRequest](src/AmazonEcs/Requests/CapacityProviders/CreateCapacityProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[CreateCapacityProviderError](src/AmazonEcs/Errors/CreateCapacityProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCapacityProviderError&gt;&gt; CreateCapacityProviderAsResult(CreateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCapacityProvider(DeleteCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified capacity provider. The FARGATE and FARGATE_SPOT capacity providers are reserved and can't be deleted. You can disassociate them from a cluster using either PutClusterCapacityProviders or by deleting the cluster. Prior to a capacity provider being deleted, the capacity provider must be removed from the capacity provider strategy from all services. The UpdateService API can be used to remove a capacity provider from a service's capacity provider strategy. When updating a service, the forceNewDeployment option can be used to ensure that any tasks using the Amazon EC2 instance capacity provided by the capacity provider are transitioned to use the capacity from the remaining capacity providers. Only capacity providers that aren't associated with a cluster can be deleted. To remove a capacity provider from a cluster, you can either use PutClusterCapacityProviders or delete the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityProviders.DeleteCapacityProvider(new DeleteCapacityProviderOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCapacityProvider.AmazonEc2ContainerServiceV20141113DeleteCapacityProvider,
    });
}
catch (ApiException<DeleteCapacityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityProviders.DeleteCapacityProviderAsResult(new DeleteCapacityProviderOperationRequest
{
    XAmzTarget = XAmzTargetDeleteCapacityProvider.AmazonEc2ContainerServiceV20141113DeleteCapacityProvider,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCapacityProviderOperationRequest](src/AmazonEcs/Requests/CapacityProviders/DeleteCapacityProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteCapacityProviderError](src/AmazonEcs/Errors/DeleteCapacityProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCapacityProviderError&gt;&gt; DeleteCapacityProviderAsResult(DeleteCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCapacityProviders(DescribeCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more of your capacity providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityProviders.DescribeCapacityProviders(new DescribeCapacityProvidersOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi.AmazonEc2ContainerServiceV20141113DescribeCapacityProviders,
    });
}
catch (ApiException<DescribeCapacityProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityProviders.DescribeCapacityProvidersAsResult(
    new DescribeCapacityProvidersOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceCapacityProvidersApi.AmazonEc2ContainerServiceV20141113DescribeCapacityProviders,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCapacityProvidersOperationRequest](src/AmazonEcs/Requests/CapacityProviders/DescribeCapacityProvidersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeCapacityProvidersError](src/AmazonEcs/Errors/DescribeCapacityProvidersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCapacityProvidersError&gt;&gt; DescribeCapacityProvidersAsResult(DescribeCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCapacityProvider(UpdateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters for a capacity provider. These changes only apply to new Amazon ECS Managed Instances, or EC2 instances, not existing ones.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CapacityProviders.UpdateCapacityProvider(new UpdateCapacityProviderOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCapacityProvider.AmazonEc2ContainerServiceV20141113UpdateCapacityProvider,
    });
}
catch (ApiException<UpdateCapacityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CapacityProviders.UpdateCapacityProviderAsResult(new UpdateCapacityProviderOperationRequest
{
    XAmzTarget = XAmzTargetUpdateCapacityProvider.AmazonEc2ContainerServiceV20141113UpdateCapacityProvider,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCapacityProviderOperationRequest](src/AmazonEcs/Requests/CapacityProviders/UpdateCapacityProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateCapacityProviderError](src/AmazonEcs/Errors/UpdateCapacityProviderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateCapacityProviderError&gt;&gt; UpdateCapacityProviderAsResult(UpdateCapacityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Clusters

> Source: [Clusters](src/AmazonEcs/Api/Clusters.cs)

<details>
<summary><code>Task CreateCluster(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon ECS cluster. By default, your account receives a default cluster when you launch your first container instance. However, you can create your own cluster with a unique name. When you call the CreateCluster API operation, Amazon ECS attempts to create the Amazon ECS service-linked role for your account. This is so that it can manage required resources in other Amazon Web Services services on your behalf. However, if the user that makes the call doesn't have permissions to create the service-linked role, it isn't created. For more information, see Using service-linked roles for Amazon ECS in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.CreateCluster(new CreateClusterOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceClustersApi.AmazonEc2ContainerServiceV20141113CreateCluster,
    });
}
catch (ApiException<CreateClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.CreateClusterAsResult(new CreateClusterOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceClustersApi.AmazonEc2ContainerServiceV20141113CreateCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateClusterOperationRequest](src/AmazonEcs/Requests/Clusters/CreateClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[CreateClusterError](src/AmazonEcs/Errors/CreateClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateClusterError&gt;&gt; CreateClusterAsResult(CreateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCluster(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified cluster. The cluster transitions to the INACTIVE state. Clusters with an INACTIVE status might remain discoverable in your account for a period of time. However, this behavior is subject to change in the future. We don't recommend that you rely on INACTIVE clusters persisting. You must deregister all container instances from this cluster before you may delete it. You can list the container instances in a cluster with ListContainerInstances and deregister them with DeregisterContainerInstance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.DeleteCluster(new DeleteClusterOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCluster.AmazonEc2ContainerServiceV20141113DeleteCluster,
    });
}
catch (ApiException<DeleteClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DeleteClusterAsResult(new DeleteClusterOperationRequest
{
    XAmzTarget = XAmzTargetDeleteCluster.AmazonEc2ContainerServiceV20141113DeleteCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteClusterOperationRequest](src/AmazonEcs/Requests/Clusters/DeleteClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteClusterError](src/AmazonEcs/Errors/DeleteClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteClusterError&gt;&gt; DeleteClusterAsResult(DeleteClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeClusters(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more of your clusters. For CLI examples, see describe-clusters.rst on GitHub.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.DescribeClusters(new DescribeClustersOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeClusters.AmazonEc2ContainerServiceV20141113DescribeClusters,
    });
}
catch (ApiException<DescribeClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.DescribeClustersAsResult(new DescribeClustersOperationRequest
{
    XAmzTarget = XAmzTargetDescribeClusters.AmazonEc2ContainerServiceV20141113DescribeClusters,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeClustersOperationRequest](src/AmazonEcs/Requests/Clusters/DescribeClustersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeClustersError](src/AmazonEcs/Errors/DescribeClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeClustersError&gt;&gt; DescribeClustersAsResult(DescribeClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListClusters(ListClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of existing clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.ListClusters(new ListClustersOperationRequest
    {
        XAmzTarget = XAmzTargetListClusters.AmazonEc2ContainerServiceV20141113ListClusters,
    });
}
catch (ApiException<ListClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListClustersAsResult(new ListClustersOperationRequest
{
    XAmzTarget = XAmzTargetListClusters.AmazonEc2ContainerServiceV20141113ListClusters,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListClustersOperationRequest](src/AmazonEcs/Requests/Clusters/ListClustersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListClustersError](src/AmazonEcs/Errors/ListClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListClustersError&gt;&gt; ListClustersAsResult(ListClustersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the tags for an Amazon ECS resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.ListTagsForResourceAsResult(new ListTagsForResourceOperationRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonEcs/Requests/Clusters/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonEcs/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the specified tags to a resource with the specified resourceArn. If existing tags on a resource aren't specified in the request parameters, they aren't changed. When a resource is deleted, the tags that are associated with that resource are deleted as well.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.TagResourceAsResult(new TagResourceOperationRequest
{
    XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonEcs/Requests/Clusters/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonEcs/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specified tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UntagResourceAsResult(new UntagResourceOperationRequest
{
    XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonEcs/Requests/Clusters/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonEcs/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCluster(UpdateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Clusters.UpdateCluster(new UpdateClusterOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCluster.AmazonEc2ContainerServiceV20141113UpdateCluster,
    });
}
catch (ApiException<UpdateClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Clusters.UpdateClusterAsResult(new UpdateClusterOperationRequest
{
    XAmzTarget = XAmzTargetUpdateCluster.AmazonEc2ContainerServiceV20141113UpdateCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterOperationRequest](src/AmazonEcs/Requests/Clusters/UpdateClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterError](src/AmazonEcs/Errors/UpdateClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateClusterError&gt;&gt; UpdateClusterAsResult(UpdateClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ContainerInstances

> Source: [ContainerInstances](src/AmazonEcs/Api/ContainerInstances.cs)

<details>
<summary><code>Task DeregisterContainerInstance(DeregisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters an Amazon ECS container instance from the specified cluster. This instance is no longer available to run tasks. If you intend to use the container instance for some other purpose after deregistration, we recommend that you stop all of the tasks running on the container instance before deregistration. That prevents any orphaned tasks from consuming resources. Deregistering a container instance removes the instance from a cluster, but it doesn't terminate the EC2 instance. If you are finished using the instance, be sure to terminate it in the Amazon EC2 console to stop billing. If you terminate a running container instance, Amazon ECS automatically deregisters the instance from your cluster (stopped container instances or instances with disconnected agents aren't automatically deregistered when terminated).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerInstances.DeregisterContainerInstance(new DeregisterContainerInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi.AmazonEc2ContainerServiceV20141113DeregisterContainerInstance,
    });
}
catch (ApiException<DeregisterContainerInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ContainerInstances.DeregisterContainerInstanceAsResult(
    new DeregisterContainerInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceContainerInstancesApi.AmazonEc2ContainerServiceV20141113DeregisterContainerInstance,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterContainerInstanceOperationRequest](src/AmazonEcs/Requests/ContainerInstances/DeregisterContainerInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeregisterContainerInstanceError](src/AmazonEcs/Errors/DeregisterContainerInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeregisterContainerInstanceError&gt;&gt; DeregisterContainerInstanceAsResult(DeregisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeContainerInstances(DescribeContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more container instances. Returns metadata about each container instance requested.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerInstances.DescribeContainerInstances(new DescribeContainerInstancesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeContainerInstances.AmazonEc2ContainerServiceV20141113DescribeContainerInstances,
    });
}
catch (ApiException<DescribeContainerInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ContainerInstances.DescribeContainerInstancesAsResult(
    new DescribeContainerInstancesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeContainerInstances.AmazonEc2ContainerServiceV20141113DescribeContainerInstances,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeContainerInstancesOperationRequest](src/AmazonEcs/Requests/ContainerInstances/DescribeContainerInstancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeContainerInstancesError](src/AmazonEcs/Errors/DescribeContainerInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeContainerInstancesError&gt;&gt; DescribeContainerInstancesAsResult(DescribeContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListContainerInstances(ListContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of container instances in a specified cluster. You can filter the results of a ListContainerInstances operation with cluster query language statements inside the filter parameter. For more information, see Cluster Query Language in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerInstances.ListContainerInstances(new ListContainerInstancesOperationRequest
    {
        XAmzTarget = XAmzTargetListContainerInstances.AmazonEc2ContainerServiceV20141113ListContainerInstances,
    });
}
catch (ApiException<ListContainerInstancesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ContainerInstances.ListContainerInstancesAsResult(new ListContainerInstancesOperationRequest
{
    XAmzTarget = XAmzTargetListContainerInstances.AmazonEc2ContainerServiceV20141113ListContainerInstances,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListContainerInstancesOperationRequest](src/AmazonEcs/Requests/ContainerInstances/ListContainerInstancesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListContainerInstancesError](src/AmazonEcs/Errors/ListContainerInstancesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListContainerInstancesError&gt;&gt; ListContainerInstancesAsResult(ListContainerInstancesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterContainerInstance(RegisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is only used by the Amazon ECS agent, and it is not intended for use outside of the agent. Registers an EC2 instance into the specified cluster. This instance becomes available to place containers on.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ContainerInstances.RegisterContainerInstance(new RegisterContainerInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterContainerInstance.AmazonEc2ContainerServiceV20141113RegisterContainerInstance,
    });
}
catch (ApiException<RegisterContainerInstanceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ContainerInstances.RegisterContainerInstanceAsResult(
    new RegisterContainerInstanceOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterContainerInstance.AmazonEc2ContainerServiceV20141113RegisterContainerInstance,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterContainerInstanceOperationRequest](src/AmazonEcs/Requests/ContainerInstances/RegisterContainerInstanceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[RegisterContainerInstanceError](src/AmazonEcs/Errors/RegisterContainerInstanceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RegisterContainerInstanceError&gt;&gt; RegisterContainerInstanceAsResult(RegisterContainerInstanceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Daemon

> Source: [Daemon](src/AmazonEcs/Api/Daemon.cs)

<details>
<summary><code>Task CreateDaemon(CreateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new daemon in the specified cluster and capacity providers. A daemon deploys cross-cutting software agents such as security monitoring, telemetry, and logging independently across your Amazon ECS infrastructure. Amazon ECS deploys exactly one daemon task on each container instance of the specified capacity providers. When a container instance registers with the cluster, Amazon ECS automatically starts daemon tasks. Amazon ECS starts a daemon task before scheduling other tasks. Daemons are essential for instance health - if a daemon task stops, Amazon ECS automatically drains and replaces that container instance. ECS Managed Daemons is only supported for Amazon ECS Managed Instances Capacity Providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Daemon.CreateDaemon(new CreateDaemonOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceDaemonApi.AmazonEc2ContainerServiceV20141113CreateDaemon,
    });
}
catch (ApiException<CreateDaemonError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Daemon.CreateDaemonAsResult(new CreateDaemonOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceDaemonApi.AmazonEc2ContainerServiceV20141113CreateDaemon,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDaemonOperationRequest](src/AmazonEcs/Requests/Daemon/CreateDaemonOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[CreateDaemonError](src/AmazonEcs/Errors/CreateDaemonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateDaemonError&gt;&gt; CreateDaemonAsResult(CreateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDaemon(DeleteDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified daemon. The daemon must be in an ACTIVE state to be deleted. Deleting a daemon stops all running daemon tasks on the associated container instances. Amazon ECS drains existing container instances and provisions new instances without the deleted daemon. Amazon ECS automatically launches replacement tasks for your Amazon ECS services. ECS Managed Daemons is only supported for Amazon ECS Managed Instances Capacity Providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Daemon.DeleteDaemon(new DeleteDaemonOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDaemon.AmazonEc2ContainerServiceV20141113DeleteDaemon,
    });
}
catch (ApiException<DeleteDaemonError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Daemon.DeleteDaemonAsResult(new DeleteDaemonOperationRequest
{
    XAmzTarget = XAmzTargetDeleteDaemon.AmazonEc2ContainerServiceV20141113DeleteDaemon,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDaemonOperationRequest](src/AmazonEcs/Requests/Daemon/DeleteDaemonOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteDaemonError](src/AmazonEcs/Errors/DeleteDaemonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDaemonError&gt;&gt; DeleteDaemonAsResult(DeleteDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDaemon(DescribeDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the specified daemon.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Daemon.DescribeDaemon(new DescribeDaemonOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDaemon.AmazonEc2ContainerServiceV20141113DescribeDaemon,
    });
}
catch (ApiException<DescribeDaemonError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Daemon.DescribeDaemonAsResult(new DescribeDaemonOperationRequest
{
    XAmzTarget = XAmzTargetDescribeDaemon.AmazonEc2ContainerServiceV20141113DescribeDaemon,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDaemonOperationRequest](src/AmazonEcs/Requests/Daemon/DescribeDaemonOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeDaemonError](src/AmazonEcs/Errors/DescribeDaemonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDaemonError&gt;&gt; DescribeDaemonAsResult(DescribeDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDaemons(ListDaemonsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of daemons. You can filter the results by cluster or capacity provider.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Daemon.ListDaemons(new ListDaemonsOperationRequest
    {
        XAmzTarget = XAmzTargetListDaemons.AmazonEc2ContainerServiceV20141113ListDaemons,
    });
}
catch (ApiException<ListDaemonsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Daemon.ListDaemonsAsResult(new ListDaemonsOperationRequest
{
    XAmzTarget = XAmzTargetListDaemons.AmazonEc2ContainerServiceV20141113ListDaemons,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDaemonsOperationRequest](src/AmazonEcs/Requests/Daemon/ListDaemonsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListDaemonsError](src/AmazonEcs/Errors/ListDaemonsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDaemonsError&gt;&gt; ListDaemonsAsResult(ListDaemonsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDaemon(UpdateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified daemon. When you update a daemon, a new deployment is triggered that progressively rolls out the changes to the container instances associated with the daemon's capacity providers. For more information, see Daemon deployments in the Amazon Elastic Container Service Developer Guide. Amazon ECS drains existing container instances and provisions new instances with the updated daemon. Amazon ECS automatically launches replacement tasks for your services. Updating a daemon triggers a rolling deployment that drains and replaces container instances. Plan updates during maintenance windows to minimize impact on running services. ECS Managed Daemons is only supported for Amazon ECS Managed Instances Capacity Providers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Daemon.UpdateDaemon(new UpdateDaemonOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDaemon.AmazonEc2ContainerServiceV20141113UpdateDaemon,
    });
}
catch (ApiException<UpdateDaemonError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Daemon.UpdateDaemonAsResult(new UpdateDaemonOperationRequest
{
    XAmzTarget = XAmzTargetUpdateDaemon.AmazonEc2ContainerServiceV20141113UpdateDaemon,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDaemonOperationRequest](src/AmazonEcs/Requests/Daemon/UpdateDaemonOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateDaemonError](src/AmazonEcs/Errors/UpdateDaemonError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateDaemonError&gt;&gt; UpdateDaemonAsResult(UpdateDaemonOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DaemonTaskDefinitionApi

> Source: [DaemonTaskDefinitionApi](src/AmazonEcs/Api/DaemonTaskDefinitionApi.cs)

<details>
<summary><code>Task DeleteDaemonTaskDefinition(DeleteDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified daemon task definition. After a daemon task definition is deleted, no new daemons can be created using this definition. Existing daemons that reference the deleted daemon task definition continue to run. A daemon task definition must be in an ACTIVE state to be deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DaemonTaskDefinitionApi.DeleteDaemonTaskDefinition(new DeleteDaemonTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi.AmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition,
    });
}
catch (ApiException<DeleteDaemonTaskDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DaemonTaskDefinitionApi.DeleteDaemonTaskDefinitionAsResult(
    new DeleteDaemonTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceDaemonTaskDefinitionApi.AmazonEc2ContainerServiceV20141113DeleteDaemonTaskDefinition,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDaemonTaskDefinitionOperationRequest](src/AmazonEcs/Requests/DaemonTaskDefinitionApi/DeleteDaemonTaskDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteDaemonTaskDefinitionError](src/AmazonEcs/Errors/DeleteDaemonTaskDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteDaemonTaskDefinitionError&gt;&gt; DeleteDaemonTaskDefinitionAsResult(DeleteDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDaemonTaskDefinition(DescribeDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a daemon task definition. You can specify a family and revision to find information about a specific daemon task definition, or you can simply specify the family to find the latest ACTIVE revision in that family.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DaemonTaskDefinitionApi.DescribeDaemonTaskDefinition(new DescribeDaemonTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDaemonTaskDefinition.AmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition,
    });
}
catch (ApiException<DescribeDaemonTaskDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DaemonTaskDefinitionApi.DescribeDaemonTaskDefinitionAsResult(
    new DescribeDaemonTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDaemonTaskDefinition.AmazonEc2ContainerServiceV20141113DescribeDaemonTaskDefinition,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDaemonTaskDefinitionOperationRequest](src/AmazonEcs/Requests/DaemonTaskDefinitionApi/DescribeDaemonTaskDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeDaemonTaskDefinitionError](src/AmazonEcs/Errors/DescribeDaemonTaskDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDaemonTaskDefinitionError&gt;&gt; DescribeDaemonTaskDefinitionAsResult(DescribeDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDaemonTaskDefinitions(ListDaemonTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of daemon task definitions that are registered to your account. You can filter the results by family name, status, or both to find daemon task definitions that match your criteria.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DaemonTaskDefinitionApi.ListDaemonTaskDefinitions(new ListDaemonTaskDefinitionsOperationRequest
    {
        XAmzTarget = XAmzTargetListDaemonTaskDefinitions.AmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions,
    });
}
catch (ApiException<ListDaemonTaskDefinitionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DaemonTaskDefinitionApi.ListDaemonTaskDefinitionsAsResult(
    new ListDaemonTaskDefinitionsOperationRequest
    {
        XAmzTarget = XAmzTargetListDaemonTaskDefinitions.AmazonEc2ContainerServiceV20141113ListDaemonTaskDefinitions,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDaemonTaskDefinitionsOperationRequest](src/AmazonEcs/Requests/DaemonTaskDefinitionApi/ListDaemonTaskDefinitionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListDaemonTaskDefinitionsError](src/AmazonEcs/Errors/ListDaemonTaskDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDaemonTaskDefinitionsError&gt;&gt; ListDaemonTaskDefinitionsAsResult(ListDaemonTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterDaemonTaskDefinition(RegisterDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a new daemon task definition from the supplied family and containerDefinitions. Optionally, you can add data volumes to your containers with the volumes parameter. For more information, see Daemon task definitions in the Amazon Elastic Container Service Developer Guide. A daemon task definition is a template that describes the containers that form a daemon. Daemons deploy cross-cutting software agents such as security monitoring, telemetry, and logging across your Amazon ECS infrastructure. Each time you call RegisterDaemonTaskDefinition, a new revision of the daemon task definition is created. You can't modify a revision after you register it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DaemonTaskDefinitionApi.RegisterDaemonTaskDefinition(new RegisterDaemonTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterDaemonTaskDefinition.AmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition,
    });
}
catch (ApiException<RegisterDaemonTaskDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DaemonTaskDefinitionApi.RegisterDaemonTaskDefinitionAsResult(
    new RegisterDaemonTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterDaemonTaskDefinition.AmazonEc2ContainerServiceV20141113RegisterDaemonTaskDefinition,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterDaemonTaskDefinitionOperationRequest](src/AmazonEcs/Requests/DaemonTaskDefinitionApi/RegisterDaemonTaskDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[RegisterDaemonTaskDefinitionError](src/AmazonEcs/Errors/RegisterDaemonTaskDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RegisterDaemonTaskDefinitionError&gt;&gt; RegisterDaemonTaskDefinitionAsResult(RegisterDaemonTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ExpressGatewayService

> Source: [ExpressGatewayService](src/AmazonEcs/Api/ExpressGatewayService.cs)

<details>
<summary><code>Task CreateExpressGatewayService(CreateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Express service that simplifies deploying containerized web applications on Amazon ECS with managed Amazon Web Services infrastructure. This operation provisions and configures Application Load Balancers, target groups, security groups, and auto-scaling policies automatically. Specify a primary container configuration with your application image and basic settings. Amazon ECS creates the necessary Amazon Web Services resources for traffic distribution, health monitoring, network access control, and capacity management. Provide an execution role for task operations and an infrastructure role for managing Amazon Web Services resources on your behalf.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExpressGatewayService.CreateExpressGatewayService(new CreateExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi.AmazonEc2ContainerServiceV20141113CreateExpressGatewayService,
    });
}
catch (ApiException<CreateExpressGatewayServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ExpressGatewayService.CreateExpressGatewayServiceAsResult(
    new CreateExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceExpressGatewayServiceApi.AmazonEc2ContainerServiceV20141113CreateExpressGatewayService,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateExpressGatewayServiceOperationRequest](src/AmazonEcs/Requests/ExpressGatewayService/CreateExpressGatewayServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[CreateExpressGatewayServiceError](src/AmazonEcs/Errors/CreateExpressGatewayServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateExpressGatewayServiceError&gt;&gt; CreateExpressGatewayServiceAsResult(CreateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteExpressGatewayService(DeleteExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Express service and removes all associated Amazon Web Services resources. This operation stops service tasks, removes the Application Load Balancer, target groups, security groups, auto-scaling policies, and other managed infrastructure components. The service enters a DRAINING state where existing tasks complete current requests without starting new tasks. After all tasks stop, the service and infrastructure are permanently removed. This operation cannot be reversed. Back up important data and verify the service is no longer needed before deletion.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExpressGatewayService.DeleteExpressGatewayService(new DeleteExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteExpressGatewayService.AmazonEc2ContainerServiceV20141113DeleteExpressGatewayService,
    });
}
catch (ApiException<DeleteExpressGatewayServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ExpressGatewayService.DeleteExpressGatewayServiceAsResult(
    new DeleteExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteExpressGatewayService.AmazonEc2ContainerServiceV20141113DeleteExpressGatewayService,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteExpressGatewayServiceOperationRequest](src/AmazonEcs/Requests/ExpressGatewayService/DeleteExpressGatewayServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteExpressGatewayServiceError](src/AmazonEcs/Errors/DeleteExpressGatewayServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteExpressGatewayServiceError&gt;&gt; DeleteExpressGatewayServiceAsResult(DeleteExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeExpressGatewayService(DescribeExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves detailed information about an Express service, including current status, configuration, managed infrastructure, and service revisions. Returns comprehensive service details, active service revisions, ingress paths with endpoints, and managed Amazon Web Services resource status including load balancers and auto-scaling policies. Use the include parameter to retrieve additional information such as resource tags.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExpressGatewayService.DescribeExpressGatewayService(new DescribeExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeExpressGatewayService.AmazonEc2ContainerServiceV20141113DescribeExpressGatewayService,
    });
}
catch (ApiException<DescribeExpressGatewayServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ExpressGatewayService.DescribeExpressGatewayServiceAsResult(
    new DescribeExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeExpressGatewayService.AmazonEc2ContainerServiceV20141113DescribeExpressGatewayService,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeExpressGatewayServiceOperationRequest](src/AmazonEcs/Requests/ExpressGatewayService/DescribeExpressGatewayServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeExpressGatewayServiceError](src/AmazonEcs/Errors/DescribeExpressGatewayServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeExpressGatewayServiceError&gt;&gt; DescribeExpressGatewayServiceAsResult(DescribeExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateExpressGatewayService(UpdateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing Express service configuration. Modifies container settings, resource allocation, auto-scaling configuration, and other service parameters without recreating the service. Amazon ECS creates a new service revision with updated configuration and performs a rolling deployment to replace existing tasks. The service remains available during updates, ensuring zero-downtime deployments. Some parameters like the infrastructure role cannot be modified after service creation and require creating a new service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExpressGatewayService.UpdateExpressGatewayService(new UpdateExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateExpressGatewayService.AmazonEc2ContainerServiceV20141113UpdateExpressGatewayService,
    });
}
catch (ApiException<UpdateExpressGatewayServiceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ExpressGatewayService.UpdateExpressGatewayServiceAsResult(
    new UpdateExpressGatewayServiceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateExpressGatewayService.AmazonEc2ContainerServiceV20141113UpdateExpressGatewayService,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateExpressGatewayServiceOperationRequest](src/AmazonEcs/Requests/ExpressGatewayService/UpdateExpressGatewayServiceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateExpressGatewayServiceError](src/AmazonEcs/Errors/UpdateExpressGatewayServiceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateExpressGatewayServiceError&gt;&gt; UpdateExpressGatewayServiceAsResult(UpdateExpressGatewayServiceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GatewayApi

> Source: [GatewayApi](src/AmazonEcs/Api/GatewayApi.cs)

<details>
<summary><code>Task AssociateGatewayWithCluster(AssociateGatewayWithClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a gateway with an Amazon ECS cluster. After a cluster is associated with a gateway, services in that cluster can use the gateway for ingress. No changes take effect until you update a service in the cluster to use the gateway. A single cluster can be associated with up to 5 gateways.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GatewayApi.AssociateGatewayWithCluster(new AssociateGatewayWithClusterOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceGatewayApi.AmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster,
    });
}
catch (ApiException<AssociateGatewayWithClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GatewayApi.AssociateGatewayWithClusterAsResult(new AssociateGatewayWithClusterOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceGatewayApi.AmazonEc2ContainerServiceV20141113AssociateGatewayWithCluster,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateGatewayWithClusterOperationRequest](src/AmazonEcs/Requests/GatewayApi/AssociateGatewayWithClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[AssociateGatewayWithClusterError](src/AmazonEcs/Errors/AssociateGatewayWithClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateGatewayWithClusterError&gt;&gt; AssociateGatewayWithClusterAsResult(AssociateGatewayWithClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateGateway(CreateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a gateway. A gateway defines and dynamically manages ingress paths for your Amazon ECS services, handling traffic routing and infrastructure across multiple services while optimizing infrastructure usage. CreateGateway is a synchronous operation and the gateway is returned with a status of ACTIVE. The load balancers and other infrastructure that a gateway manages aren't created until a service in an associated cluster begins using the gateway. To use this operation, you must have the iam:PassRole permission for the infrastructure role that you specify in infrastructureRoleArn.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GatewayApi.CreateGateway(new CreateGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetCreateGateway.AmazonEc2ContainerServiceV20141113CreateGateway,
    });
}
catch (ApiException<CreateGatewayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GatewayApi.CreateGatewayAsResult(new CreateGatewayOperationRequest
{
    XAmzTarget = XAmzTargetCreateGateway.AmazonEc2ContainerServiceV20141113CreateGateway,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGatewayOperationRequest](src/AmazonEcs/Requests/GatewayApi/CreateGatewayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[CreateGatewayError](src/AmazonEcs/Errors/CreateGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateGatewayError&gt;&gt; CreateGatewayAsResult(CreateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGateway(DeleteGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a gateway. Before you can delete a gateway, deletion protection must be disabled and the gateway must not have any cluster associations that are in the ACTIVE or DISASSOCIATING state. If associations exist, the operation fails; disassociate all clusters first. DeleteGateway is a synchronous operation. After you delete a gateway, subsequent requests for it return a GatewayNotFoundException.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GatewayApi.DeleteGateway(new DeleteGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteGateway.AmazonEc2ContainerServiceV20141113DeleteGateway,
    });
}
catch (ApiException<DeleteGatewayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GatewayApi.DeleteGatewayAsResult(new DeleteGatewayOperationRequest
{
    XAmzTarget = XAmzTargetDeleteGateway.AmazonEc2ContainerServiceV20141113DeleteGateway,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGatewayOperationRequest](src/AmazonEcs/Requests/GatewayApi/DeleteGatewayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteGatewayError](src/AmazonEcs/Errors/DeleteGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteGatewayError&gt;&gt; DeleteGatewayAsResult(DeleteGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGateway(DescribeGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a gateway, including its configuration, status, and the type-specific infrastructure settings that it uses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GatewayApi.DescribeGateway(new DescribeGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeGateway.AmazonEc2ContainerServiceV20141113DescribeGateway,
    });
}
catch (ApiException<DescribeGatewayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GatewayApi.DescribeGatewayAsResult(new DescribeGatewayOperationRequest
{
    XAmzTarget = XAmzTargetDescribeGateway.AmazonEc2ContainerServiceV20141113DescribeGateway,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGatewayOperationRequest](src/AmazonEcs/Requests/GatewayApi/DescribeGatewayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeGatewayError](src/AmazonEcs/Errors/DescribeGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeGatewayError&gt;&gt; DescribeGatewayAsResult(DescribeGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateGatewayFromCluster(DisassociateGatewayFromClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association between a gateway and an Amazon ECS cluster. The association remains in the DISASSOCIATING state until you remove all of the gateway routes for the cluster by updating the associated services. You can use ListGatewayRoutes with a cluster filter to determine which routes are preventing disassociation. No infrastructure changes are made until the affected services are updated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GatewayApi.DisassociateGatewayFromCluster(new DisassociateGatewayFromClusterOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateGatewayFromCluster.AmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster,
    });
}
catch (ApiException<DisassociateGatewayFromClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GatewayApi.DisassociateGatewayFromClusterAsResult(
    new DisassociateGatewayFromClusterOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateGatewayFromCluster.AmazonEc2ContainerServiceV20141113DisassociateGatewayFromCluster,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateGatewayFromClusterOperationRequest](src/AmazonEcs/Requests/GatewayApi/DisassociateGatewayFromClusterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DisassociateGatewayFromClusterError](src/AmazonEcs/Errors/DisassociateGatewayFromClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateGatewayFromClusterError&gt;&gt; DisassociateGatewayFromClusterAsResult(DisassociateGatewayFromClusterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGateways(ListGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of gateways in your account. You can filter the results by gateway name and status. The results are paginated. We recommend that you use pagination to ensure that the operation returns quickly and successfully.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GatewayApi.ListGateways(new ListGatewaysOperationRequest
    {
        XAmzTarget = XAmzTargetListGateways.AmazonEc2ContainerServiceV20141113ListGateways,
    });
}
catch (ApiException<ListGatewaysError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GatewayApi.ListGatewaysAsResult(new ListGatewaysOperationRequest
{
    XAmzTarget = XAmzTargetListGateways.AmazonEc2ContainerServiceV20141113ListGateways,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewaysOperationRequest](src/AmazonEcs/Requests/GatewayApi/ListGatewaysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListGatewaysError](src/AmazonEcs/Errors/ListGatewaysError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListGatewaysError&gt;&gt; ListGatewaysAsResult(ListGatewaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGateway(UpdateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the configuration of a gateway. You can change only the properties that can be applied without interrupting traffic, and the configuration variant that you provide must match the gateway's type. UpdateGateway is an asynchronous operation: the changes are applied to each load balancer the gateway manages, and the gateway reports a status of UPDATE_IN_PROGRESS until the update completes. If Amazon ECS can't update one or more resources, it makes a best effort to update the rest and the gateway status changes to UPDATE_FAILED. Use DescribeGateway to inspect the gateway's statusReason and failures list, which gives the ARN of each load balancer that was not updated and the operation, error code, and message for each failure. If you specify infrastructureRoleArn, you must have the iam:PassRole permission for that role.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GatewayApi.UpdateGateway(new UpdateGatewayOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateGateway.AmazonEc2ContainerServiceV20141113UpdateGateway,
    });
}
catch (ApiException<UpdateGatewayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GatewayApi.UpdateGatewayAsResult(new UpdateGatewayOperationRequest
{
    XAmzTarget = XAmzTargetUpdateGateway.AmazonEc2ContainerServiceV20141113UpdateGateway,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGatewayOperationRequest](src/AmazonEcs/Requests/GatewayApi/UpdateGatewayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateGatewayError](src/AmazonEcs/Errors/UpdateGatewayError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateGatewayError&gt;&gt; UpdateGatewayAsResult(UpdateGatewayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonEcs/Api/Operations.cs)

<details>
<summary><code>Task ContinueServiceDeployment(ContinueServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Continues or rolls back an Amazon ECS service deployment that is paused at a lifecycle hook. When a service deployment reaches a lifecycle stage that has a PAUSE hook configured, the deployment pauses and waits for an explicit action. Use this API to either continue the deployment to the next stage or roll back to the previous service revision. To find the hookId of the paused hook, call DescribeServiceDeployments and inspect the lifecycleHookDetails field. For more information, see Continuing Amazon ECS service deployments in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ContinueServiceDeployment(new ContinueServiceDeploymentOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceOperationsApi.AmazonEc2ContainerServiceV20141113ContinueServiceDeployment,
    });
}
catch (ApiException<ContinueServiceDeploymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ContinueServiceDeploymentAsResult(new ContinueServiceDeploymentOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceOperationsApi.AmazonEc2ContainerServiceV20141113ContinueServiceDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContinueServiceDeploymentOperationRequest](src/AmazonEcs/Requests/Operations/ContinueServiceDeploymentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ContinueServiceDeploymentError](src/AmazonEcs/Errors/ContinueServiceDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ContinueServiceDeploymentError&gt;&gt; ContinueServiceDeploymentAsResult(ContinueServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDaemonDeployments(DescribeDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more of your daemon deployments. A daemon deployment orchestrates the progressive rollout of daemon task updates across container instances managed by the daemon's capacity providers. Each deployment includes circuit breaker and alarm-based rollback capabilities.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDaemonDeployments(new DescribeDaemonDeploymentsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDaemonDeployments.AmazonEc2ContainerServiceV20141113DescribeDaemonDeployments,
    });
}
catch (ApiException<DescribeDaemonDeploymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDaemonDeploymentsAsResult(new DescribeDaemonDeploymentsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeDaemonDeployments.AmazonEc2ContainerServiceV20141113DescribeDaemonDeployments,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDaemonDeploymentsOperationRequest](src/AmazonEcs/Requests/Operations/DescribeDaemonDeploymentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeDaemonDeploymentsError](src/AmazonEcs/Errors/DescribeDaemonDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDaemonDeploymentsError&gt;&gt; DescribeDaemonDeploymentsAsResult(DescribeDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDaemonRevisions(DescribeDaemonRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more of your daemon revisions. A daemon revision is a snapshot of a daemon's configuration at the time a deployment was initiated. It captures the daemon task definition, container images, tag propagation, and execute command settings. Daemon revisions are immutable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDaemonRevisions(new DescribeDaemonRevisionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDaemonRevisions.AmazonEc2ContainerServiceV20141113DescribeDaemonRevisions,
    });
}
catch (ApiException<DescribeDaemonRevisionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeDaemonRevisionsAsResult(new DescribeDaemonRevisionsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeDaemonRevisions.AmazonEc2ContainerServiceV20141113DescribeDaemonRevisions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDaemonRevisionsOperationRequest](src/AmazonEcs/Requests/Operations/DescribeDaemonRevisionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeDaemonRevisionsError](src/AmazonEcs/Errors/DescribeDaemonRevisionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeDaemonRevisionsError&gt;&gt; DescribeDaemonRevisionsAsResult(DescribeDaemonRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGatewayResources(DescribeGatewayResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the infrastructure that a gateway has created and manages, so that you can follow the traffic path from top-level shared resources, such as load balancers, to the service-specific resources represented as gateway routes. Responses include only the Amazon Resource Names (ARNs) of gateway-managed infrastructure. For the current state of a resource, describe it with the corresponding Amazon Web Services service (Elastic Load Balancing, Amazon EC2, or Amazon Web Services Certificate Manager). The results are paginated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeGatewayResources(new DescribeGatewayResourcesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeGatewayResources.AmazonEc2ContainerServiceV20141113DescribeGatewayResources,
    });
}
catch (ApiException<DescribeGatewayResourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeGatewayResourcesAsResult(new DescribeGatewayResourcesOperationRequest
{
    XAmzTarget = XAmzTargetDescribeGatewayResources.AmazonEc2ContainerServiceV20141113DescribeGatewayResources,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGatewayResourcesOperationRequest](src/AmazonEcs/Requests/Operations/DescribeGatewayResourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeGatewayResourcesError](src/AmazonEcs/Errors/DescribeGatewayResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeGatewayResourcesError&gt;&gt; DescribeGatewayResourcesAsResult(DescribeGatewayResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGatewayRoute(DescribeGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a gateway route, including its status, the service it routes traffic to, and the service-specific infrastructure, such as target groups and listener rules, that the gateway manages for it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeGatewayRoute(new DescribeGatewayRouteOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeGatewayRoute.AmazonEc2ContainerServiceV20141113DescribeGatewayRoute,
    });
}
catch (ApiException<DescribeGatewayRouteError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeGatewayRouteAsResult(new DescribeGatewayRouteOperationRequest
{
    XAmzTarget = XAmzTargetDescribeGatewayRoute.AmazonEc2ContainerServiceV20141113DescribeGatewayRoute,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGatewayRouteOperationRequest](src/AmazonEcs/Requests/Operations/DescribeGatewayRouteOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeGatewayRouteError](src/AmazonEcs/Errors/DescribeGatewayRouteError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeGatewayRouteError&gt;&gt; DescribeGatewayRouteAsResult(DescribeGatewayRouteOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServiceRevisions(DescribeServiceRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more service revisions. A service revision is a version of the service that includes the values for the Amazon ECS resources (for example, task definition) and the environment resources (for example, load balancers, subnets, and security groups). For more information, see Amazon ECS service revisions. You can't describe a service revision that was created before October 25, 2024.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeServiceRevisions(new DescribeServiceRevisionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeServiceRevisions.AmazonEc2ContainerServiceV20141113DescribeServiceRevisions,
    });
}
catch (ApiException<DescribeServiceRevisionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeServiceRevisionsAsResult(new DescribeServiceRevisionsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeServiceRevisions.AmazonEc2ContainerServiceV20141113DescribeServiceRevisions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServiceRevisionsOperationRequest](src/AmazonEcs/Requests/Operations/DescribeServiceRevisionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeServiceRevisionsError](src/AmazonEcs/Errors/DescribeServiceRevisionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeServiceRevisionsError&gt;&gt; DescribeServiceRevisionsAsResult(DescribeServiceRevisionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DiscoverPollEndpoint(DiscoverPollEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is only used by the Amazon ECS agent, and it is not intended for use outside of the agent. Returns an endpoint for the Amazon ECS agent to poll for updates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DiscoverPollEndpoint(new DiscoverPollEndpointOperationRequest
    {
        XAmzTarget = XAmzTargetDiscoverPollEndpoint.AmazonEc2ContainerServiceV20141113DiscoverPollEndpoint,
    });
}
catch (ApiException<DiscoverPollEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DiscoverPollEndpointAsResult(new DiscoverPollEndpointOperationRequest
{
    XAmzTarget = XAmzTargetDiscoverPollEndpoint.AmazonEc2ContainerServiceV20141113DiscoverPollEndpoint,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DiscoverPollEndpointOperationRequest](src/AmazonEcs/Requests/Operations/DiscoverPollEndpointOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DiscoverPollEndpointError](src/AmazonEcs/Errors/DiscoverPollEndpointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DiscoverPollEndpointError&gt;&gt; DiscoverPollEndpointAsResult(DiscoverPollEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExecuteCommand(ExecuteCommandOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Runs a command remotely on a container within a task. If you use a condition key in your IAM policy to refine the conditions for the policy statement, for example limit the actions to a specific cluster, you receive an AccessDeniedException when there is a mismatch between the condition key value and the corresponding parameter value. For information about required permissions and considerations, see Using Amazon ECS Exec for debugging in the Amazon ECS Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ExecuteCommand(new ExecuteCommandOperationRequest
    {
        XAmzTarget = XAmzTargetExecuteCommand.AmazonEc2ContainerServiceV20141113ExecuteCommand,
    });
}
catch (ApiException<ExecuteCommandError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ExecuteCommandAsResult(new ExecuteCommandOperationRequest
{
    XAmzTarget = XAmzTargetExecuteCommand.AmazonEc2ContainerServiceV20141113ExecuteCommand,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteCommandOperationRequest](src/AmazonEcs/Requests/Operations/ExecuteCommandOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ExecuteCommandError](src/AmazonEcs/Errors/ExecuteCommandError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ExecuteCommandError&gt;&gt; ExecuteCommandAsResult(ExecuteCommandOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTaskProtection(GetTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the protection status of tasks in an Amazon ECS service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetTaskProtection(new GetTaskProtectionOperationRequest
    {
        XAmzTarget = XAmzTargetGetTaskProtection.AmazonEc2ContainerServiceV20141113GetTaskProtection,
    });
}
catch (ApiException<GetTaskProtectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetTaskProtectionAsResult(new GetTaskProtectionOperationRequest
{
    XAmzTarget = XAmzTargetGetTaskProtection.AmazonEc2ContainerServiceV20141113GetTaskProtection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTaskProtectionOperationRequest](src/AmazonEcs/Requests/Operations/GetTaskProtectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[GetTaskProtectionError](src/AmazonEcs/Errors/GetTaskProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetTaskProtectionError&gt;&gt; GetTaskProtectionAsResult(GetTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDaemonDeployments(ListDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of daemon deployments for a specified daemon. You can filter the results by status or creation time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListDaemonDeployments(new ListDaemonDeploymentsOperationRequest
    {
        XAmzTarget = XAmzTargetListDaemonDeployments.AmazonEc2ContainerServiceV20141113ListDaemonDeployments,
    });
}
catch (ApiException<ListDaemonDeploymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListDaemonDeploymentsAsResult(new ListDaemonDeploymentsOperationRequest
{
    XAmzTarget = XAmzTargetListDaemonDeployments.AmazonEc2ContainerServiceV20141113ListDaemonDeployments,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDaemonDeploymentsOperationRequest](src/AmazonEcs/Requests/Operations/ListDaemonDeploymentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListDaemonDeploymentsError](src/AmazonEcs/Errors/ListDaemonDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDaemonDeploymentsError&gt;&gt; ListDaemonDeploymentsAsResult(ListDaemonDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGatewayClusterAssociations(ListGatewayClusterAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the associations between gateways and clusters. You can filter the results by gateway, cluster, and status. The results are paginated. We recommend that you use pagination to ensure that the operation returns quickly and successfully.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListGatewayClusterAssociations(new ListGatewayClusterAssociationsOperationRequest
    {
        XAmzTarget = XAmzTargetListGatewayClusterAssociations.AmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations,
    });
}
catch (ApiException<ListGatewayClusterAssociationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListGatewayClusterAssociationsAsResult(
    new ListGatewayClusterAssociationsOperationRequest
    {
        XAmzTarget = XAmzTargetListGatewayClusterAssociations.AmazonEc2ContainerServiceV20141113ListGatewayClusterAssociations,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewayClusterAssociationsOperationRequest](src/AmazonEcs/Requests/Operations/ListGatewayClusterAssociationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListGatewayClusterAssociationsError](src/AmazonEcs/Errors/ListGatewayClusterAssociationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListGatewayClusterAssociationsError&gt;&gt; ListGatewayClusterAssociationsAsResult(ListGatewayClusterAssociationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGatewayRoutes(ListGatewayRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of gateway routes. A gateway route represents the association between a service and a gateway and the service-specific infrastructure the gateway manages for it. You can filter the results by gateway, cluster, service, container port name, and status. The results are paginated. We recommend that you use pagination to ensure that the operation returns quickly and successfully.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListGatewayRoutes(new ListGatewayRoutesOperationRequest
    {
        XAmzTarget = XAmzTargetListGatewayRoutes.AmazonEc2ContainerServiceV20141113ListGatewayRoutes,
    });
}
catch (ApiException<ListGatewayRoutesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListGatewayRoutesAsResult(new ListGatewayRoutesOperationRequest
{
    XAmzTarget = XAmzTargetListGatewayRoutes.AmazonEc2ContainerServiceV20141113ListGatewayRoutes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGatewayRoutesOperationRequest](src/AmazonEcs/Requests/Operations/ListGatewayRoutesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListGatewayRoutesError](src/AmazonEcs/Errors/ListGatewayRoutesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListGatewayRoutesError&gt;&gt; ListGatewayRoutesAsResult(ListGatewayRoutesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListServicesByNamespace(ListServicesByNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists all of the services that are associated with a Cloud Map namespace. This list might include services in different clusters. In contrast, ListServices can only list services in one cluster at a time. If you need to filter the list of services in a single cluster by various parameters, use ListServices. For more information, see Service Connect in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListServicesByNamespace(new ListServicesByNamespaceOperationRequest
    {
        XAmzTarget = XAmzTargetListServicesByNamespace.AmazonEc2ContainerServiceV20141113ListServicesByNamespace,
    });
}
catch (ApiException<ListServicesByNamespaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListServicesByNamespaceAsResult(new ListServicesByNamespaceOperationRequest
{
    XAmzTarget = XAmzTargetListServicesByNamespace.AmazonEc2ContainerServiceV20141113ListServicesByNamespace,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServicesByNamespaceOperationRequest](src/AmazonEcs/Requests/Operations/ListServicesByNamespaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListServicesByNamespaceError](src/AmazonEcs/Errors/ListServicesByNamespaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListServicesByNamespaceError&gt;&gt; ListServicesByNamespaceAsResult(ListServicesByNamespaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the tags for an Amazon ECS resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource2(new ListTagsForResource2Request
    {
        XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTagsForResource2AsResult(new ListTagsForResource2Request
{
    XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource2Request](src/AmazonEcs/Requests/Operations/ListTagsForResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource2Error](src/AmazonEcs/Errors/ListTagsForResource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResource2Error&gt;&gt; ListTagsForResource2AsResult(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTaskDefinitionFamilies(ListTaskDefinitionFamiliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of task definition families that are registered to your account. This list includes task definition families that no longer have any ACTIVE task definition revisions. You can filter out task definition families that don't contain any ACTIVE task definition revisions by setting the status parameter to ACTIVE. You can also filter the results with the familyPrefix parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTaskDefinitionFamilies(new ListTaskDefinitionFamiliesOperationRequest
    {
        XAmzTarget = XAmzTargetListTaskDefinitionFamilies.AmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies,
    });
}
catch (ApiException<ListTaskDefinitionFamiliesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListTaskDefinitionFamiliesAsResult(new ListTaskDefinitionFamiliesOperationRequest
{
    XAmzTarget = XAmzTargetListTaskDefinitionFamilies.AmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTaskDefinitionFamiliesOperationRequest](src/AmazonEcs/Requests/Operations/ListTaskDefinitionFamiliesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTaskDefinitionFamiliesError](src/AmazonEcs/Errors/ListTaskDefinitionFamiliesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTaskDefinitionFamiliesError&gt;&gt; ListTaskDefinitionFamiliesAsResult(ListTaskDefinitionFamiliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAccountSettingDefault(PutAccountSettingDefaultOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an account setting for all users on an account for whom no individual account setting has been specified. Account settings are set on a per-Region basis.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutAccountSettingDefault(new PutAccountSettingDefaultOperationRequest
    {
        XAmzTarget = XAmzTargetPutAccountSettingDefault.AmazonEc2ContainerServiceV20141113PutAccountSettingDefault,
    });
}
catch (ApiException<PutAccountSettingDefaultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutAccountSettingDefaultAsResult(new PutAccountSettingDefaultOperationRequest
{
    XAmzTarget = XAmzTargetPutAccountSettingDefault.AmazonEc2ContainerServiceV20141113PutAccountSettingDefault,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccountSettingDefaultOperationRequest](src/AmazonEcs/Requests/Operations/PutAccountSettingDefaultOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[PutAccountSettingDefaultError](src/AmazonEcs/Errors/PutAccountSettingDefaultError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAccountSettingDefaultError&gt;&gt; PutAccountSettingDefaultAsResult(PutAccountSettingDefaultOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutClusterCapacityProviders(PutClusterCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the available capacity providers and the default capacity provider strategy for a cluster. You must specify both the available capacity providers and a default capacity provider strategy for the cluster. If the specified cluster has existing capacity providers associated with it, you must specify all existing capacity providers in addition to any new ones you want to add. Any existing capacity providers that are associated with a cluster that are omitted from a PutClusterCapacityProviders API call will be disassociated with the cluster. You can only disassociate an existing capacity provider from a cluster if it's not being used by any existing tasks. When creating a service or running a task on a cluster, if no capacity provider or launch type is specified, then the cluster's default capacity provider strategy is used. We recommend that you define a default capacity provider strategy for your cluster. However, you must specify an empty array ([]) to bypass defining a default strategy. Amazon ECS Managed Instances doesn't support this, because when you create a capacity provider with Amazon ECS Managed Instances, it becomes available only within the specified cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutClusterCapacityProviders(new PutClusterCapacityProvidersOperationRequest
    {
        XAmzTarget = XAmzTargetPutClusterCapacityProviders.AmazonEc2ContainerServiceV20141113PutClusterCapacityProviders,
    });
}
catch (ApiException<PutClusterCapacityProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutClusterCapacityProvidersAsResult(new PutClusterCapacityProvidersOperationRequest
{
    XAmzTarget = XAmzTargetPutClusterCapacityProviders.AmazonEc2ContainerServiceV20141113PutClusterCapacityProviders,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutClusterCapacityProvidersOperationRequest](src/AmazonEcs/Requests/Operations/PutClusterCapacityProvidersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[PutClusterCapacityProvidersError](src/AmazonEcs/Errors/PutClusterCapacityProvidersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutClusterCapacityProvidersError&gt;&gt; PutClusterCapacityProvidersAsResult(PutClusterCapacityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SubmitAttachmentStateChanges(SubmitAttachmentStateChangesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is only used by the Amazon ECS agent, and it is not intended for use outside of the agent. Sent to acknowledge that an attachment changed states.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SubmitAttachmentStateChanges(new SubmitAttachmentStateChangesOperationRequest
    {
        XAmzTarget = XAmzTargetSubmitAttachmentStateChanges.AmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges,
    });
}
catch (ApiException<SubmitAttachmentStateChangesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SubmitAttachmentStateChangesAsResult(
    new SubmitAttachmentStateChangesOperationRequest
    {
        XAmzTarget = XAmzTargetSubmitAttachmentStateChanges.AmazonEc2ContainerServiceV20141113SubmitAttachmentStateChanges,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitAttachmentStateChangesOperationRequest](src/AmazonEcs/Requests/Operations/SubmitAttachmentStateChangesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[SubmitAttachmentStateChangesError](src/AmazonEcs/Errors/SubmitAttachmentStateChangesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SubmitAttachmentStateChangesError&gt;&gt; SubmitAttachmentStateChangesAsResult(SubmitAttachmentStateChangesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SubmitContainerStateChange(SubmitContainerStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is only used by the Amazon ECS agent, and it is not intended for use outside of the agent. Sent to acknowledge that a container changed states.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SubmitContainerStateChange(new SubmitContainerStateChangeOperationRequest
    {
        XAmzTarget = XAmzTargetSubmitContainerStateChange.AmazonEc2ContainerServiceV20141113SubmitContainerStateChange,
    });
}
catch (ApiException<SubmitContainerStateChangeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SubmitContainerStateChangeAsResult(new SubmitContainerStateChangeOperationRequest
{
    XAmzTarget = XAmzTargetSubmitContainerStateChange.AmazonEc2ContainerServiceV20141113SubmitContainerStateChange,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitContainerStateChangeOperationRequest](src/AmazonEcs/Requests/Operations/SubmitContainerStateChangeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[SubmitContainerStateChangeError](src/AmazonEcs/Errors/SubmitContainerStateChangeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SubmitContainerStateChangeError&gt;&gt; SubmitContainerStateChangeAsResult(SubmitContainerStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SubmitTaskStateChange(SubmitTaskStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is only used by the Amazon ECS agent, and it is not intended for use outside of the agent. Sent to acknowledge that a task changed states.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SubmitTaskStateChange(new SubmitTaskStateChangeOperationRequest
    {
        XAmzTarget = XAmzTargetSubmitTaskStateChange.AmazonEc2ContainerServiceV20141113SubmitTaskStateChange,
    });
}
catch (ApiException<SubmitTaskStateChangeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SubmitTaskStateChangeAsResult(new SubmitTaskStateChangeOperationRequest
{
    XAmzTarget = XAmzTargetSubmitTaskStateChange.AmazonEc2ContainerServiceV20141113SubmitTaskStateChange,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubmitTaskStateChangeOperationRequest](src/AmazonEcs/Requests/Operations/SubmitTaskStateChangeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[SubmitTaskStateChangeError](src/AmazonEcs/Errors/SubmitTaskStateChangeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, SubmitTaskStateChangeError&gt;&gt; SubmitTaskStateChangeAsResult(SubmitTaskStateChangeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the specified tags to a resource with the specified resourceArn. If existing tags on a resource aren't specified in the request parameters, they aren't changed. When a resource is deleted, the tags that are associated with that resource are deleted as well.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource2(new TagResource2Request
    {
        XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
    });
}
catch (ApiException<TagResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TagResource2AsResult(new TagResource2Request
{
    XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource2Request](src/AmazonEcs/Requests/Operations/TagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[TagResource2Error](src/AmazonEcs/Errors/TagResource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResource2Error&gt;&gt; TagResource2AsResult(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specified tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource2(new UntagResource2Request
    {
        XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
    });
}
catch (ApiException<UntagResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UntagResource2AsResult(new UntagResource2Request
{
    XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource2Request](src/AmazonEcs/Requests/Operations/UntagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UntagResource2Error](src/AmazonEcs/Errors/UntagResource2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResource2Error&gt;&gt; UntagResource2AsResult(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateClusterSettings(UpdateClusterSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the settings to use for a cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateClusterSettings(new UpdateClusterSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateClusterSettings.AmazonEc2ContainerServiceV20141113UpdateClusterSettings,
    });
}
catch (ApiException<UpdateClusterSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateClusterSettingsAsResult(new UpdateClusterSettingsOperationRequest
{
    XAmzTarget = XAmzTargetUpdateClusterSettings.AmazonEc2ContainerServiceV20141113UpdateClusterSettings,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateClusterSettingsOperationRequest](src/AmazonEcs/Requests/Operations/UpdateClusterSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateClusterSettingsError](src/AmazonEcs/Errors/UpdateClusterSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateClusterSettingsError&gt;&gt; UpdateClusterSettingsAsResult(UpdateClusterSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContainerAgent(UpdateContainerAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the Amazon ECS container agent on a specified container instance. Updating the Amazon ECS container agent doesn't interrupt running tasks or services on the container instance. The process for updating the agent differs depending on whether your container instance was launched with the Amazon ECS-optimized AMI or another operating system. The UpdateContainerAgent API isn't supported for container instances using the Amazon ECS-optimized Amazon Linux 2 (arm64) AMI. To update the container agent, you can update the ecs-init package. This updates the agent. For more information, see Updating the Amazon ECS container agent in the Amazon Elastic Container Service Developer Guide. Agent updates with the UpdateContainerAgent API operation do not apply to Windows container instances. We recommend that you launch new container instances to update the agent version in your Windows clusters. The UpdateContainerAgent API requires an Amazon ECS-optimized AMI or Amazon Linux AMI with the ecs-init service installed and running. For help updating the Amazon ECS container agent on other operating systems, see Manually updating the Amazon ECS container agent in the Amazon Elastic Container S

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateContainerAgent(new UpdateContainerAgentOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateContainerAgent.AmazonEc2ContainerServiceV20141113UpdateContainerAgent,
    });
}
catch (ApiException<UpdateContainerAgentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateContainerAgentAsResult(new UpdateContainerAgentOperationRequest
{
    XAmzTarget = XAmzTargetUpdateContainerAgent.AmazonEc2ContainerServiceV20141113UpdateContainerAgent,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContainerAgentOperationRequest](src/AmazonEcs/Requests/Operations/UpdateContainerAgentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateContainerAgentError](src/AmazonEcs/Errors/UpdateContainerAgentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateContainerAgentError&gt;&gt; UpdateContainerAgentAsResult(UpdateContainerAgentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateContainerInstancesState(UpdateContainerInstancesStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the status of an Amazon ECS container instance. Once a container instance has reached an ACTIVE state, you can change the status of a container instance to DRAINING to manually remove an instance from a cluster, for example to perform system updates, update the Docker daemon, or scale down the cluster size. A container instance can't be changed to DRAINING until it has reached an ACTIVE status. If the instance is in any other status, an error will be received. When you set a container instance to DRAINING, Amazon ECS prevents new tasks from being scheduled for placement on the container instance and replacement service tasks are started on other container instances in the cluster if the resources are available. Service tasks on the container instance that are in the PENDING state are stopped immediately. Service tasks on the container instance that are in the RUNNING state are stopped and replaced according to the service's deployment configuration parameters, minimumHealthyPercent and maximumPercent. You can change the deployment configuration of your service using UpdateService. If minimumHealthyPercent is below 100%, the scheduler can ignore desiredCount temporarily dur

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateContainerInstancesState(new UpdateContainerInstancesStateOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateContainerInstancesState.AmazonEc2ContainerServiceV20141113UpdateContainerInstancesState,
    });
}
catch (ApiException<UpdateContainerInstancesStateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateContainerInstancesStateAsResult(
    new UpdateContainerInstancesStateOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateContainerInstancesState.AmazonEc2ContainerServiceV20141113UpdateContainerInstancesState,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContainerInstancesStateOperationRequest](src/AmazonEcs/Requests/Operations/UpdateContainerInstancesStateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateContainerInstancesStateError](src/AmazonEcs/Errors/UpdateContainerInstancesStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateContainerInstancesStateError&gt;&gt; UpdateContainerInstancesStateAsResult(UpdateContainerInstancesStateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateServicePrimaryTaskSet(UpdateServicePrimaryTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies which task set in a service is the primary task set. Any parameters that are updated on the primary task set in a service will transition to the service. This is used when a service uses the EXTERNAL deployment controller type. For more information, see Amazon ECS Deployment Types in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateServicePrimaryTaskSet(new UpdateServicePrimaryTaskSetOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateServicePrimaryTaskSet.AmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet,
    });
}
catch (ApiException<UpdateServicePrimaryTaskSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateServicePrimaryTaskSetAsResult(new UpdateServicePrimaryTaskSetOperationRequest
{
    XAmzTarget = XAmzTargetUpdateServicePrimaryTaskSet.AmazonEc2ContainerServiceV20141113UpdateServicePrimaryTaskSet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServicePrimaryTaskSetOperationRequest](src/AmazonEcs/Requests/Operations/UpdateServicePrimaryTaskSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateServicePrimaryTaskSetError](src/AmazonEcs/Errors/UpdateServicePrimaryTaskSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateServicePrimaryTaskSetError&gt;&gt; UpdateServicePrimaryTaskSetAsResult(UpdateServicePrimaryTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTaskProtection(UpdateTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the protection status of a task. You can set protectionEnabled to true to protect your task from termination during scale-in events from Service Autoscaling or deployments. Task-protection, by default, expires after 2 hours at which point Amazon ECS clears the protectionEnabled property making the task eligible for termination by a subsequent scale-in event. You can specify a custom expiration period for task protection from 1 minute to up to 2,880 minutes (48 hours). To specify the custom expiration period, set the expiresInMinutes property. The expiresInMinutes property is always reset when you invoke this operation for a task that already has protectionEnabled set to true. You can keep extending the protection expiration period of a task by invoking this operation repeatedly. To learn more about Amazon ECS task protection, see Task scale-in protection in the Amazon Elastic Container Service Developer Guide . This operation is only supported for tasks belonging to an Amazon ECS service. Invoking this operation for a standalone task will result in an TASK_NOT_VALID failure. For more information, see API failure reasons. If you prefer to set task protection from within the

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateTaskProtection(new UpdateTaskProtectionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTaskProtection.AmazonEc2ContainerServiceV20141113UpdateTaskProtection,
    });
}
catch (ApiException<UpdateTaskProtectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateTaskProtectionAsResult(new UpdateTaskProtectionOperationRequest
{
    XAmzTarget = XAmzTargetUpdateTaskProtection.AmazonEc2ContainerServiceV20141113UpdateTaskProtection,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskProtectionOperationRequest](src/AmazonEcs/Requests/Operations/UpdateTaskProtectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskProtectionError](src/AmazonEcs/Errors/UpdateTaskProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateTaskProtectionError&gt;&gt; UpdateTaskProtectionAsResult(UpdateTaskProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServiceDeploymentApi

> Source: [ServiceDeploymentApi](src/AmazonEcs/Api/ServiceDeploymentApi.cs)

<details>
<summary><code>Task DescribeServiceDeployments(DescribeServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes one or more of your service deployments. A service deployment happens when you release a software update for the service. For more information, see View service history using Amazon ECS service deployments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceDeploymentApi.DescribeServiceDeployments(new DescribeServiceDeploymentsOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi.AmazonEc2ContainerServiceV20141113DescribeServiceDeployments,
    });
}
catch (ApiException<DescribeServiceDeploymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceDeploymentApi.DescribeServiceDeploymentsAsResult(
    new DescribeServiceDeploymentsOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceServiceDeploymentApi.AmazonEc2ContainerServiceV20141113DescribeServiceDeployments,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServiceDeploymentsOperationRequest](src/AmazonEcs/Requests/ServiceDeploymentApi/DescribeServiceDeploymentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeServiceDeploymentsError](src/AmazonEcs/Errors/DescribeServiceDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeServiceDeploymentsError&gt;&gt; DescribeServiceDeploymentsAsResult(DescribeServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListServiceDeployments(ListServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists all the service deployments that meet the specified filter criteria. A service deployment happens when you release a software update for the service. You route traffic from the running service revisions to the new service revison and control the number of running tasks. This API returns the values that you use for the request parameters in DescribeServiceRevisions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceDeploymentApi.ListServiceDeployments(new ListServiceDeploymentsOperationRequest
    {
        XAmzTarget = XAmzTargetListServiceDeployments.AmazonEc2ContainerServiceV20141113ListServiceDeployments,
    });
}
catch (ApiException<ListServiceDeploymentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceDeploymentApi.ListServiceDeploymentsAsResult(new ListServiceDeploymentsOperationRequest
{
    XAmzTarget = XAmzTargetListServiceDeployments.AmazonEc2ContainerServiceV20141113ListServiceDeployments,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListServiceDeploymentsOperationRequest](src/AmazonEcs/Requests/ServiceDeploymentApi/ListServiceDeploymentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListServiceDeploymentsError](src/AmazonEcs/Errors/ListServiceDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListServiceDeploymentsError&gt;&gt; ListServiceDeploymentsAsResult(ListServiceDeploymentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopServiceDeployment(StopServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an ongoing service deployment. The following stop types are avaiable: ROLLBACK - This option rolls back the service deployment to the previous service revision. You can use this option even if you didn't configure the service deployment for the rollback option. For more information, see Stopping Amazon ECS service deployments in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServiceDeploymentApi.StopServiceDeployment(new StopServiceDeploymentOperationRequest
    {
        XAmzTarget = XAmzTargetStopServiceDeployment.AmazonEc2ContainerServiceV20141113StopServiceDeployment,
    });
}
catch (ApiException<StopServiceDeploymentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServiceDeploymentApi.StopServiceDeploymentAsResult(new StopServiceDeploymentOperationRequest
{
    XAmzTarget = XAmzTargetStopServiceDeployment.AmazonEc2ContainerServiceV20141113StopServiceDeployment,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopServiceDeploymentOperationRequest](src/AmazonEcs/Requests/ServiceDeploymentApi/StopServiceDeploymentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[StopServiceDeploymentError](src/AmazonEcs/Errors/StopServiceDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopServiceDeploymentError&gt;&gt; StopServiceDeploymentAsResult(StopServiceDeploymentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TaskDefinitions

> Source: [TaskDefinitions](src/AmazonEcs/Api/TaskDefinitions.cs)

<details>
<summary><code>Task DeleteTaskDefinitions(DeleteTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes one or more task definitions. You must deregister a task definition revision before you delete it. For more information, see DeregisterTaskDefinition. When you delete a task definition revision, it is immediately transitions from the INACTIVE to DELETE_IN_PROGRESS. Existing tasks and services that reference a DELETE_IN_PROGRESS task definition revision continue to run without disruption. Existing services that reference a DELETE_IN_PROGRESS task definition revision can still scale up or down by modifying the service's desired count. You can't use a DELETE_IN_PROGRESS task definition revision to run new tasks or create new services. You also can't update an existing service to reference a DELETE_IN_PROGRESS task definition revision. A task definition revision will stay in DELETE_IN_PROGRESS status until all the associated tasks and services have been terminated. When you delete all INACTIVE task definition revisions, the task definition name is not displayed in the console and not returned in the API. If a task definition revisions are in the DELETE_IN_PROGRESS state, the task definition name is displayed in the console and returned in the API. The task definition name is re

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.DeleteTaskDefinitions(new DeleteTaskDefinitionsOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTaskDefinitions.AmazonEc2ContainerServiceV20141113DeleteTaskDefinitions,
    });
}
catch (ApiException<DeleteTaskDefinitionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.DeleteTaskDefinitionsAsResult(new DeleteTaskDefinitionsOperationRequest
{
    XAmzTarget = XAmzTargetDeleteTaskDefinitions.AmazonEc2ContainerServiceV20141113DeleteTaskDefinitions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTaskDefinitionsOperationRequest](src/AmazonEcs/Requests/TaskDefinitions/DeleteTaskDefinitionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteTaskDefinitionsError](src/AmazonEcs/Errors/DeleteTaskDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteTaskDefinitionsError&gt;&gt; DeleteTaskDefinitionsAsResult(DeleteTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeregisterTaskDefinition(DeregisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters the specified task definition by family and revision. Upon deregistration, the task definition is marked as INACTIVE. Existing tasks and services that reference an INACTIVE task definition continue to run without disruption. Existing services that reference an INACTIVE task definition can still scale up or down by modifying the service's desired count. If you want to delete a task definition revision, you must first deregister the task definition revision. You can't use an INACTIVE task definition to run new tasks or create new services, and you can't update an existing service to reference an INACTIVE task definition. However, there may be up to a 10-minute window following deregistration where these restrictions have not yet taken effect. At this time, INACTIVE task definitions remain discoverable in your account indefinitely. However, this behavior is subject to change in the future. We don't recommend that you rely on INACTIVE task definitions persisting beyond the lifecycle of any associated tasks and services. You must deregister a task definition revision before you delete it. For more information, see DeleteTaskDefinitions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.DeregisterTaskDefinition(new DeregisterTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi.AmazonEc2ContainerServiceV20141113DeregisterTaskDefinition,
    });
}
catch (ApiException<DeregisterTaskDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.DeregisterTaskDefinitionAsResult(new DeregisterTaskDefinitionOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceTaskDefinitionsApi.AmazonEc2ContainerServiceV20141113DeregisterTaskDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterTaskDefinitionOperationRequest](src/AmazonEcs/Requests/TaskDefinitions/DeregisterTaskDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeregisterTaskDefinitionError](src/AmazonEcs/Errors/DeregisterTaskDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeregisterTaskDefinitionError&gt;&gt; DeregisterTaskDefinitionAsResult(DeregisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTaskDefinition(DescribeTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a task definition. You can specify a family and revision to find information about a specific task definition, or you can simply specify the family to find the latest ACTIVE revision in that family. You can only describe INACTIVE task definitions while an active task or service references them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.DescribeTaskDefinition(new DescribeTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTaskDefinition.AmazonEc2ContainerServiceV20141113DescribeTaskDefinition,
    });
}
catch (ApiException<DescribeTaskDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.DescribeTaskDefinitionAsResult(new DescribeTaskDefinitionOperationRequest
{
    XAmzTarget = XAmzTargetDescribeTaskDefinition.AmazonEc2ContainerServiceV20141113DescribeTaskDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTaskDefinitionOperationRequest](src/AmazonEcs/Requests/TaskDefinitions/DescribeTaskDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeTaskDefinitionError](src/AmazonEcs/Errors/DescribeTaskDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTaskDefinitionError&gt;&gt; DescribeTaskDefinitionAsResult(DescribeTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource3(ListTagsForResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the tags for an Amazon ECS resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.ListTagsForResource3(new ListTagsForResource3Request
    {
        XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResource3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.ListTagsForResource3AsResult(new ListTagsForResource3Request
{
    XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource3Request](src/AmazonEcs/Requests/TaskDefinitions/ListTagsForResource3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource3Error](src/AmazonEcs/Errors/ListTagsForResource3Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResource3Error&gt;&gt; ListTagsForResource3AsResult(ListTagsForResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTaskDefinitionFamilies2(ListTaskDefinitionFamilies2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of task definition families that are registered to your account. This list includes task definition families that no longer have any ACTIVE task definition revisions. You can filter out task definition families that don't contain any ACTIVE task definition revisions by setting the status parameter to ACTIVE. You can also filter the results with the familyPrefix parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.ListTaskDefinitionFamilies2(new ListTaskDefinitionFamilies2Request
    {
        XAmzTarget = XAmzTargetListTaskDefinitionFamilies.AmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies,
    });
}
catch (ApiException<ListTaskDefinitionFamilies2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.ListTaskDefinitionFamilies2AsResult(new ListTaskDefinitionFamilies2Request
{
    XAmzTarget = XAmzTargetListTaskDefinitionFamilies.AmazonEc2ContainerServiceV20141113ListTaskDefinitionFamilies,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTaskDefinitionFamilies2Request](src/AmazonEcs/Requests/TaskDefinitions/ListTaskDefinitionFamilies2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTaskDefinitionFamilies2Error](src/AmazonEcs/Errors/ListTaskDefinitionFamilies2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTaskDefinitionFamilies2Error&gt;&gt; ListTaskDefinitionFamilies2AsResult(ListTaskDefinitionFamilies2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTaskDefinitions(ListTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of task definitions that are registered to your account. You can filter the results by family name with the familyPrefix parameter or by status with the status parameter.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.ListTaskDefinitions(new ListTaskDefinitionsOperationRequest
    {
        XAmzTarget = XAmzTargetListTaskDefinitions.AmazonEc2ContainerServiceV20141113ListTaskDefinitions,
    });
}
catch (ApiException<ListTaskDefinitionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.ListTaskDefinitionsAsResult(new ListTaskDefinitionsOperationRequest
{
    XAmzTarget = XAmzTargetListTaskDefinitions.AmazonEc2ContainerServiceV20141113ListTaskDefinitions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTaskDefinitionsOperationRequest](src/AmazonEcs/Requests/TaskDefinitions/ListTaskDefinitionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTaskDefinitionsError](src/AmazonEcs/Errors/ListTaskDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTaskDefinitionsError&gt;&gt; ListTaskDefinitionsAsResult(ListTaskDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterTaskDefinition(RegisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a new task definition from the supplied family and containerDefinitions. Optionally, you can add data volumes to your containers with the volumes parameter. For more information about task definition parameters and defaults, see Amazon ECS Task Definitions in the Amazon Elastic Container Service Developer Guide. You can specify a role for your task with the taskRoleArn parameter. When you specify a role for a task, its containers can then use the latest versions of the CLI or SDKs to make API requests to the Amazon Web Services services that are specified in the policy that's associated with the role. For more information, see IAM Roles for Tasks in the Amazon Elastic Container Service Developer Guide. You can specify a Docker networking mode for the containers in your task definition with the networkMode parameter. If you specify the awsvpc network mode, the task is allocated an elastic network interface, and you must specify a NetworkConfiguration when you create a service or run a task with the task definition. For more information, see Task Networking in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.RegisterTaskDefinition(new RegisterTaskDefinitionOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterTaskDefinition.AmazonEc2ContainerServiceV20141113RegisterTaskDefinition,
    });
}
catch (ApiException<RegisterTaskDefinitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.RegisterTaskDefinitionAsResult(new RegisterTaskDefinitionOperationRequest
{
    XAmzTarget = XAmzTargetRegisterTaskDefinition.AmazonEc2ContainerServiceV20141113RegisterTaskDefinition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterTaskDefinitionOperationRequest](src/AmazonEcs/Requests/TaskDefinitions/RegisterTaskDefinitionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[RegisterTaskDefinitionError](src/AmazonEcs/Errors/RegisterTaskDefinitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RegisterTaskDefinitionError&gt;&gt; RegisterTaskDefinitionAsResult(RegisterTaskDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource3(TagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the specified tags to a resource with the specified resourceArn. If existing tags on a resource aren't specified in the request parameters, they aren't changed. When a resource is deleted, the tags that are associated with that resource are deleted as well.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.TagResource3(new TagResource3Request
    {
        XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
    });
}
catch (ApiException<TagResource3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.TagResource3AsResult(new TagResource3Request
{
    XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource3Request](src/AmazonEcs/Requests/TaskDefinitions/TagResource3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[TagResource3Error](src/AmazonEcs/Errors/TagResource3Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResource3Error&gt;&gt; TagResource3AsResult(TagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource3(UntagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specified tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskDefinitions.UntagResource3(new UntagResource3Request
    {
        XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
    });
}
catch (ApiException<UntagResource3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskDefinitions.UntagResource3AsResult(new UntagResource3Request
{
    XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource3Request](src/AmazonEcs/Requests/TaskDefinitions/UntagResource3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UntagResource3Error](src/AmazonEcs/Errors/UntagResource3Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResource3Error&gt;&gt; UntagResource3AsResult(UntagResource3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TaskSetApi

> Source: [TaskSetApi](src/AmazonEcs/Api/TaskSetApi.cs)

<details>
<summary><code>Task CreateTaskSet(CreateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a task set in the specified cluster and service. This is used when a service uses the EXTERNAL deployment controller type. For more information, see Amazon ECS deployment types in the Amazon Elastic Container Service Developer Guide. On March 21, 2024, a change was made to resolve the task definition revision before authorization. When a task definition revision is not specified, authorization will occur using the latest revision of a task definition. For information about the maximum number of task sets and other quotas, see Amazon ECS service quotas in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskSetApi.CreateTaskSet(new CreateTaskSetOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceTaskSetApi.AmazonEc2ContainerServiceV20141113CreateTaskSet,
    });
}
catch (ApiException<CreateTaskSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskSetApi.CreateTaskSetAsResult(new CreateTaskSetOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceTaskSetApi.AmazonEc2ContainerServiceV20141113CreateTaskSet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTaskSetOperationRequest](src/AmazonEcs/Requests/TaskSetApi/CreateTaskSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[CreateTaskSetError](src/AmazonEcs/Errors/CreateTaskSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateTaskSetError&gt;&gt; CreateTaskSetAsResult(CreateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTaskSet(DeleteTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified task set within a service. This is used when a service uses the EXTERNAL deployment controller type. For more information, see Amazon ECS deployment types in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskSetApi.DeleteTaskSet(new DeleteTaskSetOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTaskSet.AmazonEc2ContainerServiceV20141113DeleteTaskSet,
    });
}
catch (ApiException<DeleteTaskSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskSetApi.DeleteTaskSetAsResult(new DeleteTaskSetOperationRequest
{
    XAmzTarget = XAmzTargetDeleteTaskSet.AmazonEc2ContainerServiceV20141113DeleteTaskSet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTaskSetOperationRequest](src/AmazonEcs/Requests/TaskSetApi/DeleteTaskSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DeleteTaskSetError](src/AmazonEcs/Errors/DeleteTaskSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteTaskSetError&gt;&gt; DeleteTaskSetAsResult(DeleteTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTaskSets(DescribeTaskSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the task sets in the specified cluster and service. This is used when a service uses the EXTERNAL deployment controller type. For more information, see Amazon ECS Deployment Types in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskSetApi.DescribeTaskSets(new DescribeTaskSetsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTaskSets.AmazonEc2ContainerServiceV20141113DescribeTaskSets,
    });
}
catch (ApiException<DescribeTaskSetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskSetApi.DescribeTaskSetsAsResult(new DescribeTaskSetsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeTaskSets.AmazonEc2ContainerServiceV20141113DescribeTaskSets,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTaskSetsOperationRequest](src/AmazonEcs/Requests/TaskSetApi/DescribeTaskSetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeTaskSetsError](src/AmazonEcs/Errors/DescribeTaskSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTaskSetsError&gt;&gt; DescribeTaskSetsAsResult(DescribeTaskSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTaskSet(UpdateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies a task set. This is used when a service uses the EXTERNAL deployment controller type. For more information, see Amazon ECS Deployment Types in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TaskSetApi.UpdateTaskSet(new UpdateTaskSetOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTaskSet.AmazonEc2ContainerServiceV20141113UpdateTaskSet,
    });
}
catch (ApiException<UpdateTaskSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TaskSetApi.UpdateTaskSetAsResult(new UpdateTaskSetOperationRequest
{
    XAmzTarget = XAmzTargetUpdateTaskSet.AmazonEc2ContainerServiceV20141113UpdateTaskSet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTaskSetOperationRequest](src/AmazonEcs/Requests/TaskSetApi/UpdateTaskSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UpdateTaskSetError](src/AmazonEcs/Errors/UpdateTaskSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateTaskSetError&gt;&gt; UpdateTaskSetAsResult(UpdateTaskSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tasks

> Source: [Tasks](src/AmazonEcs/Api/Tasks.cs)

<details>
<summary><code>Task DescribeTasks(DescribeTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a specified task or tasks. Currently, stopped tasks appear in the returned results for at least one hour. If you have tasks with tags, and then delete the cluster, the tagged tasks are returned in the response. If you create a new cluster with the same name as the deleted cluster, the tagged tasks are not included in the response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.DescribeTasks(new DescribeTasksOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTasks.AmazonEc2ContainerServiceV20141113DescribeTasks,
    });
}
catch (ApiException<DescribeTasksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.DescribeTasksAsResult(new DescribeTasksOperationRequest
{
    XAmzTarget = XAmzTargetDescribeTasks.AmazonEc2ContainerServiceV20141113DescribeTasks,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTasksOperationRequest](src/AmazonEcs/Requests/Tasks/DescribeTasksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[DescribeTasksError](src/AmazonEcs/Errors/DescribeTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeTasksError&gt;&gt; DescribeTasksAsResult(DescribeTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExecuteCommand2(ExecuteCommand2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Runs a command remotely on a container within a task. If you use a condition key in your IAM policy to refine the conditions for the policy statement, for example limit the actions to a specific cluster, you receive an AccessDeniedException when there is a mismatch between the condition key value and the corresponding parameter value. For information about required permissions and considerations, see Using Amazon ECS Exec for debugging in the Amazon ECS Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.ExecuteCommand2(new ExecuteCommand2Request
    {
        XAmzTarget = XAmzTargetExecuteCommand.AmazonEc2ContainerServiceV20141113ExecuteCommand,
    });
}
catch (ApiException<ExecuteCommand2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.ExecuteCommand2AsResult(new ExecuteCommand2Request
{
    XAmzTarget = XAmzTargetExecuteCommand.AmazonEc2ContainerServiceV20141113ExecuteCommand,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExecuteCommand2Request](src/AmazonEcs/Requests/Tasks/ExecuteCommand2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ExecuteCommand2Error](src/AmazonEcs/Errors/ExecuteCommand2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ExecuteCommand2Error&gt;&gt; ExecuteCommand2AsResult(ExecuteCommand2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource4(ListTagsForResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the tags for an Amazon ECS resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.ListTagsForResource4(new ListTagsForResource4Request
    {
        XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResource4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.ListTagsForResource4AsResult(new ListTagsForResource4Request
{
    XAmzTarget = XAmzTargetListTagsForResource.AmazonEc2ContainerServiceV20141113ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource4Request](src/AmazonEcs/Requests/Tasks/ListTagsForResource4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource4Error](src/AmazonEcs/Errors/ListTagsForResource4Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResource4Error&gt;&gt; ListTagsForResource4AsResult(ListTagsForResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTasks(ListTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tasks. You can filter the results by cluster, task definition family, container instance, launch type, what IAM principal started the task, or by the desired status of the task. Recently stopped tasks might appear in the returned results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.ListTasks(new ListTasksOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEc2ContainerServiceTasksApi.AmazonEc2ContainerServiceV20141113ListTasks,
    });
}
catch (ApiException<ListTasksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.ListTasksAsResult(new ListTasksOperationRequest
{
    XAmzTarget = XAmzTargetAmazonEc2ContainerServiceTasksApi.AmazonEc2ContainerServiceV20141113ListTasks,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTasksOperationRequest](src/AmazonEcs/Requests/Tasks/ListTasksOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[ListTasksError](src/AmazonEcs/Errors/ListTasksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTasksError&gt;&gt; ListTasksAsResult(ListTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RunTask(RunTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a new task using the specified task definition. On March 21, 2024, a change was made to resolve the task definition revision before authorization. When a task definition revision is not specified, authorization will occur using the latest revision of a task definition. Amazon Elastic Inference (EI) is no longer available to customers. You can allow Amazon ECS to place tasks for you, or you can customize how Amazon ECS places tasks using placement constraints and placement strategies. For more information, see Scheduling Tasks in the Amazon Elastic Container Service Developer Guide. Alternatively, you can use StartTask to use your own scheduler or place tasks manually on specific container instances. You can attach Amazon EBS volumes to Amazon ECS tasks by configuring the volume when creating or updating a service. For more information, see Amazon EBS volumes in the Amazon Elastic Container Service Developer Guide. The Amazon ECS API follows an eventual consistency model. This is because of the distributed nature of the system supporting the API. This means that the result of an API command you run that affects your Amazon ECS resources might not be immediately visible to all

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.RunTask(new RunTaskOperationRequest
    {
        XAmzTarget = XAmzTargetRunTask.AmazonEc2ContainerServiceV20141113RunTask,
    });
}
catch (ApiException<RunTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.RunTaskAsResult(new RunTaskOperationRequest
{
    XAmzTarget = XAmzTargetRunTask.AmazonEc2ContainerServiceV20141113RunTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RunTaskOperationRequest](src/AmazonEcs/Requests/Tasks/RunTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[RunTaskError](src/AmazonEcs/Errors/RunTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RunTaskError&gt;&gt; RunTaskAsResult(RunTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartTask(StartTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a new task from the specified task definition on the specified container instance or instances. On March 21, 2024, a change was made to resolve the task definition revision before authorization. When a task definition revision is not specified, authorization will occur using the latest revision of a task definition. Amazon Elastic Inference (EI) is no longer available to customers. Alternatively, you can useRunTask to place tasks for you. For more information, see Scheduling Tasks in the Amazon Elastic Container Service Developer Guide. You can attach Amazon EBS volumes to Amazon ECS tasks by configuring the volume when creating or updating a service. For more information, see Amazon EBS volumes in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.StartTask(new StartTaskOperationRequest
    {
        XAmzTarget = XAmzTargetStartTask.AmazonEc2ContainerServiceV20141113StartTask,
    });
}
catch (ApiException<StartTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.StartTaskAsResult(new StartTaskOperationRequest
{
    XAmzTarget = XAmzTargetStartTask.AmazonEc2ContainerServiceV20141113StartTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartTaskOperationRequest](src/AmazonEcs/Requests/Tasks/StartTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[StartTaskError](src/AmazonEcs/Errors/StartTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartTaskError&gt;&gt; StartTaskAsResult(StartTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopTask(StopTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a running task. Any tags associated with the task will be deleted. When you call StopTask on a task, the equivalent of docker stop is issued to the containers running in the task. This results in a stop signal value and a default 30-second timeout, after which the SIGKILL value is sent and the containers are forcibly stopped. This signal can be defined in your container image with the STOPSIGNAL instruction and will default to SIGTERM. If the container handles the SIGTERM value gracefully and exits within 30 seconds from receiving it, no SIGKILL value is sent. For Windows containers, POSIX signals do not work and runtime stops the container by sending a CTRL_SHUTDOWN_EVENT. For more information, see Unable to react to graceful shutdown of (Windows) container #25982 on GitHub. The default 30-second timeout can be configured on the Amazon ECS container agent with the ECS_CONTAINER_STOP_TIMEOUT variable. For more information, see Amazon ECS Container Agent Configuration in the Amazon Elastic Container Service Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.StopTask(new StopTaskOperationRequest
    {
        XAmzTarget = XAmzTargetStopTask.AmazonEc2ContainerServiceV20141113StopTask,
    });
}
catch (ApiException<StopTaskError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.StopTaskAsResult(new StopTaskOperationRequest
{
    XAmzTarget = XAmzTargetStopTask.AmazonEc2ContainerServiceV20141113StopTask,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopTaskOperationRequest](src/AmazonEcs/Requests/Tasks/StopTaskOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[StopTaskError](src/AmazonEcs/Errors/StopTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopTaskError&gt;&gt; StopTaskAsResult(StopTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource4(TagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates the specified tags to a resource with the specified resourceArn. If existing tags on a resource aren't specified in the request parameters, they aren't changed. When a resource is deleted, the tags that are associated with that resource are deleted as well.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.TagResource4(new TagResource4Request
    {
        XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
    });
}
catch (ApiException<TagResource4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.TagResource4AsResult(new TagResource4Request
{
    XAmzTarget = XAmzTargetTagResource.AmazonEc2ContainerServiceV20141113TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource4Request](src/AmazonEcs/Requests/Tasks/TagResource4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[TagResource4Error](src/AmazonEcs/Errors/TagResource4Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResource4Error&gt;&gt; TagResource4AsResult(TagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource4(UntagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes specified tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tasks.UntagResource4(new UntagResource4Request
    {
        XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
    });
}
catch (ApiException<UntagResource4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tasks.UntagResource4AsResult(new UntagResource4Request
{
    XAmzTarget = XAmzTargetUntagResource.AmazonEc2ContainerServiceV20141113UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource4Request](src/AmazonEcs/Requests/Tasks/UntagResource4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEcs/Core/Exceptions/ApiException.cs)&lt;[UntagResource4Error](src/AmazonEcs/Errors/UntagResource4Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResource4Error&gt;&gt; UntagResource4AsResult(UntagResource4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

