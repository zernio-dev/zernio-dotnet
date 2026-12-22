# Zernio.Api.ChangelogApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ListChangelog**](ChangelogApi.md#listchangelog) | **GET** /v1/changelog | List API changelog entries |

<a id="listchangelog"></a>
# **ListChangelog**
> ListChangelog200Response ListChangelog (string? type = null, string? impact = null, string? platform = null, DateTime? before = null, DateTime? cursor = null, int? limit = null)

List API changelog entries

The API changelog, newest first. No API key needed; one address may make 120 requests a minute.  Each entry is what the `api.changelog.published` webhook delivered:  - `message`: the announcement - `impact`: its impact on existing integrations - `changes`: the deterministic diff of the OpenAPI spec (operations and schemas added, removed and modified) for automation to act on  Page with `before` set to the previous page's `nextCursor`. 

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
    public class ListChangelogExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new ChangelogApi(httpClient, config, httpClientHandler);
            var type = "new_feature";  // string? | Only entries of this type. (optional) 
            var impact = "none";  // string? | Only entries with this impact. `action_required` lists the changes an integration may need to act on. (optional) 
            var platform = whatsapp;  // string? | Only entries tagged with this platform or area slug (see `platforms` on the entry). One slug per request. (optional) 
            var before = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Only entries published strictly before this instant. Pass the previous page's `nextCursor`. (optional) 
            var cursor = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Same as `before`, for clients that send `nextCursor` back as `cursor`. `before` wins when both are set. (optional) 
            var limit = 20;  // int? |  (optional)  (default to 20)

            try
            {
                // List API changelog entries
                ListChangelog200Response result = apiInstance.ListChangelog(type, impact, platform, before, cursor, limit);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ChangelogApi.ListChangelog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListChangelogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List API changelog entries
    ApiResponse<ListChangelog200Response> response = apiInstance.ListChangelogWithHttpInfo(type, impact, platform, before, cursor, limit);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ChangelogApi.ListChangelogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **type** | **string?** | Only entries of this type. | [optional]  |
| **impact** | **string?** | Only entries with this impact. &#x60;action_required&#x60; lists the changes an integration may need to act on. | [optional]  |
| **platform** | **string?** | Only entries tagged with this platform or area slug (see &#x60;platforms&#x60; on the entry). One slug per request. | [optional]  |
| **before** | **DateTime?** | Only entries published strictly before this instant. Pass the previous page&#39;s &#x60;nextCursor&#x60;. | [optional]  |
| **cursor** | **DateTime?** | Same as &#x60;before&#x60;, for clients that send &#x60;nextCursor&#x60; back as &#x60;cursor&#x60;. &#x60;before&#x60; wins when both are set. | [optional]  |
| **limit** | **int?** |  | [optional] [default to 20] |

### Return type

[**ListChangelog200Response**](ListChangelog200Response.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Changelog entries |  -  |
| **400** | Invalid request |  -  |
| **429** | The connected account&#39;s upstream platform quota is exhausted. Behavior per platform:  - **Reddit:** rate-limits per connected Reddit user (1000 requests per 10-minute window), shared by every operation on that account. Retry after the window resets; repeated calls while exhausted do not succeed and keep the budget spent. - **Google Ads:** writes and reports run on one developer token shared by every Google Ads account on Zernio. It holds Standard access (no daily operations cap), so this only happens when Google throttles the token or your ad account. - **Google Ads envelope:** &#x60;code: rate_limited&#x60;, &#x60;platform: google&#x60;, &#x60;details.quotaScope: DEVELOPER&#x60; (&#x60;ACCOUNT&#x60; when it is your own ad account&#39;s quota), &#x60;details.resetsAt&#x60; (ISO instant when Google accepts requests again) and &#x60;Retry-After&#x60; counting down to it. Retrying earlier cannot succeed. - **YouTube Analytics:** reads (channel-insights, demographics, daily-views, video-retention, metrics/insights) use the \&quot;Queries per day\&quot; quota of the Google Cloud project the account is connected through, shared with other Zernio customers. Resets at midnight Pacific Time. - **YouTube Analytics answers:** no 429 for that quota. With a saved copy of the report you get 200 with that copy; without one, 503 below. - **YouTube Analytics envelope:** &#x60;503&#x60; with &#x60;code: temporarily_unavailable&#x60;, &#x60;platform: google&#x60;, &#x60;details.quotaExhausted: true&#x60;, &#x60;details.quotaScope: DEVELOPER&#x60;, &#x60;details.resetsAt&#x60; and &#x60;Retry-After&#x60; counting down to midnight Pacific (60 seconds for Google&#39;s per-minute throttle). Retrying earlier cannot succeed. - **Meta ads:** every Meta throttle (codes 4, 17, 32, 613 and business-use-case codes 80000-80014) returns 429 &#x60;rate_limited&#x60;, even when Meta answers HTTP 400. &#x60;Retry-After&#x60; comes from Meta&#39;s &#x60;x-business-use-case-usage&#x60; estimate when sent, else Meta&#39;s 60-second minimum (30 seconds for the one-write-per-30-seconds limit on one object). - **Pinterest ads:** limits per user and app, per category (ads_read, ads_write, ads_analytics). &#x60;Retry-After&#x60; comes from Pinterest&#39;s &#x60;x-ratelimit-reset&#x60; when sent, otherwise 60 seconds. - **TikTok ads:** limits per app and per endpoint (per second, minute and day), answering overage with code 40100 or code 40002 &#x60;OVER_QPS_LIMIT&#x60;. Both return 429 &#x60;rate_limited&#x60; with &#x60;platform: tiktok&#x60; and &#x60;Retry-After: 10&#x60;. Space out bulk reads (e.g. one ad at a time per advertiser) instead of retrying at once. - **Inbox comment writes:** a platform &#x60;429&#x60; on a reply, edit, hide, unhide, pin, unpin, like, unlike or YouTube moderation (such as TikTok&#39;s on pins) returns 429 &#x60;rate_limited&#x60; with &#x60;Retry-After&#x60; (the platform&#39;s value when sent, else the platform default). - **Meta and Threads comment writes:** Meta&#39;s rate-limit codes (4, 17, 32, 613, 80000-80014 and Threads 80016) return the same 429, even when Meta answers HTTP 400 or 403. - **YouTube comments and likes:** YouTube refuses a spent daily quota with a 403. Reading one post&#39;s comments, replies, deletes, moderation and video likes return it as 429 &#x60;rate_limited&#x60; with &#x60;platform: youtube&#x60;, &#x60;details.quotaExhausted: true&#x60;, &#x60;details.resetsAt&#x60; and &#x60;Retry-After&#x60; counting down to midnight Pacific.  **TikTok Smart+ review read** (&#x60;GET /v1/ads/{adId}/tiktok-smart-plus-review&#x60;) has its own stricter TikTok quota. After an overage, Zernio answers 429 for that advertiser and connection without calling TikTok for about 60 seconds, then 120, up to 240 while TikTok keeps refusing, each with up to 10% random jitter.  A successful call holds nothing back; the next overage pauses about 60 seconds again. &#x60;Retry-After&#x60; is the time left. The advertiser-wide read (&#x60;GET /v1/ads/tiktok-smart-plus-reviews&#x60;) answers 200 with &#x60;retryAfterSeconds&#x60; and &#x60;refreshState&#x60; instead. Keep one request in flight per advertiser there.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers.  |  * Retry-After - Seconds to wait before sending the request again. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

