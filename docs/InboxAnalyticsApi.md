# Zernio.Api.InboxAnalyticsApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetInboxConversationAnalytics**](InboxAnalyticsApi.md#getinboxconversationanalytics) | **GET** /v1/analytics/inbox/conversations/{conversationId} | Get conversation analytics |
| [**GetInboxHeatmap**](InboxAnalyticsApi.md#getinboxheatmap) | **GET** /v1/analytics/inbox/heatmap | Get day × hour heatmap |
| [**GetInboxResponseTime**](InboxAnalyticsApi.md#getinboxresponsetime) | **GET** /v1/analytics/inbox/response-time | Get inbox response-time stats |
| [**GetInboxSourceBreakdown**](InboxAnalyticsApi.md#getinboxsourcebreakdown) | **GET** /v1/analytics/inbox/source-breakdown | Get inbox source breakdown |
| [**GetInboxTopAccounts**](InboxAnalyticsApi.md#getinboxtopaccounts) | **GET** /v1/analytics/inbox/top-accounts | Get top accounts by inbox volume |
| [**GetInboxVolume**](InboxAnalyticsApi.md#getinboxvolume) | **GET** /v1/analytics/inbox/volume | Get inbox messaging volume |
| [**ListInboxConversationAnalytics**](InboxAnalyticsApi.md#listinboxconversationanalytics) | **GET** /v1/analytics/inbox/conversations | List conversation analytics |

<a id="getinboxconversationanalytics"></a>
# **GetInboxConversationAnalytics**
> GetInboxConversationAnalytics200Response GetInboxConversationAnalytics (string conversationId, DateOnly fromDate, DateOnly? toDate = null)

Get conversation analytics

Per-conversation inbox analytics. The inbox analog of /v1/analytics/post-timeline: one conversation, daily totals, source mix.  The {conversationId} path param accepts EITHER the Zernio conversation id OR its `platformConversationId` (the same identity used by metadata.conversationId at ingest time). Ownership is verified against the caller's team before the Tinybird query fires.  Max date range is 365 days. 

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
    public class GetInboxConversationAnalyticsExample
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
            var apiInstance = new InboxAnalyticsApi(httpClient, config, httpClientHandler);
            var conversationId = "conversationId_example";  // string | Zernio conversation id or platformConversationId.
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly | 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? |  (optional) 

            try
            {
                // Get conversation analytics
                GetInboxConversationAnalytics200Response result = apiInstance.GetInboxConversationAnalytics(conversationId, fromDate, toDate);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxConversationAnalytics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetInboxConversationAnalyticsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get conversation analytics
    ApiResponse<GetInboxConversationAnalytics200Response> response = apiInstance.GetInboxConversationAnalyticsWithHttpInfo(conversationId, fromDate, toDate);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxConversationAnalyticsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **conversationId** | **string** | Zernio conversation id or platformConversationId. |  |
| **fromDate** | **DateOnly** |  |  |
| **toDate** | **DateOnly?** |  | [optional]  |

### Return type

[**GetInboxConversationAnalytics200Response**](GetInboxConversationAnalytics200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Per-conversation analytics |  -  |
| **400** | Validation error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | Conversation not found or not owned by the caller&#39;s team |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **500** | Internal server error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getinboxheatmap"></a>
# **GetInboxHeatmap**
> GetInboxHeatmap200Response GetInboxHeatmap (DateOnly fromDate, DateOnly? toDate = null, string? profileId = null, string? platform = null, string? accountId = null, string? source = null, string? action = null)

Get day × hour heatmap

Day-of-week × hour-of-day breakdown of inbox messages. Buckets are sparse: only cells with at least one event are returned; clients zero-fill the rest to render the full 7×24 grid. The `dow` field follows ClickHouse's `toDayOfWeek` convention (1 = Monday … 7 = Sunday). Max date range is 365 days. 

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
    public class GetInboxHeatmapExample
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
            var apiInstance = new InboxAnalyticsApi(httpClient, config, httpClientHandler);
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly | 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? |  (optional) 
            var profileId = "profileId_example";  // string? |  (optional) 
            var platform = "platform_example";  // string? |  (optional) 
            var accountId = "accountId_example";  // string? |  (optional) 
            var source = "source_example";  // string? |  (optional) 
            var action = "message.received";  // string? | Narrow to a single event type. \"all\" or omitted means no filter. (optional) 

            try
            {
                // Get day × hour heatmap
                GetInboxHeatmap200Response result = apiInstance.GetInboxHeatmap(fromDate, toDate, profileId, platform, accountId, source, action);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxHeatmap: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetInboxHeatmapWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get day × hour heatmap
    ApiResponse<GetInboxHeatmap200Response> response = apiInstance.GetInboxHeatmapWithHttpInfo(fromDate, toDate, profileId, platform, accountId, source, action);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxHeatmapWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fromDate** | **DateOnly** |  |  |
| **toDate** | **DateOnly?** |  | [optional]  |
| **profileId** | **string?** |  | [optional]  |
| **platform** | **string?** |  | [optional]  |
| **accountId** | **string?** |  | [optional]  |
| **source** | **string?** |  | [optional]  |
| **action** | **string?** | Narrow to a single event type. \&quot;all\&quot; or omitted means no filter. | [optional]  |

### Return type

[**GetInboxHeatmap200Response**](GetInboxHeatmap200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Heatmap buckets |  -  |
| **400** | Validation error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **500** | Internal server error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getinboxresponsetime"></a>
# **GetInboxResponseTime**
> GetInboxResponseTime200Response GetInboxResponseTime (DateOnly fromDate, DateOnly? toDate = null, string? profileId = null, string? platform = null, string? accountId = null)

Get inbox response-time stats

Time-to-first-response stats. Pairs each received message with the next sent message in the same conversation and reports the delta as both summary statistics and a fixed-bucket histogram suited for the analytics page's TTR chart.  `sampleSize` reflects only conversations that received AND got a reply in the window. Received-but-never-answered conversations are excluded. Compare against /v1/analytics/inbox/volume's `summary.received` to compute reply rate.  Max date range is 365 days. 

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
    public class GetInboxResponseTimeExample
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
            var apiInstance = new InboxAnalyticsApi(httpClient, config, httpClientHandler);
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly | 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? |  (optional) 
            var profileId = "profileId_example";  // string? |  (optional) 
            var platform = "platform_example";  // string? |  (optional) 
            var accountId = "accountId_example";  // string? |  (optional) 

            try
            {
                // Get inbox response-time stats
                GetInboxResponseTime200Response result = apiInstance.GetInboxResponseTime(fromDate, toDate, profileId, platform, accountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxResponseTime: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetInboxResponseTimeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get inbox response-time stats
    ApiResponse<GetInboxResponseTime200Response> response = apiInstance.GetInboxResponseTimeWithHttpInfo(fromDate, toDate, profileId, platform, accountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxResponseTimeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fromDate** | **DateOnly** |  |  |
| **toDate** | **DateOnly?** |  | [optional]  |
| **profileId** | **string?** |  | [optional]  |
| **platform** | **string?** |  | [optional]  |
| **accountId** | **string?** |  | [optional]  |

### Return type

[**GetInboxResponseTime200Response**](GetInboxResponseTime200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Response-time summary + histogram |  -  |
| **400** | Validation error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **500** | Internal server error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getinboxsourcebreakdown"></a>
# **GetInboxSourceBreakdown**
> GetInboxSourceBreakdown200Response GetInboxSourceBreakdown (DateOnly fromDate, DateOnly? toDate = null, string? profileId = null, string? platform = null, string? accountId = null)

Get inbox source breakdown

Breakdown of inbox messages by their lineage source (the `metadata.source` field set at ingest time: human / workflow / sequence / broadcast / comment_automation / api / contact / platform). Each source row also carries a per-platform sub-split. Max date range is 365 days. 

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
    public class GetInboxSourceBreakdownExample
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
            var apiInstance = new InboxAnalyticsApi(httpClient, config, httpClientHandler);
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly | 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? |  (optional) 
            var profileId = "profileId_example";  // string? |  (optional) 
            var platform = "platform_example";  // string? |  (optional) 
            var accountId = "accountId_example";  // string? |  (optional) 

            try
            {
                // Get inbox source breakdown
                GetInboxSourceBreakdown200Response result = apiInstance.GetInboxSourceBreakdown(fromDate, toDate, profileId, platform, accountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxSourceBreakdown: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetInboxSourceBreakdownWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get inbox source breakdown
    ApiResponse<GetInboxSourceBreakdown200Response> response = apiInstance.GetInboxSourceBreakdownWithHttpInfo(fromDate, toDate, profileId, platform, accountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxSourceBreakdownWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fromDate** | **DateOnly** |  |  |
| **toDate** | **DateOnly?** |  | [optional]  |
| **profileId** | **string?** |  | [optional]  |
| **platform** | **string?** |  | [optional]  |
| **accountId** | **string?** |  | [optional]  |

### Return type

[**GetInboxSourceBreakdown200Response**](GetInboxSourceBreakdown200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Source breakdown |  -  |
| **400** | Validation error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **500** | Internal server error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getinboxtopaccounts"></a>
# **GetInboxTopAccounts**
> GetInboxTopAccounts200Response GetInboxTopAccounts (DateOnly fromDate, DateOnly? toDate = null, string? profileId = null, string? platform = null, string? source = null, int? limit = null)

Get top accounts by inbox volume

Leaderboard of accounts by inbox message volume. Max date range is 365 days.  - Each row is decorated with display labels from the live SocialAccount record (so the UI shows username + displayName, not only an ID). - Accounts that no longer map to a SocialAccount surface as \"(disconnected)\" so the row stays visible. 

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
    public class GetInboxTopAccountsExample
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
            var apiInstance = new InboxAnalyticsApi(httpClient, config, httpClientHandler);
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly | 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? |  (optional) 
            var profileId = "profileId_example";  // string? |  (optional) 
            var platform = "platform_example";  // string? |  (optional) 
            var source = "source_example";  // string? |  (optional) 
            var limit = 10;  // int? | Cap on returned rows. Lower than the posting listing's 100 because each row triggers a social account lookup. (optional)  (default to 10)

            try
            {
                // Get top accounts by inbox volume
                GetInboxTopAccounts200Response result = apiInstance.GetInboxTopAccounts(fromDate, toDate, profileId, platform, source, limit);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxTopAccounts: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetInboxTopAccountsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get top accounts by inbox volume
    ApiResponse<GetInboxTopAccounts200Response> response = apiInstance.GetInboxTopAccountsWithHttpInfo(fromDate, toDate, profileId, platform, source, limit);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxTopAccountsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fromDate** | **DateOnly** |  |  |
| **toDate** | **DateOnly?** |  | [optional]  |
| **profileId** | **string?** |  | [optional]  |
| **platform** | **string?** |  | [optional]  |
| **source** | **string?** |  | [optional]  |
| **limit** | **int?** | Cap on returned rows. Lower than the posting listing&#39;s 100 because each row triggers a social account lookup. | [optional] [default to 10] |

### Return type

[**GetInboxTopAccounts200Response**](GetInboxTopAccounts200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Top accounts leaderboard |  -  |
| **400** | Validation error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **500** | Internal server error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getinboxvolume"></a>
# **GetInboxVolume**
> GetInboxVolume200Response GetInboxVolume (DateOnly fromDate, DateOnly? toDate = null, string? profileId = null, string? platform = null, string? accountId = null, string? source = null)

Get inbox messaging volume

Daily inbox messaging volume + breakdowns. Folds the raw messaging events into three projections so the client can render the volume chart, KPI strip, and per-platform stacked bar from a single call. Max date range is 365 days. 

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
    public class GetInboxVolumeExample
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
            var apiInstance = new InboxAnalyticsApi(httpClient, config, httpClientHandler);
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly | Inclusive lower bound (YYYY-MM-DD). Required.
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Inclusive upper bound (YYYY-MM-DD). Defaults to today. (optional) 
            var profileId = "profileId_example";  // string? |  (optional) 
            var platform = "platform_example";  // string? | Filter by single platform (facebook, instagram, twitter, etc.). (optional) 
            var accountId = "accountId_example";  // string? |  (optional) 
            var source = "source_example";  // string? | Filter by metadata.source lineage (human, workflow, sequence, broadcast, comment_automation, api, contact, platform). (optional) 

            try
            {
                // Get inbox messaging volume
                GetInboxVolume200Response result = apiInstance.GetInboxVolume(fromDate, toDate, profileId, platform, accountId, source);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxVolume: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetInboxVolumeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get inbox messaging volume
    ApiResponse<GetInboxVolume200Response> response = apiInstance.GetInboxVolumeWithHttpInfo(fromDate, toDate, profileId, platform, accountId, source);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboxAnalyticsApi.GetInboxVolumeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fromDate** | **DateOnly** | Inclusive lower bound (YYYY-MM-DD). Required. |  |
| **toDate** | **DateOnly?** | Inclusive upper bound (YYYY-MM-DD). Defaults to today. | [optional]  |
| **profileId** | **string?** |  | [optional]  |
| **platform** | **string?** | Filter by single platform (facebook, instagram, twitter, etc.). | [optional]  |
| **accountId** | **string?** |  | [optional]  |
| **source** | **string?** | Filter by metadata.source lineage (human, workflow, sequence, broadcast, comment_automation, api, contact, platform). | [optional]  |

### Return type

[**GetInboxVolume200Response**](GetInboxVolume200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Volume breakdown |  -  |
| **400** | Validation error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **500** | Internal server error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listinboxconversationanalytics"></a>
# **ListInboxConversationAnalytics**
> ListInboxConversationAnalytics200Response ListInboxConversationAnalytics (DateOnly fromDate, DateOnly? toDate = null, string? profileId = null, string? platform = null, string? accountId = null, string? source = null, int? limit = null, int? page = null, string? sortBy = null, string? order = null)

List conversation analytics

Per-conversation listing with per-row totals + first/last message timestamps. The inbox analog of GET /v1/analytics (posts listing): same filter shape, same pagination, same sort/order semantics. Use as the entry point for the per-conversation analytics drawer at /v1/analytics/inbox/conversations/{conversationId}.  Rows are enriched with the conversation's participant info (`participantName`, `participantUsername`, `participantPicture`) and last-message preview by joining the Conversation document scoped to the caller's team. Max date range is 365 days. 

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
    public class ListInboxConversationAnalyticsExample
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
            var apiInstance = new InboxAnalyticsApi(httpClient, config, httpClientHandler);
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly | 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? |  (optional) 
            var profileId = "profileId_example";  // string? |  (optional) 
            var platform = "platform_example";  // string? |  (optional) 
            var accountId = "accountId_example";  // string? |  (optional) 
            var source = "source_example";  // string? |  (optional) 
            var limit = 50;  // int? |  (optional)  (default to 50)
            var page = 1;  // int? |  (optional)  (default to 1)
            var sortBy = "lastMessageAt";  // string? |  (optional)  (default to lastMessageAt)
            var order = "asc";  // string? |  (optional)  (default to desc)

            try
            {
                // List conversation analytics
                ListInboxConversationAnalytics200Response result = apiInstance.ListInboxConversationAnalytics(fromDate, toDate, profileId, platform, accountId, source, limit, page, sortBy, order);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling InboxAnalyticsApi.ListInboxConversationAnalytics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListInboxConversationAnalyticsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List conversation analytics
    ApiResponse<ListInboxConversationAnalytics200Response> response = apiInstance.ListInboxConversationAnalyticsWithHttpInfo(fromDate, toDate, profileId, platform, accountId, source, limit, page, sortBy, order);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling InboxAnalyticsApi.ListInboxConversationAnalyticsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **fromDate** | **DateOnly** |  |  |
| **toDate** | **DateOnly?** |  | [optional]  |
| **profileId** | **string?** |  | [optional]  |
| **platform** | **string?** |  | [optional]  |
| **accountId** | **string?** |  | [optional]  |
| **source** | **string?** |  | [optional]  |
| **limit** | **int?** |  | [optional] [default to 50] |
| **page** | **int?** |  | [optional] [default to 1] |
| **sortBy** | **string?** |  | [optional] [default to lastMessageAt] |
| **order** | **string?** |  | [optional] [default to desc] |

### Return type

[**ListInboxConversationAnalytics200Response**](ListInboxConversationAnalytics200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Paginated conversation analytics list |  -  |
| **400** | Validation error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **500** | Internal server error |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

