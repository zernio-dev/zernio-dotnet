# Zernio.Api.LogsApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ExportLogs**](LogsApi.md#exportlogs) | **GET** /v1/logs/export | Export activity logs |
| [**GetLogFacets**](LogsApi.md#getlogfacets) | **GET** /v1/logs/facets | Count activity logs by field value |
| [**GetLogHistogram**](LogsApi.md#getloghistogram) | **GET** /v1/logs/histogram | Count activity logs over time |
| [**ListLogs**](LogsApi.md#listlogs) | **GET** /v1/logs | List activity logs |

<a id="exportlogs"></a>
# **ExportLogs**
> string ExportLogs (string? format = null, string? type = null, string? status = null, string? platform = null, string? search = null, int? days = null, DateTime? from = null, DateTime? to = null, string? route = null, string? error = null, string? accountId = null, string? statusCode = null, string? apiKeyId = null, bool? includeReadReceipts = null)

Export activity logs

Downloads the logs matching the filters as one file, up to 5,000 rows, newest first. `format` picks NDJSON (one JSON log per line, the default), CSV or a JSON array. The response carries `Content-Disposition: attachment` with a `logs-<timestamp>.<ext>` filename.  Rows have the fields of `GET /v1/logs` items. CSV columns are the fields that hold a value in at least one row; object values are written as JSON.  Filters take the values of `GET /v1/logs`. `type`, `status` and `platform` also take a comma-separated list, and a value prefixed with `!` excludes it (`!messaging`). A restricted API key only exports the log types its resource groups allow.  Unknown query parameters are rejected with 400. Legacy aliases remain accepted: `account_id`, `status_code`, `api_key_id` and `include_read_receipts`. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Zernio.Api;
using Zernio.Client;
using Zernio.Model;

namespace Example
{
    public class ExportLogsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new LogsApi(httpClient, config, httpClientHandler);
            var format = "ndjson";  // string? | File format (optional)  (default to ndjson)
            var type = "\"all\"";  // string? | Log category, as on `GET /v1/logs`. `all` exports every category. (optional)  (default to "all")
            var status = "status_example";  // string? | Filter by status (optional) 
            var platform = "platform_example";  // string? | Filter by platform (optional) 
            var search = "search_example";  // string? | Free-text search across log fields (optional) 
            var days = 7;  // int? | Number of days to look back (max 90) (optional)  (default to 7)
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Precise start instant (ISO 8601); narrows within the day range (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Precise end instant (ISO 8601) (optional) 
            var route = "route_example";  // string? | Filter API request logs by route pattern (e.g. /v1/posts/{postId}) (optional) 
            var error = "error_example";  // string? | Filter failed logs by error message (optional) 
            var accountId = "accountId_example";  // string? | Filter by connected account ID (optional) 
            var statusCode = "statusCode_example";  // string? | Filter by exact HTTP status code (api_request logs) (optional) 
            var apiKeyId = "apiKeyId_example";  // string? | Filter by the API key that made the request (api_request logs) (optional) 
            var includeReadReceipts = false;  // bool? | Include message.read / message.delivered events (hidden by default for messaging logs) (optional)  (default to false)

            try
            {
                // Export activity logs
                string result = apiInstance.ExportLogs(format, type, status, platform, search, days, from, to, route, error, accountId, statusCode, apiKeyId, includeReadReceipts);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LogsApi.ExportLogs: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ExportLogsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Export activity logs
    ApiResponse<string> response = apiInstance.ExportLogsWithHttpInfo(format, type, status, platform, search, days, from, to, route, error, accountId, statusCode, apiKeyId, includeReadReceipts);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LogsApi.ExportLogsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **format** | **string?** | File format | [optional] [default to ndjson] |
| **type** | **string?** | Log category, as on &#x60;GET /v1/logs&#x60;. &#x60;all&#x60; exports every category. | [optional] [default to &quot;all&quot;] |
| **status** | **string?** | Filter by status | [optional]  |
| **platform** | **string?** | Filter by platform | [optional]  |
| **search** | **string?** | Free-text search across log fields | [optional]  |
| **days** | **int?** | Number of days to look back (max 90) | [optional] [default to 7] |
| **from** | **DateTime?** | Precise start instant (ISO 8601); narrows within the day range | [optional]  |
| **to** | **DateTime?** | Precise end instant (ISO 8601) | [optional]  |
| **route** | **string?** | Filter API request logs by route pattern (e.g. /v1/posts/{postId}) | [optional]  |
| **error** | **string?** | Filter failed logs by error message | [optional]  |
| **accountId** | **string?** | Filter by connected account ID | [optional]  |
| **statusCode** | **string?** | Filter by exact HTTP status code (api_request logs) | [optional]  |
| **apiKeyId** | **string?** | Filter by the API key that made the request (api_request logs) | [optional]  |
| **includeReadReceipts** | **bool?** | Include message.read / message.delivered events (hidden by default for messaging logs) | [optional] [default to false] |

### Return type

**string**

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/x-ndjson, text/csv, application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The log file, with &#x60;Content-Disposition&#x60; set to an attachment. |  * Content-Disposition - attachment; filename&#x3D;\&quot;logs-&lt;timestamp&gt;.&lt;ndjson|csv|json&gt;\&quot; <br>  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getlogfacets"></a>
# **GetLogFacets**
> GetLogFacets200Response GetLogFacets (int? days = null, DateTime? from = null, string? search = null, bool? includeReadReceipts = null)

Count activity logs by field value

Counts the logs of the last `days` days per value of each filter of `GET /v1/logs` (status, type, platform, route, account, error, status code, API key), across every log type, with readable names for the accounts and API keys counted. Use the values to build `GET /v1/logs` filters.  Route, account, error and API key list the most frequent values only; their `*Total` field says how many distinct values the window holds. A restricted API key only counts the log types its resource groups allow.  Unknown query parameters are rejected with 400. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Zernio.Api;
using Zernio.Client;
using Zernio.Model;

namespace Example
{
    public class GetLogFacetsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new LogsApi(httpClient, config, httpClientHandler);
            var days = 7;  // int? | Number of days to look back (max 90) (optional)  (default to 7)
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Precise start instant (ISO 8601); narrows within the day range (optional) 
            var search = "search_example";  // string? | Free-text search across log fields (optional) 
            var includeReadReceipts = false;  // bool? | Include message.read / message.delivered events (hidden by default for messaging logs) (optional)  (default to false)

            try
            {
                // Count activity logs by field value
                GetLogFacets200Response result = apiInstance.GetLogFacets(days, from, search, includeReadReceipts);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LogsApi.GetLogFacets: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetLogFacetsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Count activity logs by field value
    ApiResponse<GetLogFacets200Response> response = apiInstance.GetLogFacetsWithHttpInfo(days, from, search, includeReadReceipts);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LogsApi.GetLogFacetsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **days** | **int?** | Number of days to look back (max 90) | [optional] [default to 7] |
| **from** | **DateTime?** | Precise start instant (ISO 8601); narrows within the day range | [optional]  |
| **search** | **string?** | Free-text search across log fields | [optional]  |
| **includeReadReceipts** | **bool?** | Include message.read / message.delivered events (hidden by default for messaging logs) | [optional] [default to false] |

### Return type

[**GetLogFacets200Response**](GetLogFacets200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Log counts per field value |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getloghistogram"></a>
# **GetLogHistogram**
> GetWebhookLogHistogram200Response GetLogHistogram (string? type = null, string? status = null, string? platform = null, int? days = null, int? bucketSeconds = null, DateTime? from = null, DateTime? to = null, string? route = null, string? error = null, string? accountId = null, string? statusCode = null, string? apiKeyId = null, bool? includeReadReceipts = null)

Count activity logs over time

The logs matching the filters in time buckets of `bucketSeconds`, oldest first, with how many failed.  Filters take the values of `GET /v1/logs`; `type`, `status` and `platform` also take a comma-separated list, and a value prefixed with `!` excludes it. A restricted API key only counts the log types its resource groups allow.  Unknown query parameters are rejected with 400. Legacy aliases remain accepted: `account_id`, `status_code`, `api_key_id`, `include_read_receipts` and `bucket_seconds`. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Zernio.Api;
using Zernio.Client;
using Zernio.Model;

namespace Example
{
    public class GetLogHistogramExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new LogsApi(httpClient, config, httpClientHandler);
            var type = "\"all\"";  // string? | Log category, as on `GET /v1/logs`. `all` counts every category. (optional)  (default to "all")
            var status = "status_example";  // string? | Filter by status (optional) 
            var platform = "platform_example";  // string? | Filter by platform (optional) 
            var days = 7;  // int? | Number of days to look back (max 90) (optional)  (default to 7)
            var bucketSeconds = 3600;  // int? | Bucket width in seconds (minimum 60; 3600 is hourly) (optional)  (default to 3600)
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Precise start instant (ISO 8601); narrows within the day range (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Precise end instant (ISO 8601) (optional) 
            var route = "route_example";  // string? | Filter API request logs by route pattern (e.g. /v1/posts/{postId}) (optional) 
            var error = "error_example";  // string? | Filter failed logs by error message (optional) 
            var accountId = "accountId_example";  // string? | Filter by connected account ID (optional) 
            var statusCode = "statusCode_example";  // string? | Filter by exact HTTP status code (api_request logs) (optional) 
            var apiKeyId = "apiKeyId_example";  // string? | Filter by the API key that made the request (api_request logs) (optional) 
            var includeReadReceipts = false;  // bool? | Include message.read / message.delivered events (hidden by default for messaging logs) (optional)  (default to false)

            try
            {
                // Count activity logs over time
                GetWebhookLogHistogram200Response result = apiInstance.GetLogHistogram(type, status, platform, days, bucketSeconds, from, to, route, error, accountId, statusCode, apiKeyId, includeReadReceipts);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LogsApi.GetLogHistogram: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetLogHistogramWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Count activity logs over time
    ApiResponse<GetWebhookLogHistogram200Response> response = apiInstance.GetLogHistogramWithHttpInfo(type, status, platform, days, bucketSeconds, from, to, route, error, accountId, statusCode, apiKeyId, includeReadReceipts);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LogsApi.GetLogHistogramWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **type** | **string?** | Log category, as on &#x60;GET /v1/logs&#x60;. &#x60;all&#x60; counts every category. | [optional] [default to &quot;all&quot;] |
| **status** | **string?** | Filter by status | [optional]  |
| **platform** | **string?** | Filter by platform | [optional]  |
| **days** | **int?** | Number of days to look back (max 90) | [optional] [default to 7] |
| **bucketSeconds** | **int?** | Bucket width in seconds (minimum 60; 3600 is hourly) | [optional] [default to 3600] |
| **from** | **DateTime?** | Precise start instant (ISO 8601); narrows within the day range | [optional]  |
| **to** | **DateTime?** | Precise end instant (ISO 8601) | [optional]  |
| **route** | **string?** | Filter API request logs by route pattern (e.g. /v1/posts/{postId}) | [optional]  |
| **error** | **string?** | Filter failed logs by error message | [optional]  |
| **accountId** | **string?** | Filter by connected account ID | [optional]  |
| **statusCode** | **string?** | Filter by exact HTTP status code (api_request logs) | [optional]  |
| **apiKeyId** | **string?** | Filter by the API key that made the request (api_request logs) | [optional]  |
| **includeReadReceipts** | **bool?** | Include message.read / message.delivered events (hidden by default for messaging logs) | [optional] [default to false] |

### Return type

[**GetWebhookLogHistogram200Response**](GetWebhookLogHistogram200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Log counts per bucket |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listlogs"></a>
# **ListLogs**
> ListLogs200Response ListLogs (string? type = null, string? status = null, string? platform = null, string? action = null, string? search = null, int? days = null, int? limit = null, int? skip = null, string? accountId = null, string? varEvent = null, string? requestId = null, DateTime? from = null, DateTime? to = null, int? statusCode = null, string? apiKeyId = null, string? profileId = null, bool? includeReadReceipts = null)

List activity logs

Unified logs endpoint. Returns logs for publishing, connections, webhooks, and messaging. Filter by type, platform, status, and time range. Logs are retained for 90 days. Legacy query aliases remain accepted: `account_id` for `accountId`, `request_id` for `requestId`, `status_code` for `statusCode`, `api_key_id` for `apiKeyId`, and `include_read_receipts` for `includeReadReceipts`. 

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using Zernio.Api;
using Zernio.Client;
using Zernio.Model;

namespace Example
{
    public class ListLogsExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new LogsApi(httpClient, config, httpClientHandler);
            var type = "all";  // string? | Log category to query. Use `all` for the unified view across every category, or `api_request` for your API request logs (method, path, status, latency).  (optional)  (default to publishing)
            var status = "success";  // string? | Filter by status (optional) 
            var platform = "tiktok";  // string? | Filter by platform (optional) 
            var action = "action_example";  // string? | Filter by action (e.g., post.published, message.sent, message.media_download_failed, account.connected, webhook.delivered) (optional) 
            var search = "search_example";  // string? | Free-text search across log fields (optional) 
            var days = 90;  // int? | Number of days to look back (max 90) (optional)  (default to 90)
            var limit = 50;  // int? | Maximum number of logs to return (max 100) (optional)  (default to 50)
            var skip = 0;  // int? | Number of logs to skip (for pagination) (optional)  (default to 0)
            var accountId = "accountId_example";  // string? | Filter by connected account ID (optional) 
            var varEvent = "varEvent_example";  // string? | Filter webhook logs by event (e.g. post.published, message.received) (optional) 
            var requestId = "requestId_example";  // string? | Correlation ID. Returns every log spawned by a single API request (optional) 
            var from = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Precise start instant (ISO 8601); narrows within the day range (optional) 
            var to = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Precise end instant (ISO 8601) (optional) 
            var statusCode = 56;  // int? | Filter by exact HTTP status code (api_request logs) (optional) 
            var apiKeyId = "apiKeyId_example";  // string? | Filter by the API key that made the request (api_request logs) (optional) 
            var profileId = "profileId_example";  // string? | Filter by profile: every log type carries the profile it belongs to, and an API request log carries the profileId the call named (optional) 
            var includeReadReceipts = false;  // bool? | Include message.read / message.delivered events (hidden by default for messaging logs) (optional)  (default to false)

            try
            {
                // List activity logs
                ListLogs200Response result = apiInstance.ListLogs(type, status, platform, action, search, days, limit, skip, accountId, varEvent, requestId, from, to, statusCode, apiKeyId, profileId, includeReadReceipts);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LogsApi.ListLogs: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListLogsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List activity logs
    ApiResponse<ListLogs200Response> response = apiInstance.ListLogsWithHttpInfo(type, status, platform, action, search, days, limit, skip, accountId, varEvent, requestId, from, to, statusCode, apiKeyId, profileId, includeReadReceipts);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LogsApi.ListLogsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **type** | **string?** | Log category to query. Use &#x60;all&#x60; for the unified view across every category, or &#x60;api_request&#x60; for your API request logs (method, path, status, latency).  | [optional] [default to publishing] |
| **status** | **string?** | Filter by status | [optional]  |
| **platform** | **string?** | Filter by platform | [optional]  |
| **action** | **string?** | Filter by action (e.g., post.published, message.sent, message.media_download_failed, account.connected, webhook.delivered) | [optional]  |
| **search** | **string?** | Free-text search across log fields | [optional]  |
| **days** | **int?** | Number of days to look back (max 90) | [optional] [default to 90] |
| **limit** | **int?** | Maximum number of logs to return (max 100) | [optional] [default to 50] |
| **skip** | **int?** | Number of logs to skip (for pagination) | [optional] [default to 0] |
| **accountId** | **string?** | Filter by connected account ID | [optional]  |
| **varEvent** | **string?** | Filter webhook logs by event (e.g. post.published, message.received) | [optional]  |
| **requestId** | **string?** | Correlation ID. Returns every log spawned by a single API request | [optional]  |
| **from** | **DateTime?** | Precise start instant (ISO 8601); narrows within the day range | [optional]  |
| **to** | **DateTime?** | Precise end instant (ISO 8601) | [optional]  |
| **statusCode** | **int?** | Filter by exact HTTP status code (api_request logs) | [optional]  |
| **apiKeyId** | **string?** | Filter by the API key that made the request (api_request logs) | [optional]  |
| **profileId** | **string?** | Filter by profile: every log type carries the profile it belongs to, and an API request log carries the profileId the call named | [optional]  |
| **includeReadReceipts** | **bool?** | Include message.read / message.delivered events (hidden by default for messaging logs) | [optional] [default to false] |

### Return type

[**ListLogs200Response**](ListLogs200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Logs retrieved successfully |  -  |
| **400** | Invalid filter value. Unknown parameters are ignored on this list; the histogram, facets and export routes reject them. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

