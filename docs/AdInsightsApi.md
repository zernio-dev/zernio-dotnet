# Zernio.Api.AdInsightsApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CreateAdInsightsReport**](AdInsightsApi.md#createadinsightsreport) | **POST** /v1/ads/insights/reports | Submit async insights report |
| [**GenerateKeywordHistoricalMetrics**](AdInsightsApi.md#generatekeywordhistoricalmetrics) | **POST** /v1/ads/keywords/historical-metrics | Get historical keyword metrics |
| [**GenerateKeywordIdeas**](AdInsightsApi.md#generatekeywordideas) | **POST** /v1/ads/keywords/ideas | Generate keyword ideas |
| [**GetAdAnalytics**](AdInsightsApi.md#getadanalytics) | **GET** /v1/ads/{adId}/analytics | Get ad analytics |
| [**GetAdInsightsReport**](AdInsightsApi.md#getadinsightsreport) | **GET** /v1/ads/insights/reports/{reportRunId} | Poll an async insights report run |
| [**GetAdsSearchTerms**](AdInsightsApi.md#getadssearchterms) | **GET** /v1/ads/search-terms | Search terms report |
| [**GetCampaignAnalytics**](AdInsightsApi.md#getcampaignanalytics) | **GET** /v1/ads/campaigns/{campaignId}/analytics | Get campaign analytics |
| [**GetTikTokSmartPlusMaterialReport**](AdInsightsApi.md#gettiktoksmartplusmaterialreport) | **GET** /v1/ads/tiktok-smart-plus-materials | Per-creative performance inside TikTok Smart+ ads |
| [**ListLocalServicesLeadConversations**](AdInsightsApi.md#listlocalservicesleadconversations) | **GET** /v1/ads/local-services/leads/{leadId}/conversations | List lead conversations |
| [**ListLocalServicesLeads**](AdInsightsApi.md#listlocalservicesleads) | **GET** /v1/ads/local-services/leads | Google Local Services Ads leads |
| [**QueryAdInsights**](AdInsightsApi.md#queryadinsights) | **GET** /v1/ads/insights | Flexible live insights query |

<a id="createadinsightsreport"></a>
# **CreateAdInsightsReport**
> CreateAdInsightsReport202Response CreateAdInsightsReport (CreateAdInsightsReportRequest createAdInsightsReportRequest)

Submit async insights report

Starts a background Meta insights report for long date ranges or large accounts where a live query would be too slow.  Same query surface as GET /v1/ads/insights, but in the JSON body; Meta processes the report server-side, which is the right choice for long ranges or large accounts where the sync query is slow or rate-limited. Returns a `reportRunId` to poll via GET /v1/ads/insights/reports/{reportRunId}. 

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
    public class CreateAdInsightsReportExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var createAdInsightsReportRequest = new CreateAdInsightsReportRequest(); // CreateAdInsightsReportRequest | 

            try
            {
                // Submit async insights report
                CreateAdInsightsReport202Response result = apiInstance.CreateAdInsightsReport(createAdInsightsReportRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.CreateAdInsightsReport: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateAdInsightsReportWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Submit async insights report
    ApiResponse<CreateAdInsightsReport202Response> response = apiInstance.CreateAdInsightsReportWithHttpInfo(createAdInsightsReportRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.CreateAdInsightsReportWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createAdInsightsReportRequest** | [**CreateAdInsightsReportRequest**](CreateAdInsightsReportRequest.md) |  |  |

### Return type

[**CreateAdInsightsReport202Response**](CreateAdInsightsReport202Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Report run submitted |  -  |
| **400** | Invalid input, or Meta rejected the report parameters |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (code &#x60;ads_addon_required&#x60;). Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **429** | Meta throttled the request (code &#x60;rate_limited&#x60;, &#x60;platform: meta&#x60;). Every Meta throttle returns 429 here, even when Meta itself answers HTTP 400:  - 4, 17 and 32: app, user and page request limits - 613: per-object call limits - 80000-80014: business-use-case limits per ad account or business (e.g. 80000 ads insights, 80003 custom audiences, 80004 ads management, 80014 catalog batch)  Wait &#x60;Retry-After&#x60; seconds before retrying: Meta&#39;s &#x60;x-business-use-case-usage&#x60; estimate when sent, otherwise Meta&#39;s documented 60-second minimum. Business-use-case limits are scoped to one ad account, so other ad accounts are not affected.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers.  |  * Retry-After - Seconds to wait before sending the request again. <br>  |
| **501** | Only supported on Meta (facebook/instagram) |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="generatekeywordhistoricalmetrics"></a>
# **GenerateKeywordHistoricalMetrics**
> GenerateKeywordHistoricalMetrics200Response GenerateKeywordHistoricalMetrics (GenerateKeywordHistoricalMetricsRequest generateKeywordHistoricalMetricsRequest)

Get historical keyword metrics

Gets historical search volume, competition and bid ranges for up to 1,000 keywords from Google Keyword Planner.  Google Ads only. Runs Keyword Planner's generateKeywordHistoricalMetrics for up to 1,000 exact keywords: historical search volume, competition and top-of-page bid ranges, plus averageCpcMicros when includeAverageCpc is set. Rows come back verbatim; counters are int64s encoded as strings, bid/CPC values are micros of the account currency. 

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
    public class GenerateKeywordHistoricalMetricsExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var generateKeywordHistoricalMetricsRequest = new GenerateKeywordHistoricalMetricsRequest(); // GenerateKeywordHistoricalMetricsRequest | 

            try
            {
                // Get historical keyword metrics
                GenerateKeywordHistoricalMetrics200Response result = apiInstance.GenerateKeywordHistoricalMetrics(generateKeywordHistoricalMetricsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.GenerateKeywordHistoricalMetrics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GenerateKeywordHistoricalMetricsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get historical keyword metrics
    ApiResponse<GenerateKeywordHistoricalMetrics200Response> response = apiInstance.GenerateKeywordHistoricalMetricsWithHttpInfo(generateKeywordHistoricalMetricsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.GenerateKeywordHistoricalMetricsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **generateKeywordHistoricalMetricsRequest** | [**GenerateKeywordHistoricalMetricsRequest**](GenerateKeywordHistoricalMetricsRequest.md) |  |  |

### Return type

[**GenerateKeywordHistoricalMetrics200Response**](GenerateKeywordHistoricalMetrics200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Historical metric rows (raw Keyword Planner shape) |  -  |
| **400** | Invalid input, or Google rejected the request; the message carries Google&#39;s error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Code &#x60;ad_account_not_selected&#x60;. The connection has selected ad accounts (its ad-account scope, set with the dashboard picker or GET /v1/connect/{platform}/ads with adAccountIds) and the targeted ad account is not among them. The connection may not act on it, even though its token can reach it.  &#x60;details&#x60; carries &#x60;accountId&#x60; (the connection), &#x60;adAccountId&#x60; (the refused ad account) and &#x60;selectedAdAccountIds&#x60;.  Fix: add the ad account to the selection (adAccountIds replaces the whole selection, so pass the ids already selected plus this one) or use a connection that has it selected. Connections without a selection keep reaching every ad account their token can manage.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **422** | Code &#x60;ads_connection_required&#x60;: the ads connection cannot reach the ad network. For example a TikTok or X account has no Ads token, a Snapchat connection only sends conversions, or the Google user behind a Google Ads connection reaches no enabled customer account.  Reconnect it with GET /v1/connect/{platform}/ads, then retry.  |  -  |
| **429** | Zernio Google Ads burst limit (15 requests per minute per connected account, 120 per minute per user) or a Google rate limit reached; the message says which and when to retry.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  -  |
| **501** | Only supported on Google Ads |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="generatekeywordideas"></a>
# **GenerateKeywordIdeas**
> GenerateKeywordIdeas200Response GenerateKeywordIdeas (GenerateKeywordIdeasRequest generateKeywordIdeasRequest)

Generate keyword ideas

Suggests new keywords from seed keywords or a website using Google Keyword Planner, with search volume, competition and bid estimates.  Google Ads only. Runs Keyword Planner's generateKeywordIdeas from seed keywords, a seed URL, or both, returning idea rows verbatim (avgMonthlySearches, competition, competitionIndex, top-of-page bid micros, monthlySearchVolumes). Counters are int64s encoded as strings; bid values are micros of the account currency. Omitting `countries` targets worldwide. 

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
    public class GenerateKeywordIdeasExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var generateKeywordIdeasRequest = new GenerateKeywordIdeasRequest(); // GenerateKeywordIdeasRequest | 

            try
            {
                // Generate keyword ideas
                GenerateKeywordIdeas200Response result = apiInstance.GenerateKeywordIdeas(generateKeywordIdeasRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.GenerateKeywordIdeas: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GenerateKeywordIdeasWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Generate keyword ideas
    ApiResponse<GenerateKeywordIdeas200Response> response = apiInstance.GenerateKeywordIdeasWithHttpInfo(generateKeywordIdeasRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.GenerateKeywordIdeasWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **generateKeywordIdeasRequest** | [**GenerateKeywordIdeasRequest**](GenerateKeywordIdeasRequest.md) |  |  |

### Return type

[**GenerateKeywordIdeas200Response**](GenerateKeywordIdeas200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Keyword idea rows (raw Keyword Planner shape) |  -  |
| **400** | Invalid input, or Google rejected the request; the message carries Google&#39;s error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Code &#x60;ad_account_not_selected&#x60;. The connection has selected ad accounts (its ad-account scope, set with the dashboard picker or GET /v1/connect/{platform}/ads with adAccountIds) and the targeted ad account is not among them. The connection may not act on it, even though its token can reach it.  &#x60;details&#x60; carries &#x60;accountId&#x60; (the connection), &#x60;adAccountId&#x60; (the refused ad account) and &#x60;selectedAdAccountIds&#x60;.  Fix: add the ad account to the selection (adAccountIds replaces the whole selection, so pass the ids already selected plus this one) or use a connection that has it selected. Connections without a selection keep reaching every ad account their token can manage.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **422** | Code &#x60;ads_connection_required&#x60;: the ads connection cannot reach the ad network. For example a TikTok or X account has no Ads token, a Snapchat connection only sends conversions, or the Google user behind a Google Ads connection reaches no enabled customer account.  Reconnect it with GET /v1/connect/{platform}/ads, then retry.  |  -  |
| **429** | Zernio Google Ads burst limit (15 requests per minute per connected account, 120 per minute per user) or a Google rate limit reached; the message says which and when to retry.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  -  |
| **501** | Only supported on Google Ads |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getadanalytics"></a>
# **GetAdAnalytics**
> AdAnalyticsResponse GetAdAnalytics (string adId, DateOnly? fromDate = null, DateOnly? toDate = null, string? breakdowns = null)

Get ad analytics

Returns one ad's performance summary and daily timeline, with optional audience breakdowns on Meta, TikTok and LinkedIn.  It includes summary metrics, a daily timeline over the requested date range, and optional demographic breakdowns (Meta, TikTok and LinkedIn only). If no date range is provided, defaults to the last 90 days. Date range is capped at 730 days max.  ### History  When an ad account connects, Zernio imports its last 90 days of metrics.  - `summary` and `daily` come from those synced metrics, so they hold no data for days before that. - Breakdowns are read live from the platform over the requested range, so they are not limited by the import.  When the ad belongs to an ad account on Meta, Google, Microsoft, Pinterest, LinkedIn, Snapchat, Reddit, X, TikTok or OpenAI, a range reaching further back answers `202` with `backfillPending: true` and the covered part, while the older days are imported in the background. Repeat the request until it returns 200.  How far back: 730 days on Meta, Google, Microsoft, Pinterest, LinkedIn and Snapchat, 400 on Reddit and X, 365 on TikTok and 360 on OpenAI. Other platforms never return `202`.  The newer way to read this is `GET /v1/metrics/ads`, which reads up to 100 ads in one request, or one ad day by day with `granularity=day`. 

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
    public class GetAdAnalyticsExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var adId = "adId_example";  // string | The Zernio ad id (`_id` in `GET /v1/ads`). A platform's own ad id is refused: `GET /v1/ads?platformAdId=...` returns the ad with its `_id`.
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Start of date range (YYYY-MM-DD). Defaults to 90 days ago. (optional) 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? | End of date range (YYYY-MM-DD). Defaults to today. Max 730-day range. (optional) 
            var breakdowns = "breakdowns_example";  // string? | Comma-separated breakdown dimensions.  - **Meta**: age, gender, country, publisher_platform, device_platform, region, platform_position, impression_device, video_asset, image_asset, body_asset, title_asset. - **TikTok**: gender, age, country (or country_code), publisher_platform (or platform), ac, language, placement. TikTok serves at most 365 days per breakdown, so a longer range is read over its last 365 days and `analytics.breakdownsRange` says which window. - **LinkedIn** (firmographics): job_title, job_function, seniority, industry, company, company_size, country, region. Rows carry the raw pivot `value` plus a resolved `name`. Data is aggregated over the whole range, delayed 12-24h, and omits segments with fewer than 3 events.  **Errors:**  - A known dimension the platform cannot break down by is listed in `analytics.unsupportedBreakdowns` instead of being dropped (with guidance in `analytics.breakdownHints` where there is an alternative); the rest of the response is unchanged. - An unknown name returns 400. - A TikTok dimension that fails is listed in `analytics.breakdownErrors` and the response stays 200. - Metrics TikTok refuses for a dimension are listed in `analytics.breakdownDroppedMetrics`, and the row values derived from them are null.  (optional) 

            try
            {
                // Get ad analytics
                AdAnalyticsResponse result = apiInstance.GetAdAnalytics(adId, fromDate, toDate, breakdowns);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.GetAdAnalytics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAdAnalyticsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get ad analytics
    ApiResponse<AdAnalyticsResponse> response = apiInstance.GetAdAnalyticsWithHttpInfo(adId, fromDate, toDate, breakdowns);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.GetAdAnalyticsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **adId** | **string** | The Zernio ad id (&#x60;_id&#x60; in &#x60;GET /v1/ads&#x60;). A platform&#39;s own ad id is refused: &#x60;GET /v1/ads?platformAdId&#x3D;...&#x60; returns the ad with its &#x60;_id&#x60;. |  |
| **fromDate** | **DateOnly?** | Start of date range (YYYY-MM-DD). Defaults to 90 days ago. | [optional]  |
| **toDate** | **DateOnly?** | End of date range (YYYY-MM-DD). Defaults to today. Max 730-day range. | [optional]  |
| **breakdowns** | **string?** | Comma-separated breakdown dimensions.  - **Meta**: age, gender, country, publisher_platform, device_platform, region, platform_position, impression_device, video_asset, image_asset, body_asset, title_asset. - **TikTok**: gender, age, country (or country_code), publisher_platform (or platform), ac, language, placement. TikTok serves at most 365 days per breakdown, so a longer range is read over its last 365 days and &#x60;analytics.breakdownsRange&#x60; says which window. - **LinkedIn** (firmographics): job_title, job_function, seniority, industry, company, company_size, country, region. Rows carry the raw pivot &#x60;value&#x60; plus a resolved &#x60;name&#x60;. Data is aggregated over the whole range, delayed 12-24h, and omits segments with fewer than 3 events.  **Errors:**  - A known dimension the platform cannot break down by is listed in &#x60;analytics.unsupportedBreakdowns&#x60; instead of being dropped (with guidance in &#x60;analytics.breakdownHints&#x60; where there is an alternative); the rest of the response is unchanged. - An unknown name returns 400. - A TikTok dimension that fails is listed in &#x60;analytics.breakdownErrors&#x60; and the response stays 200. - Metrics TikTok refuses for a dimension are listed in &#x60;analytics.breakdownDroppedMetrics&#x60;, and the row values derived from them are null.  | [optional]  |

### Return type

[**AdAnalyticsResponse**](AdAnalyticsResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Ad analytics |  -  |
| **202** | Meta only. Historical data is incomplete and backfill remains pending. |  * Retry-After -  <br>  |
| **400** | Invalid parameter (e.g. an unknown &#x60;breakdowns&#x60; dimension). The message lists the offending value(s) and the supported set. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required. Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | Several active connections on the API key&#39;s profiles reach the ad account of this ad (code &#x60;ambiguous_account&#x60;), so the connection to act with is ambiguous. Keep one of them connected or move the others to a profile this key cannot access. |  -  |
| **429** | A limit on your request rate was reached. &#x60;details.scope&#x60; says which one:  - absent: your plan&#39;s API limit. - &#x60;campaign-analytics&#x60;, &#x60;ad-analytics&#x60;, &#x60;ads-listings&#x60;, &#x60;post-analytics&#x60; or &#x60;account-insights&#x60;: the team&#39;s analytics read cap for that group, on a 30-second sliding window. - &#x60;account_route&#x60;: 120 reads per hour of one account on one analytics endpoint that calls the platform live.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getadinsightsreport"></a>
# **GetAdInsightsReport**
> GetAdInsightsReport200Response GetAdInsightsReport (string reportRunId, string accountId, int? limit = null, string? after = null)

Poll an async insights report run

Checks progress of a background Meta insights report and returns its results once it has finished.  Status and results for a report run created via POST /v1/ads/insights/reports. While the job runs, returns `status` and `percentCompletion`. Once `status` is \"Job Completed\" the response also carries a `data` page, cursor-paginated via `limit` / `after`. 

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
    public class GetAdInsightsReportExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var reportRunId = "reportRunId_example";  // string | 
            var accountId = "accountId_example";  // string | Zernio SocialAccount id used to resolve the Meta token (must be the same connection that created the run).
            var limit = 25;  // int? |  (optional)  (default to 25)
            var after = "after_example";  // string? |  (optional) 

            try
            {
                // Poll an async insights report run
                GetAdInsightsReport200Response result = apiInstance.GetAdInsightsReport(reportRunId, accountId, limit, after);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.GetAdInsightsReport: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAdInsightsReportWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Poll an async insights report run
    ApiResponse<GetAdInsightsReport200Response> response = apiInstance.GetAdInsightsReportWithHttpInfo(reportRunId, accountId, limit, after);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.GetAdInsightsReportWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **reportRunId** | **string** |  |  |
| **accountId** | **string** | Zernio SocialAccount id used to resolve the Meta token (must be the same connection that created the run). |  |
| **limit** | **int?** |  | [optional] [default to 25] |
| **after** | **string?** |  | [optional]  |

### Return type

[**GetAdInsightsReport200Response**](GetAdInsightsReport200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Report run status (plus results when completed) |  -  |
| **400** | Invalid input, or the report run is not readable with this account&#39;s token |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (code &#x60;ads_addon_required&#x60;). Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **429** | Meta throttled the request (code &#x60;rate_limited&#x60;, &#x60;platform: meta&#x60;). Every Meta throttle returns 429 here, even when Meta itself answers HTTP 400:  - 4, 17 and 32: app, user and page request limits - 613: per-object call limits - 80000-80014: business-use-case limits per ad account or business (e.g. 80000 ads insights, 80003 custom audiences, 80004 ads management, 80014 catalog batch)  Wait &#x60;Retry-After&#x60; seconds before retrying: Meta&#39;s &#x60;x-business-use-case-usage&#x60; estimate when sent, otherwise Meta&#39;s documented 60-second minimum. Business-use-case limits are scoped to one ad account, so other ad accounts are not affected.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers.  |  * Retry-After - Seconds to wait before sending the request again. <br>  |
| **501** | Only supported on Meta (facebook/instagram) |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getadssearchterms"></a>
# **GetAdsSearchTerms**
> GetAdsSearchTerms200Response GetAdsSearchTerms (string accountId, string? adAccountId = null, string? customerId = null, DateOnly? fromDate = null, DateOnly? toDate = null, string? campaignId = null, string? adSetId = null, string? adGroupId = null, string? pageToken = null)

Search terms report

Shows the actual searches that triggered your Google Ads or Apple Ads ads, with spend and results, so you can spot wasted spend and add negative keywords.  Each row is a search query with its matched-keyword status and spend metrics: the raw material for wasted-spend analysis and negative-keyword lists.  Both networks default to the last 30 days.  ### Google Ads  - Reads Google's `search_term_view`, cached for the quota window. - Rows are ordered by cost, descending. - Draws on the shared Google Ads operations budget.  The response carries `cachedAt` and `stale`, set when a quota-exhausted call falls back to the last-good copy instead of a live read.  ### Apple Ads  On an Apple Ads connection the rows are App Store searches from Apple's search term report, read live per campaign and returned in one page: `cachedAt` is null, `stale` false and `paging.nextPageToken` null. `adAccountId` is required.  - `status` is `ADDED` when the keyword that matched the search is the term itself, otherwise `NONE`. - `matchSource` is `TARGETED` (a keyword) or `AUTO` (Search Match). - `clicks` are taps and `conversions` installs. - Apple groups searches too rare to show into a row with no `searchTerm`. 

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
    public class GetAdsSearchTermsExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | Google Ads or Apple Ads SocialAccount id.
            var adAccountId = "adAccountId_example";  // string? | Platform ad account ID: the Google customer ID (digits only), which defaults to the account's connected customer, or the Apple Ads ad account ID, required on Apple Ads. (optional) 
            var customerId = "customerId_example";  // string? | Alias of adAccountId, kept for existing callers (optional) 
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Defaults to 30 days ago. (optional) 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Defaults to today. (optional) 
            var campaignId = "campaignId_example";  // string? | Numeric campaign id filter. (optional) 
            var adSetId = "adSetId_example";  // string? | Platform ad set ID (the ad group). Same value as adSetId on listAdKeywords and /ad-sets/{adSetId}/assets. (optional) 
            var adGroupId = "adGroupId_example";  // string? | Alias of adSetId, kept for existing callers. (optional) 
            var pageToken = "pageToken_example";  // string? | Cursor from paging.nextPageToken of the previous page. (optional) 

            try
            {
                // Search terms report
                GetAdsSearchTerms200Response result = apiInstance.GetAdsSearchTerms(accountId, adAccountId, customerId, fromDate, toDate, campaignId, adSetId, adGroupId, pageToken);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.GetAdsSearchTerms: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAdsSearchTermsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search terms report
    ApiResponse<GetAdsSearchTerms200Response> response = apiInstance.GetAdsSearchTermsWithHttpInfo(accountId, adAccountId, customerId, fromDate, toDate, campaignId, adSetId, adGroupId, pageToken);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.GetAdsSearchTermsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | Google Ads or Apple Ads SocialAccount id. |  |
| **adAccountId** | **string?** | Platform ad account ID: the Google customer ID (digits only), which defaults to the account&#39;s connected customer, or the Apple Ads ad account ID, required on Apple Ads. | [optional]  |
| **customerId** | **string?** | Alias of adAccountId, kept for existing callers | [optional]  |
| **fromDate** | **DateOnly?** | Defaults to 30 days ago. | [optional]  |
| **toDate** | **DateOnly?** | Defaults to today. | [optional]  |
| **campaignId** | **string?** | Numeric campaign id filter. | [optional]  |
| **adSetId** | **string?** | Platform ad set ID (the ad group). Same value as adSetId on listAdKeywords and /ad-sets/{adSetId}/assets. | [optional]  |
| **adGroupId** | **string?** | Alias of adSetId, kept for existing callers. | [optional]  |
| **pageToken** | **string?** | Cursor from paging.nextPageToken of the previous page. | [optional]  |

### Return type

[**GetAdsSearchTerms200Response**](GetAdsSearchTerms200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Search terms |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Code &#x60;ad_account_not_selected&#x60;. The connection has selected ad accounts (its ad-account scope, set with the dashboard picker or GET /v1/connect/{platform}/ads with adAccountIds) and the targeted ad account is not among them. The connection may not act on it, even though its token can reach it.  &#x60;details&#x60; carries &#x60;accountId&#x60; (the connection), &#x60;adAccountId&#x60; (the refused ad account) and &#x60;selectedAdAccountIds&#x60;.  Fix: add the ad account to the selection (adAccountIds replaces the whole selection, so pass the ids already selected plus this one) or use a connection that has it selected. Connections without a selection keep reaching every ad account their token can manage.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **429** | Google Ads operations budget exhausted; retry later.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  -  |
| **501** | Only available on Google Ads accounts |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getcampaignanalytics"></a>
# **GetCampaignAnalytics**
> CampaignAnalyticsResponse GetCampaignAnalytics (string campaignId, string? platform = null, DateOnly? fromDate = null, DateOnly? toDate = null, string? breakdowns = null)

Get campaign analytics

Returns a campaign's performance summary and daily timeline, with optional breakdowns by age, gender and other audience dimensions.  One call returns analytics for a whole campaign:  - summary metrics - a daily timeline over the requested date range (summed across the campaign's ads) - optional demographic breakdowns  Breakdowns are fetched live from Meta, TikTok or LinkedIn at the campaign level (one call per dimension, no per-ad fan-out). So an agency dashboard gets campaign-level age/gender/placement/etc. without summing thousands of per-ad reads.  `campaignId` is the platform campaign id; pass `platform` when a campaign id could be ambiguous across platforms.  If no date range is provided, it defaults to the last 90 days. The date range is capped at 730 days max.  ### History  When an ad account connects, Zernio imports its last 90 days of metrics. `summary` and `daily` come from those synced metrics, so they hold no data for days before that.  Breakdowns and Google's impression share are read live from the platform over the requested range, so they are not limited by the import.  When the campaign belongs to an ad account on Meta, Google, Microsoft, Pinterest, LinkedIn, Snapchat, Reddit, X, TikTok or OpenAI, a range reaching further back answers `202` with `backfillPending: true` and the covered part. The older days are imported in the background; repeat the request until it returns 200.  How far back: 730 days on Meta, Google, Microsoft, Pinterest, LinkedIn and Snapchat, 400 on Reddit and X, 365 on TikTok and 360 on OpenAI. Other platforms never return `202`.  ### Google impression share  Google adds these under analytics.summary for the requested inclusive range:  - searchImpressionShare - searchBudgetLostImpressionShare - searchRankLostImpressionShare - searchTopImpressionShare - searchAbsoluteTopImpressionShare  These ratios are queried together without daily segmentation and cached for 10 minutes. Unavailable values are null. analytics.impressionShareCache reports cachedAt and stale independently of synced metrics. 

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
    public class GetCampaignAnalyticsExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var campaignId = "campaignId_example";  // string | Platform campaign id (platformCampaignId).
            var platform = "platform_example";  // string? | Disambiguate when the campaign id exists across platforms (e.g. facebook, instagram). (optional) 
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Start of date range (YYYY-MM-DD). Defaults to 90 days ago. (optional) 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? | End of date range (YYYY-MM-DD). Defaults to today. Max 730-day range. (optional) 
            var breakdowns = "breakdowns_example";  // string? | Comma-separated breakdown dimensions.  - **Meta**: age, gender, country, publisher_platform, device_platform, region, platform_position, impression_device, video_asset, image_asset, body_asset, title_asset. - **TikTok**: gender, age, country (or country_code), publisher_platform (or platform), ac, language, placement. TikTok serves at most 365 days per breakdown, so a longer range is read over its last 365 days and `analytics.breakdownsRange` says which window. - **LinkedIn** (firmographics): job_title, job_function, seniority, industry, company, company_size, country, region. Rows carry the raw pivot `value` plus a resolved `name`. Aggregated over the whole range, delayed 12-24h, omitting segments with fewer than 3 events.  **Errors and gaps:**  - A known dimension the platform cannot break down by is listed in `analytics.unsupportedBreakdowns` instead of dropped (with guidance in `analytics.breakdownHints` where an alternative exists); the rest of the response is unchanged. - An unknown name returns 400. - A TikTok dimension that fails is listed in `analytics.breakdownErrors` and the response stays 200. - Metrics TikTok refuses for a dimension are listed in `analytics.breakdownDroppedMetrics`, and row values derived from them are null.  (optional) 

            try
            {
                // Get campaign analytics
                CampaignAnalyticsResponse result = apiInstance.GetCampaignAnalytics(campaignId, platform, fromDate, toDate, breakdowns);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.GetCampaignAnalytics: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetCampaignAnalyticsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get campaign analytics
    ApiResponse<CampaignAnalyticsResponse> response = apiInstance.GetCampaignAnalyticsWithHttpInfo(campaignId, platform, fromDate, toDate, breakdowns);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.GetCampaignAnalyticsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **campaignId** | **string** | Platform campaign id (platformCampaignId). |  |
| **platform** | **string?** | Disambiguate when the campaign id exists across platforms (e.g. facebook, instagram). | [optional]  |
| **fromDate** | **DateOnly?** | Start of date range (YYYY-MM-DD). Defaults to 90 days ago. | [optional]  |
| **toDate** | **DateOnly?** | End of date range (YYYY-MM-DD). Defaults to today. Max 730-day range. | [optional]  |
| **breakdowns** | **string?** | Comma-separated breakdown dimensions.  - **Meta**: age, gender, country, publisher_platform, device_platform, region, platform_position, impression_device, video_asset, image_asset, body_asset, title_asset. - **TikTok**: gender, age, country (or country_code), publisher_platform (or platform), ac, language, placement. TikTok serves at most 365 days per breakdown, so a longer range is read over its last 365 days and &#x60;analytics.breakdownsRange&#x60; says which window. - **LinkedIn** (firmographics): job_title, job_function, seniority, industry, company, company_size, country, region. Rows carry the raw pivot &#x60;value&#x60; plus a resolved &#x60;name&#x60;. Aggregated over the whole range, delayed 12-24h, omitting segments with fewer than 3 events.  **Errors and gaps:**  - A known dimension the platform cannot break down by is listed in &#x60;analytics.unsupportedBreakdowns&#x60; instead of dropped (with guidance in &#x60;analytics.breakdownHints&#x60; where an alternative exists); the rest of the response is unchanged. - An unknown name returns 400. - A TikTok dimension that fails is listed in &#x60;analytics.breakdownErrors&#x60; and the response stays 200. - Metrics TikTok refuses for a dimension are listed in &#x60;analytics.breakdownDroppedMetrics&#x60;, and row values derived from them are null.  | [optional]  |

### Return type

[**CampaignAnalyticsResponse**](CampaignAnalyticsResponse.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Campaign analytics |  -  |
| **202** | Meta only. Historical data is incomplete and backfill remains pending. |  * Retry-After -  <br>  |
| **400** | Invalid parameter (e.g. an unknown &#x60;breakdowns&#x60; dimension). The message lists the offending value(s) and the supported set. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Forbidden. One of:  - Ads access required. Included on usage-based plans; on a legacy plan, switch to usage-based billing. - Code &#x60;ad_account_not_selected&#x60;: the connection has selected ad accounts and the ad account this request targets is not among them. &#x60;details&#x60; carries &#x60;accountId&#x60;, &#x60;adAccountId&#x60; and &#x60;selectedAdAccountIds&#x60;.  To fix &#x60;ad_account_not_selected&#x60;, add the ad account to the selection (GET /v1/connect/{platform}/ads with adAccountIds, which replaces the selection) or use a connection that has it selected.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | The team&#39;s analytics read cap was reached (&#x60;details.scope&#x60; is &#x60;campaign-analytics&#x60;), or the Google operations budget or quota is exhausted without a cached impression-share result.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="gettiktoksmartplusmaterialreport"></a>
# **GetTikTokSmartPlusMaterialReport**
> GetTikTokSmartPlusMaterialReport200Response GetTikTokSmartPlusMaterialReport (string accountId, string adAccountId, DateOnly startDate, DateOnly endDate, string? level = null, string? smartPlusAdIds = null, string? adGroupIds = null, int? page = null, int? pageSize = null)

Per-creative performance inside TikTok Smart+ ads

Breaks a Smart+ ad (or ad group) down by creative material, one row per Spark post, video or image, from TikTok's Smart+ material report. For a Spark post `tiktokItemId` is the TikTok post id.  ### Metrics  Conversion metrics are TikTok web (pixel) events. `purchases`, `purchaseValue` and `roas` come from Complete Payment, or from Place an Order (legacy ON_WEB_ORDER pixels) when that reports more; the two are never summed.  Metrics TikTok returns empty come back as null.  ### Rows  TikTok allows two dimensions per report, so rows are keyed by the Smart+ ad (`level=ad`) or by the ad group (`level=adGroup`), not both.  - At `level=ad` a row is identified by `smartPlusAdId` + `materialId`. - At `level=adGroup` a row is identified by `adGroupId` + `materialId`.  Each row appears once across all pages.  ### Sorting and paging  Rows are sorted by `spend` descending, then the Smart+ ad or ad group id, then `materialId`.  The full result is cached for 10 minutes per account, advertiser and query. So pages read within that window are consistent and `totalRows` counts distinct rows.  ### How rows are read  - When the unfiltered report fits one page (100 rows or fewer), it is served as is. - When the result spans more than one TikTok page, it is read per Smart+ ad (or ad group) listed on the advertiser, every status included. Those reads can return more rows than TikTok's unfiltered report declares, so `totalRows` can be larger than that count.  ### Short reads  Each TikTok read is checked against the row count it declares itself, and a short read is retried once.  - A shortfall of at most 2 rows (or 1% of the rows, whichever is more) is served with `missingRows` set to that number. - A larger one answers 502 instead of a short result. 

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
    public class GetTikTokSmartPlusMaterialReportExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | A tiktok or tiktokads account ID
            var adAccountId = "adAccountId_example";  // string | TikTok advertiser ID
            var startDate = DateOnly.Parse("2013-10-20");  // DateOnly | YYYY-MM-DD, in the advertiser's time zone
            var endDate = DateOnly.Parse("2013-10-20");  // DateOnly | YYYY-MM-DD, on or after startDate
            var level = "ad";  // string? | Key each row by Smart+ ad or by ad group (optional)  (default to ad)
            var smartPlusAdIds = "smartPlusAdIds_example";  // string? | Comma-separated Smart+ ad ids to filter by (up to 100) (optional) 
            var adGroupIds = "adGroupIds_example";  // string? | Comma-separated ad group ids to filter by (up to 100) (optional) 
            var page = 1;  // int? |  (optional)  (default to 1)
            var pageSize = 100;  // int? |  (optional)  (default to 100)

            try
            {
                // Per-creative performance inside TikTok Smart+ ads
                GetTikTokSmartPlusMaterialReport200Response result = apiInstance.GetTikTokSmartPlusMaterialReport(accountId, adAccountId, startDate, endDate, level, smartPlusAdIds, adGroupIds, page, pageSize);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.GetTikTokSmartPlusMaterialReport: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetTikTokSmartPlusMaterialReportWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Per-creative performance inside TikTok Smart+ ads
    ApiResponse<GetTikTokSmartPlusMaterialReport200Response> response = apiInstance.GetTikTokSmartPlusMaterialReportWithHttpInfo(accountId, adAccountId, startDate, endDate, level, smartPlusAdIds, adGroupIds, page, pageSize);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.GetTikTokSmartPlusMaterialReportWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | A tiktok or tiktokads account ID |  |
| **adAccountId** | **string** | TikTok advertiser ID |  |
| **startDate** | **DateOnly** | YYYY-MM-DD, in the advertiser&#39;s time zone |  |
| **endDate** | **DateOnly** | YYYY-MM-DD, on or after startDate |  |
| **level** | **string?** | Key each row by Smart+ ad or by ad group | [optional] [default to ad] |
| **smartPlusAdIds** | **string?** | Comma-separated Smart+ ad ids to filter by (up to 100) | [optional]  |
| **adGroupIds** | **string?** | Comma-separated ad group ids to filter by (up to 100) | [optional]  |
| **page** | **int?** |  | [optional] [default to 1] |
| **pageSize** | **int?** |  | [optional] [default to 100] |

### Return type

[**GetTikTokSmartPlusMaterialReport200Response**](GetTikTokSmartPlusMaterialReport200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Material rows |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | accountId is not a TikTok or TikTok Ads connection (code feature_not_available).  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **422** | The TikTok connection has no TikTok Ads token: connect TikTok Ads first (code ads_connection_required). |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **502** | Retry later. Returned when:  - more rows than the tolerance (2, or 1% of the rows) were missing from TikTok&#39;s material report after a retry (&#x60;details&#x60; carries &#x60;totalNumber&#x60;, &#x60;distinctRows&#x60; and &#x60;missingRows&#x60;); or - TikTok&#39;s Smart+ ad listing returned fewer ads than it declared (&#x60;details&#x60; carries &#x60;declaredAds&#x60;, &#x60;listedAds&#x60; and &#x60;listingTruncated&#x60;).  With &#x60;listingTruncated&#x60;, the advertiser has more than 2,000 Smart+ ads, so pass &#x60;smartPlusAdIds&#x60; or &#x60;adGroupIds&#x60;. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listlocalservicesleadconversations"></a>
# **ListLocalServicesLeadConversations**
> ListLocalServicesLeadConversations200Response ListLocalServicesLeadConversations (string leadId, string accountId, string? adAccountId = null, string? customerId = null, string? pageToken = null)

List lead conversations

Shows the calls (with recordings) and messages exchanged with one Google Local Services lead, oldest first.  Conversation entries of one Local Services lead: phone calls (duration, recording URL) and messages (text, attachment URLs), oldest first. Read live from `local_services_lead_conversation`, always scoped to a single lead. Call-recording URLs require read access on the Google Ads account. Draws on the shared Google Ads operations budget.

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
    public class ListLocalServicesLeadConversationsExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var leadId = "leadId_example";  // string | Numeric lead id from /v1/ads/local-services/leads.
            var accountId = "accountId_example";  // string | Google ads SocialAccount id.
            var adAccountId = "adAccountId_example";  // string? | Platform ad account ID (Google customer ID, digits only). Defaults to the account's connected customer. (optional) 
            var customerId = "customerId_example";  // string? | Alias of adAccountId, kept for existing callers (optional) 
            var pageToken = "pageToken_example";  // string? | Cursor from paging.nextPageToken of the previous page. (optional) 

            try
            {
                // List lead conversations
                ListLocalServicesLeadConversations200Response result = apiInstance.ListLocalServicesLeadConversations(leadId, accountId, adAccountId, customerId, pageToken);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.ListLocalServicesLeadConversations: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListLocalServicesLeadConversationsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List lead conversations
    ApiResponse<ListLocalServicesLeadConversations200Response> response = apiInstance.ListLocalServicesLeadConversationsWithHttpInfo(leadId, accountId, adAccountId, customerId, pageToken);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.ListLocalServicesLeadConversationsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **leadId** | **string** | Numeric lead id from /v1/ads/local-services/leads. |  |
| **accountId** | **string** | Google ads SocialAccount id. |  |
| **adAccountId** | **string?** | Platform ad account ID (Google customer ID, digits only). Defaults to the account&#39;s connected customer. | [optional]  |
| **customerId** | **string?** | Alias of adAccountId, kept for existing callers | [optional]  |
| **pageToken** | **string?** | Cursor from paging.nextPageToken of the previous page. | [optional]  |

### Return type

[**ListLocalServicesLeadConversations200Response**](ListLocalServicesLeadConversations200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Lead conversations |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Code &#x60;ad_account_not_selected&#x60;. The connection has selected ad accounts (its ad-account scope, set with the dashboard picker or GET /v1/connect/{platform}/ads with adAccountIds) and the targeted ad account is not among them. The connection may not act on it, even though its token can reach it.  &#x60;details&#x60; carries &#x60;accountId&#x60; (the connection), &#x60;adAccountId&#x60; (the refused ad account) and &#x60;selectedAdAccountIds&#x60;.  Fix: add the ad account to the selection (adAccountIds replaces the whole selection, so pass the ids already selected plus this one) or use a connection that has it selected. Connections without a selection keep reaching every ad account their token can manage.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **429** | Google Ads operations budget exhausted; retry later.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  -  |
| **501** | Only available on Google Ads accounts |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listlocalservicesleads"></a>
# **ListLocalServicesLeads**
> ListLocalServicesLeads200Response ListLocalServicesLeads (string accountId, string? adAccountId = null, string? customerId = null, DateOnly? fromDate = null, DateOnly? toDate = null, string? leadType = null, string? leadStatus = null, bool? chargedOnly = null, string? pageToken = null)

Google Local Services Ads leads

Lists the calls, messages and bookings your Google Local Services Ads generated, newest first.  Leads (phone calls, messages, bookings) are read live from Google's `local_services_lead` resource.  - No persistence: Google is the source of truth, and lead/credit statuses keep changing server-side. - Google never returns healthcare-category leads. - `WIPED_OUT` leads arrive with contact erased (`contact` is null). - Draws on the shared Google Ads operations budget. 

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
    public class ListLocalServicesLeadsExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | Google ads SocialAccount id.
            var adAccountId = "adAccountId_example";  // string? | Platform ad account ID (Google customer ID, digits only). Defaults to the account's connected customer. (optional) 
            var customerId = "customerId_example";  // string? | Alias of adAccountId, kept for existing callers (optional) 
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Leads created at/after this day. (optional) 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Leads created at/before this day. (optional) 
            var leadType = "PHONE_CALL";  // string? |  (optional) 
            var leadStatus = "leadStatus_example";  // string? | Google LocalServicesLeadStatus enum value (e.g. NEW, BOOKED, WIPED_OUT). (optional) 
            var chargedOnly = true;  // bool? | true = only leads Google charged for. (optional) 
            var pageToken = "pageToken_example";  // string? | Cursor from paging.nextPageToken of the previous page. (optional) 

            try
            {
                // Google Local Services Ads leads
                ListLocalServicesLeads200Response result = apiInstance.ListLocalServicesLeads(accountId, adAccountId, customerId, fromDate, toDate, leadType, leadStatus, chargedOnly, pageToken);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.ListLocalServicesLeads: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListLocalServicesLeadsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Google Local Services Ads leads
    ApiResponse<ListLocalServicesLeads200Response> response = apiInstance.ListLocalServicesLeadsWithHttpInfo(accountId, adAccountId, customerId, fromDate, toDate, leadType, leadStatus, chargedOnly, pageToken);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.ListLocalServicesLeadsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | Google ads SocialAccount id. |  |
| **adAccountId** | **string?** | Platform ad account ID (Google customer ID, digits only). Defaults to the account&#39;s connected customer. | [optional]  |
| **customerId** | **string?** | Alias of adAccountId, kept for existing callers | [optional]  |
| **fromDate** | **DateOnly?** | Leads created at/after this day. | [optional]  |
| **toDate** | **DateOnly?** | Leads created at/before this day. | [optional]  |
| **leadType** | **string?** |  | [optional]  |
| **leadStatus** | **string?** | Google LocalServicesLeadStatus enum value (e.g. NEW, BOOKED, WIPED_OUT). | [optional]  |
| **chargedOnly** | **bool?** | true &#x3D; only leads Google charged for. | [optional]  |
| **pageToken** | **string?** | Cursor from paging.nextPageToken of the previous page. | [optional]  |

### Return type

[**ListLocalServicesLeads200Response**](ListLocalServicesLeads200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Local Services leads |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Code &#x60;ad_account_not_selected&#x60;. The connection has selected ad accounts (its ad-account scope, set with the dashboard picker or GET /v1/connect/{platform}/ads with adAccountIds) and the targeted ad account is not among them. The connection may not act on it, even though its token can reach it.  &#x60;details&#x60; carries &#x60;accountId&#x60; (the connection), &#x60;adAccountId&#x60; (the refused ad account) and &#x60;selectedAdAccountIds&#x60;.  Fix: add the ad account to the selection (adAccountIds replaces the whole selection, so pass the ids already selected plus this one) or use a connection that has it selected. Connections without a selection keep reaching every ad account their token can manage.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **429** | Google Ads operations budget exhausted; retry later.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  -  |
| **501** | Only available on Google Ads accounts |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="queryadinsights"></a>
# **QueryAdInsights**
> QueryAdInsights200Response QueryAdInsights (string accountId, string? objectId = null, string? query = null, string? adAccountId = null, string? reportType = null, string? dataLevel = null, string? dimensions = null, string? metrics = null, int? page = null, int? pageSize = null, string? customerId = null, string? pageToken = null, string? level = null, string? fields = null, string? breakdowns = null, string? actionBreakdowns = null, string? actionAttributionWindows = null, string? actionReportTime = null, bool? useUnifiedAttributionSetting = null, string? filtering = null, string? datePreset = null, DateOnly? fromDate = null, DateOnly? toDate = null, string? timeIncrement = null, int? limit = null, string? after = null)

Flexible live insights query

Runs a custom performance query against Meta, Google Ads or TikTok and returns the platform's rows as is, for reports the fixed endpoints don't cover. The account's platform picks the contract.  ### Meta (facebook/instagram)  Forwards caller-chosen `fields`, `breakdowns` and `filtering` to any Meta insights node and returns Meta's rows verbatim.  - `objectId` (required) selects the node. - `level` sets row granularity.  Semantic validation is Meta's: an unknown field or invalid breakdown combination returns a 400 carrying Meta's message. For long ranges or agency-scale accounts, prefer the async variant (POST /v1/ads/insights/reports).  ### Google Ads (googleads)  Raw GAQL passthrough. Send any read-only GAQL SELECT via `query` (campaign/keyword/search-term/geo/demographic/asset/shopping resources, `change_event`, any `segments.*`). Rows come back verbatim (camelCase, counters as strings).  - Results are paged at a fixed 10,000 rows; follow `paging.nextPageToken` with `pageToken`. - `adAccountId` (alias `customerId`) is only needed when the connection has several Google Ads accounts.  Semantic validation is Google's: an invalid query returns a 400 carrying Google's message (note: selecting `segments.date` requires a finite date filter).  #### GAQL version  Queries run against Google Ads API **v25**, so write GAQL against the v25 field reference. One exception is translated for backward compatibility:  - The legacy `campaign.start_date` / `campaign.end_date` (removed by Google in v23) are rewritten to `campaign.start_date_time` / `campaign.end_date_time`. - Rows still carry `campaign.startDate` / `campaign.endDate` as `YYYY-MM-DD`. - In WHERE, `=`, `<`, `<=`, `>`, `>=`, `BETWEEN` and `IS [NOT] NULL` against a `'YYYY-MM-DD'` literal are translated; any other form returns Google's 400.  New code should select the `_date_time` fields directly.  ### TikTok (tiktok/tiktokads)  Passthrough of TikTok's synchronous report (`/report/integrated/get/`). Send:  - `adAccountId` - `dataLevel` - `dimensions` - `metrics` - `fromDate`/`toDate` (TikTok caps the span at 365 days) - optionally `filtering`, in the same `[{\"field\", \"operator\", \"value\"}]` shape as Meta (operator is TikTok's `filter_type`, e.g. `IN`; array values are JSON-encoded for TikTok)  Rows come back verbatim as `{ dimensions, metrics }` with page-number paging.  #### De-duplicated reach across a set of campaigns, ad groups or ads  Filter the set and group by `country_code` instead of the entity id. TikTok then counts each person once across the whole set and range, per country.  Example, two campaigns for a month:  `dataLevel=AUCTION_CAMPAIGN&dimensions=country_code&metrics=reach,impressions,frequency&fromDate=2026-09-01&toDate=2026-09-30&filtering=[{\"field\":\"campaign_ids\",\"operator\":\"IN\",\"value\":[\"1876574798182050\",\"1876575504573650\"]}]`  - For a set of ads use `dataLevel=AUCTION_AD` with `ad_ids`. - A filter on a finer entity than `dataLevel` (e.g. `ad_ids` at `AUCTION_CAMPAIGN`) returns 400: TikTok would otherwise widen it to every parent entity containing those ids. - `AUCTION_ADVERTISER` rejects entity filters.  When the set delivers in several countries, reach is per country: summing the rows counts a person reached in two countries twice. 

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
    public class QueryAdInsightsExample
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
            var apiInstance = new AdInsightsApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | Zernio SocialAccount id (posting or ads variant); its platform selects the Meta, Google or TikTok contract.
            var objectId = "objectId_example";  // string? | Meta only (required there): insights node (act_<n>, campaign id, ad set id or ad id). (optional) 
            var query = "query_example";  // string? | Google only (required there): the GAQL SELECT statement to run. (optional) 
            var adAccountId = "adAccountId_example";  // string? | Google: platform ad account ID (Google customer ID, digits only) when the connection has several Google Ads accounts. TikTok (required there): the advertiser id. (optional) 
            var reportType = "BASIC";  // string? | TikTok only: report_type. (optional)  (default to BASIC)
            var dataLevel = "AUCTION_ADVERTISER";  // string? | TikTok only (required there): data_level. (optional) 
            var dimensions = "dimensions_example";  // string? | TikTok only (required there): 1-4 comma-separated TikTok dimensions (e.g. country_code, campaign_id, stat_time_day). (optional) 
            var metrics = "metrics_example";  // string? | TikTok only (required there): comma-separated TikTok metrics (e.g. reach,impressions,frequency,spend). (optional) 
            var page = 1;  // int? | TikTok only: page number. (optional)  (default to 1)
            var pageSize = 100;  // int? | TikTok only: rows per page. (optional)  (default to 100)
            var customerId = "customerId_example";  // string? | Alias of adAccountId, kept for existing callers (optional) 
            var pageToken = "pageToken_example";  // string? | Google only: cursor from paging.nextPageToken of the previous page. (optional) 
            var level = "ad";  // string? | Row granularity (optional) 
            var fields = "fields_example";  // string? | Comma-separated Graph insights fields (e.g. spend,impressions,frequency,website_purchase_roas). Omitted = Meta's default set. (optional) 
            var breakdowns = "breakdowns_example";  // string? | Meta only: comma-separated Graph breakdowns (e.g. age,gender or publisher_platform). Returns 400 on TikTok (add the breakdown to dimensions with reportType=AUDIENCE, e.g. dimensions=campaign_id,placement) and on Google (select segments.* in the query). (optional) 
            var actionBreakdowns = "actionBreakdowns_example";  // string? | Comma-separated Graph action breakdowns; segments the actions[] arrays in each row. Pass `none` to clear Meta's default action_type breakdown, required to combine some non-action breakdowns such as instagram_ads_follow_type (otherwise Meta returns a (#100) invalid-combination error). (optional) 
            var actionAttributionWindows = "actionAttributionWindows_example";  // string? | Comma-separated Meta attribution windows. Action values are returned keyed per window. (optional) 
            var actionReportTime = "actionReportTime_example";  // string? | When actions are counted: impression, conversion or mixed. (optional) 
            var useUnifiedAttributionSetting = true;  // bool? | Use the ad sets' own attribution settings for action counting. (optional) 
            var filtering = "filtering_example";  // string? | JSON array of filter objects: [{\"field\", \"operator\", \"value\"}]. Applied server-side by Meta or TikTok (TikTok fields e.g. campaign_ids, adgroup_ids, ad_ids). (optional) 
            var datePreset = "datePreset_example";  // string? | Meta date_preset (e.g. last_7d, last_30d, this_month). Mutually exclusive with fromDate/toDate. (optional) 
            var fromDate = DateOnly.Parse("2013-10-20");  // DateOnly? | Start of range (YYYY-MM-DD); requires toDate. Required on TikTok. (optional) 
            var toDate = DateOnly.Parse("2013-10-20");  // DateOnly? | End of range (YYYY-MM-DD); requires fromDate. (optional) 
            var timeIncrement = "timeIncrement_example";  // string? | Days per row (1-90), monthly, or all_days. (optional) 
            var limit = 25;  // int? | Rows per page (optional)  (default to 25)
            var after = "after_example";  // string? | Cursor from paging.after of the previous page. (optional) 

            try
            {
                // Flexible live insights query
                QueryAdInsights200Response result = apiInstance.QueryAdInsights(accountId, objectId, query, adAccountId, reportType, dataLevel, dimensions, metrics, page, pageSize, customerId, pageToken, level, fields, breakdowns, actionBreakdowns, actionAttributionWindows, actionReportTime, useUnifiedAttributionSetting, filtering, datePreset, fromDate, toDate, timeIncrement, limit, after);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdInsightsApi.QueryAdInsights: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the QueryAdInsightsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Flexible live insights query
    ApiResponse<QueryAdInsights200Response> response = apiInstance.QueryAdInsightsWithHttpInfo(accountId, objectId, query, adAccountId, reportType, dataLevel, dimensions, metrics, page, pageSize, customerId, pageToken, level, fields, breakdowns, actionBreakdowns, actionAttributionWindows, actionReportTime, useUnifiedAttributionSetting, filtering, datePreset, fromDate, toDate, timeIncrement, limit, after);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdInsightsApi.QueryAdInsightsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | Zernio SocialAccount id (posting or ads variant); its platform selects the Meta, Google or TikTok contract. |  |
| **objectId** | **string?** | Meta only (required there): insights node (act_&lt;n&gt;, campaign id, ad set id or ad id). | [optional]  |
| **query** | **string?** | Google only (required there): the GAQL SELECT statement to run. | [optional]  |
| **adAccountId** | **string?** | Google: platform ad account ID (Google customer ID, digits only) when the connection has several Google Ads accounts. TikTok (required there): the advertiser id. | [optional]  |
| **reportType** | **string?** | TikTok only: report_type. | [optional] [default to BASIC] |
| **dataLevel** | **string?** | TikTok only (required there): data_level. | [optional]  |
| **dimensions** | **string?** | TikTok only (required there): 1-4 comma-separated TikTok dimensions (e.g. country_code, campaign_id, stat_time_day). | [optional]  |
| **metrics** | **string?** | TikTok only (required there): comma-separated TikTok metrics (e.g. reach,impressions,frequency,spend). | [optional]  |
| **page** | **int?** | TikTok only: page number. | [optional] [default to 1] |
| **pageSize** | **int?** | TikTok only: rows per page. | [optional] [default to 100] |
| **customerId** | **string?** | Alias of adAccountId, kept for existing callers | [optional]  |
| **pageToken** | **string?** | Google only: cursor from paging.nextPageToken of the previous page. | [optional]  |
| **level** | **string?** | Row granularity | [optional]  |
| **fields** | **string?** | Comma-separated Graph insights fields (e.g. spend,impressions,frequency,website_purchase_roas). Omitted &#x3D; Meta&#39;s default set. | [optional]  |
| **breakdowns** | **string?** | Meta only: comma-separated Graph breakdowns (e.g. age,gender or publisher_platform). Returns 400 on TikTok (add the breakdown to dimensions with reportType&#x3D;AUDIENCE, e.g. dimensions&#x3D;campaign_id,placement) and on Google (select segments.* in the query). | [optional]  |
| **actionBreakdowns** | **string?** | Comma-separated Graph action breakdowns; segments the actions[] arrays in each row. Pass &#x60;none&#x60; to clear Meta&#39;s default action_type breakdown, required to combine some non-action breakdowns such as instagram_ads_follow_type (otherwise Meta returns a (#100) invalid-combination error). | [optional]  |
| **actionAttributionWindows** | **string?** | Comma-separated Meta attribution windows. Action values are returned keyed per window. | [optional]  |
| **actionReportTime** | **string?** | When actions are counted: impression, conversion or mixed. | [optional]  |
| **useUnifiedAttributionSetting** | **bool?** | Use the ad sets&#39; own attribution settings for action counting. | [optional]  |
| **filtering** | **string?** | JSON array of filter objects: [{\&quot;field\&quot;, \&quot;operator\&quot;, \&quot;value\&quot;}]. Applied server-side by Meta or TikTok (TikTok fields e.g. campaign_ids, adgroup_ids, ad_ids). | [optional]  |
| **datePreset** | **string?** | Meta date_preset (e.g. last_7d, last_30d, this_month). Mutually exclusive with fromDate/toDate. | [optional]  |
| **fromDate** | **DateOnly?** | Start of range (YYYY-MM-DD); requires toDate. Required on TikTok. | [optional]  |
| **toDate** | **DateOnly?** | End of range (YYYY-MM-DD); requires fromDate. | [optional]  |
| **timeIncrement** | **string?** | Days per row (1-90), monthly, or all_days. | [optional]  |
| **limit** | **int?** | Rows per page | [optional] [default to 25] |
| **after** | **string?** | Cursor from paging.after of the previous page. | [optional]  |

### Return type

[**QueryAdInsights200Response**](QueryAdInsights200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Insight rows (raw platform shape) |  -  |
| **400** | Invalid input, or the platform rejected the query (unknown field, invalid breakdown combo, malformed GAQL); the message carries the platform&#39;s error |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | TikTok: the connection cannot read that advertiser.  Also returned with code &#x60;ad_account_not_selected&#x60; when the connection has selected ad accounts and the ad account this request targets is not among them. &#x60;details&#x60; carries &#x60;accountId&#x60;, &#x60;adAccountId&#x60; and &#x60;selectedAdAccountIds&#x60;.  To fix it, add the ad account to the selection (GET /v1/connect/{platform}/ads with adAccountIds, which replaces the selection) or use a connection that has it selected.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  Meta: also 403 &#x60;insufficient_permissions&#x60; when the Facebook login behind the Meta Ads connection has not granted the ads_read permission on the ad account (Meta error code 200). Reconnect the Meta Ads account and grant ads_read, then retry. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **422** | Meta: &#x60;query_too_large&#x60; when Meta refuses the query as too much data (code 1). Narrow the date range, level, breakdowns or limit, or run it with POST /v1/ads/insights/reports.  Also 422 &#x60;ads_connection_required&#x60; when the ads connection cannot reach the ad network: reconnect it with GET /v1/connect/{platform}/ads, then retry. |  -  |
| **429** | Platform rate limit reached. For Google this is the per-user burst limit or a Google rate limit; the message says which and when to retry. For Meta every throttle (codes 4, 17, 32, 613, 80000-80014) returns 429 &#x60;rate_limited&#x60; with &#x60;Retry-After&#x60;, even when Meta answers HTTP 400.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  * Retry-After - Seconds to wait before sending the request again. <br>  |
| **501** | Only supported on Meta (facebook/instagram), Google Ads and TikTok |  -  |
| **503** | The access check timed out, or Meta could not complete the query. Retry once after the delay in &#x60;Retry-After&#x60;. If the query fails again, shorten the date range, ask for fewer fields or breakdowns, or run it with POST /v1/ads/insights/reports. |  * Retry-After - Seconds to wait before sending the request again. <br>  |
| **504** | &#x60;temporarily_unavailable&#x60; when Google Ads or TikTok does not answer before the request deadline. Narrow the date range or breakdowns and retry. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

