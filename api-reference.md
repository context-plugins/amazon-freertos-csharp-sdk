# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonFreertosClient](src/AmazonFreertos/AmazonFreertosClient.cs)

## OtaUpdates

> Source: [OtaUpdates](src/AmazonFreertos/Api/OtaUpdates.cs)

<details>
<summary><code>Task&lt;OtaUpdate&gt; CreateOtaUpdate(CreateOtaUpdateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an AWS IoT OTA update on a target group of devices.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.CreateOtaUpdate(new CreateOtaUpdateOperationRequest
    {
        Body = new CreateOtaUpdateRequest
        {
            OtaUpdateId = "some example string",
            Targets = ["some example string"],
            Files = [new Dictionary<string, JsonElement>()],
        },
    });
    // TODO: Handle 'response' of type OtaUpdate
}
catch (ApiException<CreateOtaUpdateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OtaUpdates.CreateOtaUpdateAsResult(new CreateOtaUpdateOperationRequest
{
    Body = new CreateOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
        Targets = ["some example string"],
        Files = [new Dictionary<string, JsonElement>()],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type OtaUpdate
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateOtaUpdateOperationRequest](src/AmazonFreertos/Requests/OtaUpdates/CreateOtaUpdateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OtaUpdate](src/AmazonFreertos/Models/OtaUpdate.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[CreateOtaUpdateError](src/AmazonFreertos/Errors/CreateOtaUpdateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;OtaUpdate, CreateOtaUpdateError&gt;&gt; CreateOtaUpdateAsResult(CreateOtaUpdateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteOtaUpdate(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an OTA update.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OtaUpdates.DeleteOtaUpdate(new DeleteOtaUpdateRequest { OtaUpdateId = "some example string" });
}
catch (ApiException<DeleteOtaUpdateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OtaUpdates.DeleteOtaUpdateAsResult(new DeleteOtaUpdateRequest
{
    OtaUpdateId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOtaUpdateRequest](src/AmazonFreertos/Requests/OtaUpdates/DeleteOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[DeleteOtaUpdateError](src/AmazonFreertos/Errors/DeleteOtaUpdateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteOtaUpdateError&gt;&gt; DeleteOtaUpdateAsResult(DeleteOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OtaUpdateInfo&gt; GetOtaUpdate(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an OTA update.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.GetOtaUpdate(new GetOtaUpdateRequest
    {
        OtaUpdateId = "some example string",
    });
    // TODO: Handle 'response' of type OtaUpdateInfo
}
catch (ApiException<GetOtaUpdateError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OtaUpdates.GetOtaUpdateAsResult(new GetOtaUpdateRequest
{
    OtaUpdateId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type OtaUpdateInfo
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOtaUpdateRequest](src/AmazonFreertos/Requests/OtaUpdates/GetOtaUpdateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OtaUpdateInfo](src/AmazonFreertos/Models/OtaUpdateInfo.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[GetOtaUpdateError](src/AmazonFreertos/Errors/GetOtaUpdateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;OtaUpdateInfo, GetOtaUpdateError&gt;&gt; GetOtaUpdateAsResult(GetOtaUpdateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OtaUpdatesResponse&gt; ListOtaUpdates(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists OTA updates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.OtaUpdates.ListOtaUpdates(new ListOtaUpdatesRequest());
    // TODO: Handle 'response' of type OtaUpdatesResponse
}
catch (ApiException<ListOtaUpdatesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.OtaUpdates.ListOtaUpdatesAsResult(new ListOtaUpdatesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type OtaUpdatesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListOtaUpdatesRequest](src/AmazonFreertos/Requests/OtaUpdates/ListOtaUpdatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OtaUpdatesResponse](src/AmazonFreertos/Models/OtaUpdatesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[ListOtaUpdatesError](src/AmazonFreertos/Errors/ListOtaUpdatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;OtaUpdatesResponse, ListOtaUpdatesError&gt;&gt; ListOtaUpdatesAsResult(ListOtaUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SoftwareConfigurations

> Source: [SoftwareConfigurations](src/AmazonFreertos/Api/SoftwareConfigurations.cs)

<details>
<summary><code>Task&lt;SoftwareConfiguration&gt; CreateSoftwareConfiguration(CreateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a FreeRTOS software configuration record specifying the libraries and settings for a target hardware platform.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SoftwareConfigurations.CreateSoftwareConfiguration(
        new CreateSoftwareConfigurationOperationRequest
        {
            Body = new CreateSoftwareConfigurationRequest
            {
                Name = "some example string",
                HardwarePlatform = "some example string",
            },
        });
    // TODO: Handle 'response' of type SoftwareConfiguration
}
catch (ApiException<CreateSoftwareConfigurationError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SoftwareConfigurations.CreateSoftwareConfigurationAsResult(
    new CreateSoftwareConfigurationOperationRequest
    {
        Body = new CreateSoftwareConfigurationRequest
        {
            Name = "some example string",
            HardwarePlatform = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SoftwareConfiguration
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSoftwareConfigurationOperationRequest](src/AmazonFreertos/Requests/SoftwareConfigurations/CreateSoftwareConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SoftwareConfiguration](src/AmazonFreertos/Models/SoftwareConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[CreateSoftwareConfigurationError](src/AmazonFreertos/Errors/CreateSoftwareConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SoftwareConfiguration, CreateSoftwareConfigurationError&gt;&gt; CreateSoftwareConfigurationAsResult(CreateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSoftwareConfiguration(DeleteSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a FreeRTOS software configuration record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SoftwareConfigurations.DeleteSoftwareConfiguration(new DeleteSoftwareConfigurationRequest
    {
        ConfigId = "some example string",
    });
}
catch (ApiException<DeleteSoftwareConfigurationError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SoftwareConfigurations.DeleteSoftwareConfigurationAsResult(
    new DeleteSoftwareConfigurationRequest { ConfigId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSoftwareConfigurationRequest](src/AmazonFreertos/Requests/SoftwareConfigurations/DeleteSoftwareConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[DeleteSoftwareConfigurationError](src/AmazonFreertos/Errors/DeleteSoftwareConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSoftwareConfigurationError&gt;&gt; DeleteSoftwareConfigurationAsResult(DeleteSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SoftwareConfiguration&gt; DescribeSoftwareConfiguration(DescribeSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a FreeRTOS software configuration record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SoftwareConfigurations.DescribeSoftwareConfiguration(
        new DescribeSoftwareConfigurationRequest { ConfigId = "some example string" });
    // TODO: Handle 'response' of type SoftwareConfiguration
}
catch (ApiException<DescribeSoftwareConfigurationError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SoftwareConfigurations.DescribeSoftwareConfigurationAsResult(
    new DescribeSoftwareConfigurationRequest { ConfigId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SoftwareConfiguration
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSoftwareConfigurationRequest](src/AmazonFreertos/Requests/SoftwareConfigurations/DescribeSoftwareConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SoftwareConfiguration](src/AmazonFreertos/Models/SoftwareConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[DescribeSoftwareConfigurationError](src/AmazonFreertos/Errors/DescribeSoftwareConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SoftwareConfiguration, DescribeSoftwareConfigurationError&gt;&gt; DescribeSoftwareConfigurationAsResult(DescribeSoftwareConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SoftwareConfigurationRecordsResponse&gt; ListSoftwareConfigurations(ListSoftwareConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists FreeRTOS software configuration records.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SoftwareConfigurations.ListSoftwareConfigurations(
        new ListSoftwareConfigurationsRequest());
    // TODO: Handle 'response' of type SoftwareConfigurationRecordsResponse
}
catch (ApiException<ListSoftwareConfigurationsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SoftwareConfigurations.ListSoftwareConfigurationsAsResult(
    new ListSoftwareConfigurationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SoftwareConfigurationRecordsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSoftwareConfigurationsRequest](src/AmazonFreertos/Requests/SoftwareConfigurations/ListSoftwareConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SoftwareConfigurationRecordsResponse](src/AmazonFreertos/Models/SoftwareConfigurationRecordsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[ListSoftwareConfigurationsError](src/AmazonFreertos/Errors/ListSoftwareConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SoftwareConfigurationRecordsResponse, ListSoftwareConfigurationsError&gt;&gt; ListSoftwareConfigurationsAsResult(ListSoftwareConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SoftwareConfiguration&gt; UpdateSoftwareConfiguration(UpdateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a FreeRTOS software configuration record.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SoftwareConfigurations.UpdateSoftwareConfiguration(
        new UpdateSoftwareConfigurationOperationRequest
        {
            ConfigId = "some example string",
            Body = new UpdateSoftwareConfigurationRequest(),
        });
    // TODO: Handle 'response' of type SoftwareConfiguration
}
catch (ApiException<UpdateSoftwareConfigurationError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SoftwareConfigurations.UpdateSoftwareConfigurationAsResult(
    new UpdateSoftwareConfigurationOperationRequest
    {
        ConfigId = "some example string",
        Body = new UpdateSoftwareConfigurationRequest(),
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SoftwareConfiguration
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSoftwareConfigurationOperationRequest](src/AmazonFreertos/Requests/SoftwareConfigurations/UpdateSoftwareConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SoftwareConfiguration](src/AmazonFreertos/Models/SoftwareConfiguration.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[UpdateSoftwareConfigurationError](src/AmazonFreertos/Errors/UpdateSoftwareConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SoftwareConfiguration, UpdateSoftwareConfigurationError&gt;&gt; UpdateSoftwareConfigurationAsResult(UpdateSoftwareConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonFreertos/Api/Tags.cs)

<details>
<summary><code>Task&lt;TagsResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags (metadata) you have assigned to the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type TagsResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type TagsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonFreertos/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TagsResponse](src/AmazonFreertos/Models/TagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonFreertos/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;TagsResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds to or modifies the tags of the given resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.TagResource(new TagResourceRequest
    {
        ResourceArn = "some example string",
        Body = new TagsRequest { Tags = new Dictionary<string, string> { ["key"] = "some example string" } },
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest
{
    ResourceArn = "some example string",
    Body = new TagsRequest { Tags = new Dictionary<string, string> { ["key"] = "some example string" } },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetErrorResponseModel(out var payload))
    {
        // TODO: Handle 'payload' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonFreertos/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFreertos/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonFreertos/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

