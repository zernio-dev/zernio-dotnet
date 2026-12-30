# Zernio.Api.AdTargetingApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**BrowseAdTargeting**](AdTargetingApi.md#browseadtargeting) | **GET** /v1/ads/targeting/browse | Browse targeting categories |
| [**EstimateAdReach**](AdTargetingApi.md#estimateadreach) | **POST** /v1/ads/targeting/reach-estimate | Estimate audience reach |
| [**GetLinkedInBidPricing**](AdTargetingApi.md#getlinkedinbidpricing) | **POST** /v1/ads/targeting/bid-pricing | Suggested bid and budget bounds |
| [**GetLinkedInSupplyForecast**](AdTargetingApi.md#getlinkedinsupplyforecast) | **POST** /v1/ads/targeting/supply-forecast | Forecast ad delivery |
| [**SearchAdInterests**](AdTargetingApi.md#searchadinterests) | **GET** /v1/ads/interests | Search targeting interests |
| [**SearchAdTargeting**](AdTargetingApi.md#searchadtargeting) | **GET** /v1/ads/targeting/search | Search targeting options |

<a id="browseadtargeting"></a>
# **BrowseAdTargeting**
> BrowseAdTargeting200Response BrowseAdTargeting (string accountId, string adAccountId, string? type = null, string? parentNodeId = null, bool? selectable = null)

Browse targeting categories

Shows Meta's full tree of detailed targeting categories for an ad account, so you can browse options without a keyword.  It returns the whole Meta detailed-targeting category tree of one ad account (Meta's `GET /act_{ad_account_id}/targetingbrowse`), as one flat list you can render as a tree. Use it to show what can be targeted without a keyword; use `GET /v1/ads/targeting/search` to find an entry by name.  ### Node kinds  Every node is one of two kinds.  **Selectable entity** (`selectable: true`): an interest, behavior or demographic Meta gives an id. `id` plus `type` is what a targeting spec takes.  - `interests`, `behaviors` and `industries` ids go in `TargetingSpec.interests`, `behaviors` and `workIndustries` on `POST /v1/ads/create`. - Every other type goes in `rawTargeting.flexible_spec` under its `type` as the key. - `life_events`, `family_statuses` and `income` take objects (`{ \"flexible_spec\": [{ \"life_events\": [{ \"id\": \"6017476616183\" }] }] }`). - `education_statuses` and `relationship_statuses` take the bare number (`{ \"flexible_spec\": [{ \"education_statuses\": [3] }] }`): Meta answers an object there with a 500.  **Organizational node** (`selectable: false`, `id: null`): a category such as `Demographics > Financial > Income` that only groups other nodes and cannot be targeted.  A few organizational nodes carry a `type` and have no children (`Schools`, `Employers`, `Job titles`, `Fields of study`, `Undergrad years`). Those are open-ended categories Meta only exposes through search (`dimension=workEmployer` / `workPosition` on the search endpoint).  ### Node ids  - `nodeId` identifies a node within this response. - `parentNodeId` points at its parent (`null` for the three roots `Demographics`, `Interests`, `Behaviors`). - A selectable node's `nodeId` is `{type}:{id}`, because Meta reuses small ids across types (education status 3 and relationship status 3 are different entities). - An organizational node's `nodeId` is its full path joined with ` > `.  Labels are kept exactly as Meta sends them, including stray leading or trailing spaces, because Meta has sibling nodes that differ only by whitespace.  The interests branch is Meta's curated browse list (a few hundred entries), not every interest Meta can target: search finds the long tail.  ### No pagination  Meta returns the whole catalog in one response (about 770 nodes) and ignores `limit`, so there is no cursor. Narrow it with `type`, `parentNodeId` and `selectable` instead; they are applied by Zernio.  The catalog is cached for an hour per ad account and connection. 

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
    public class BrowseAdTargetingExample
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
            var apiInstance = new AdTargetingApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | A connected Meta account (metaads, facebook or instagram). Any other ad platform returns 501 platform_not_supported.
            var adAccountId = "adAccountId_example";  // string | The Meta ad account to browse as, in the form \"act_<digits>\".
            var type = "type_example";  // string? | Only the nodes of this Meta type (e.g. interests, behaviors, life_events, income), plus the organizational nodes leading to them. A type that is not in the catalog returns 400. (optional) 
            var parentNodeId = "parentNodeId_example";  // string? | Only the descendants (every depth) of this organizational node, e.g. `Demographics > Financial`. A nodeId that is not an organizational node of the catalog returns 400. (optional) 
            var selectable = true;  // bool? | `true` for selectable entities only, `false` for organizational nodes only. (optional) 

            try
            {
                // Browse targeting categories
                BrowseAdTargeting200Response result = apiInstance.BrowseAdTargeting(accountId, adAccountId, type, parentNodeId, selectable);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdTargetingApi.BrowseAdTargeting: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BrowseAdTargetingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Browse targeting categories
    ApiResponse<BrowseAdTargeting200Response> response = apiInstance.BrowseAdTargetingWithHttpInfo(accountId, adAccountId, type, parentNodeId, selectable);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdTargetingApi.BrowseAdTargetingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | A connected Meta account (metaads, facebook or instagram). Any other ad platform returns 501 platform_not_supported. |  |
| **adAccountId** | **string** | The Meta ad account to browse as, in the form \&quot;act_&lt;digits&gt;\&quot;. |  |
| **type** | **string?** | Only the nodes of this Meta type (e.g. interests, behaviors, life_events, income), plus the organizational nodes leading to them. A type that is not in the catalog returns 400. | [optional]  |
| **parentNodeId** | **string?** | Only the descendants (every depth) of this organizational node, e.g. &#x60;Demographics &gt; Financial&#x60;. A nodeId that is not an organizational node of the catalog returns 400. | [optional]  |
| **selectable** | **bool?** | &#x60;true&#x60; for selectable entities only, &#x60;false&#x60; for organizational nodes only. | [optional]  |

### Return type

[**BrowseAdTargeting200Response**](BrowseAdTargeting200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The category tree as a flat list, in Meta&#39;s order (parents before their children). |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required. Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also returned with code &#x60;ad_account_not_selected&#x60; when the connection has selected ad accounts and the ad account this request targets is not among them. &#x60;details&#x60; carries &#x60;accountId&#x60;, &#x60;adAccountId&#x60; and &#x60;selectedAdAccountIds&#x60;.  To fix it, add the ad account to the selection (GET /v1/connect/{platform}/ads with adAccountIds, which replaces the selection) or use a connection that has it selected.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **501** | accountId is not a Meta connection (platform_not_supported). |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="estimateadreach"></a>
# **EstimateAdReach**
> EstimateAdReach200Response EstimateAdReach (EstimateAdReachRequest estimateAdReachRequest)

Estimate audience reach

Estimates how many people a targeting setup would reach before you create a campaign.  Returns a normalized pre-flight audience-size estimate for a targeting spec, before any campaign is created. Backed by each platform's native reach API (Meta `delivery_estimate`, LinkedIn `audienceCounts`, Pinterest `audience_sizing`).  Platforms without a usable pre-flight reach API (Google Search/Display, TikTok, X) return `available: false` with no bounds, so clients can hide or grey out the estimate rather than treat the absence as an error. 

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
    public class EstimateAdReachExample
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
            var apiInstance = new AdTargetingApi(httpClient, config, httpClientHandler);
            var estimateAdReachRequest = new EstimateAdReachRequest(); // EstimateAdReachRequest | 

            try
            {
                // Estimate audience reach
                EstimateAdReach200Response result = apiInstance.EstimateAdReach(estimateAdReachRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdTargetingApi.EstimateAdReach: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EstimateAdReachWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Estimate audience reach
    ApiResponse<EstimateAdReach200Response> response = apiInstance.EstimateAdReachWithHttpInfo(estimateAdReachRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdTargetingApi.EstimateAdReachWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **estimateAdReachRequest** | [**EstimateAdReachRequest**](EstimateAdReachRequest.md) |  |  |

### Return type

[**EstimateAdReach200Response**](EstimateAdReach200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Normalized reach estimate |  -  |
| **400** | Missing required fields or a targeting field the platform cannot honour |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required. Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **422** | Code &#x60;ads_connection_required&#x60;: the ads connection cannot reach the ad network. For example a TikTok or X account has no Ads token, a Snapchat connection only sends conversions, or the Google user behind a Google Ads connection reaches no enabled customer account.  Reconnect it with GET /v1/connect/{platform}/ads, then retry.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getlinkedinbidpricing"></a>
# **GetLinkedInBidPricing**
> GetLinkedInBidPricing200Response GetLinkedInBidPricing (GetLinkedInBidPricingRequest getLinkedInBidPricingRequest)

Suggested bid and budget bounds

LinkedIn-only. Returns the suggested bid and bid limits for a targeting spec, plus the daily-budget bounds LinkedIn will accept. Use it before creating a campaign to pick a bid inside the allowed range and warn the user if their daily budget is below the minimum. Wraps LinkedIn's `adBudgetPricing` finder.  Non-LinkedIn accounts return `available: false` so clients can hide the pricing UI without treating it as a failure. 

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
    public class GetLinkedInBidPricingExample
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
            var apiInstance = new AdTargetingApi(httpClient, config, httpClientHandler);
            var getLinkedInBidPricingRequest = new GetLinkedInBidPricingRequest(); // GetLinkedInBidPricingRequest | 

            try
            {
                // Suggested bid and budget bounds
                GetLinkedInBidPricing200Response result = apiInstance.GetLinkedInBidPricing(getLinkedInBidPricingRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdTargetingApi.GetLinkedInBidPricing: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetLinkedInBidPricingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Suggested bid and budget bounds
    ApiResponse<GetLinkedInBidPricing200Response> response = apiInstance.GetLinkedInBidPricingWithHttpInfo(getLinkedInBidPricingRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdTargetingApi.GetLinkedInBidPricingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **getLinkedInBidPricingRequest** | [**GetLinkedInBidPricingRequest**](GetLinkedInBidPricingRequest.md) |  |  |

### Return type

[**GetLinkedInBidPricing200Response**](GetLinkedInBidPricing200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Pricing insights |  -  |
| **400** | Invalid targeting or unsupported objective/optimization/bid combination. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getlinkedinsupplyforecast"></a>
# **GetLinkedInSupplyForecast**
> GetLinkedInSupplyForecast200Response GetLinkedInSupplyForecast (GetLinkedInSupplyForecastRequest getLinkedInSupplyForecastRequest)

Forecast ad delivery

LinkedIn-only. Forecasted impressions, clicks, spend and ~20 other metrics for a targeting spec over a time range. Wraps LinkedIn's `adSupplyForecasts` finder.  Each returned series carries a `metricType` (IMPRESSION, CLICK, SPENDING, MAX_POTENTIAL_BUDGET, COST_PER_MILLION_IMPRESSIONS, ...) and a `granularity` (DAILY, SEVEN_DAY, THIRTY_DAY, CUSTOM). LinkedIn caps the daily spending forecast at 1.2x the daily budget and returns 0 once the total budget is exhausted.  Non-LinkedIn accounts return `available: false`. 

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
    public class GetLinkedInSupplyForecastExample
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
            var apiInstance = new AdTargetingApi(httpClient, config, httpClientHandler);
            var getLinkedInSupplyForecastRequest = new GetLinkedInSupplyForecastRequest(); // GetLinkedInSupplyForecastRequest | 

            try
            {
                // Forecast ad delivery
                GetLinkedInSupplyForecast200Response result = apiInstance.GetLinkedInSupplyForecast(getLinkedInSupplyForecastRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdTargetingApi.GetLinkedInSupplyForecast: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetLinkedInSupplyForecastWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Forecast ad delivery
    ApiResponse<GetLinkedInSupplyForecast200Response> response = apiInstance.GetLinkedInSupplyForecastWithHttpInfo(getLinkedInSupplyForecastRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdTargetingApi.GetLinkedInSupplyForecastWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **getLinkedInSupplyForecastRequest** | [**GetLinkedInSupplyForecastRequest**](GetLinkedInSupplyForecastRequest.md) |  |  |

### Return type

[**GetLinkedInSupplyForecast200Response**](GetLinkedInSupplyForecast200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Forecast series |  -  |
| **400** | Invalid targeting, missing budget, or LinkedIn forecast validation error (e.g. END_DATE_MAX_HORIZON_FOR_FORECAST). |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchadinterests"></a>
# **SearchAdInterests**
> SearchAdInterests200Response SearchAdInterests (string q, string accountId)

Search targeting interests

Deprecated alias for `GET /v1/ads/targeting/search?dimension=interest`. Kept for backward compatibility, it returns the legacy `{ interests: [...] }` shape rather than the normalized `{ results: [...] }`. New integrations should use `GET /v1/ads/targeting/search` with `dimension=interest`. 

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
    public class SearchAdInterestsExample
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
            var apiInstance = new AdTargetingApi(httpClient, config, httpClientHandler);
            var q = "q_example";  // string | Search query
            var accountId = "accountId_example";  // string | Account ID

            try
            {
                // Search targeting interests
                SearchAdInterests200Response result = apiInstance.SearchAdInterests(q, accountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdTargetingApi.SearchAdInterests: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchAdInterestsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search targeting interests
    ApiResponse<SearchAdInterests200Response> response = apiInstance.SearchAdInterestsWithHttpInfo(q, accountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdTargetingApi.SearchAdInterestsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **q** | **string** | Search query |  |
| **accountId** | **string** | Account ID |  |

### Return type

[**SearchAdInterests200Response**](SearchAdInterests200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Matching interests |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required. Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **422** | Code &#x60;ads_connection_required&#x60;: the ads connection cannot reach the ad network. For example a TikTok or X account has no Ads token, a Snapchat connection only sends conversions, or the Google user behind a Google Ads connection reaches no enabled customer account.  Reconnect it with GET /v1/connect/{platform}/ads, then retry.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="searchadtargeting"></a>
# **SearchAdTargeting**
> SearchAdTargeting200Response SearchAdTargeting (string accountId, string q, string? dimension = null, string? geoType = null, string? countryCode = null, string? adAccountId = null, string? locale = null, int? limit = null)

Search targeting options

Finds targeting options by name, such as locations, interests or behaviors, and returns the ids to use in ad targeting.  It resolves a human-readable query into the platform's opaque targeting ids used in the `TargetingSpec`: the `countries`/`regions`/`cities`/`zips`/`metros` geo keys and the `interests`/`behaviors` entity ids. Those ids are used on `POST /v1/ads/create`, `POST /v1/ads/targeting/reach-estimate`, and `saved_targeting` audiences.  ### Dimensions  The `dimension` param selects what is searched:  - `geo`: locations, further scoped by `geoType` - `interest` - `interestSuggestion`: Meta only. Interests related to the interest names in `q`, from Meta's interest suggestions (details below) - `behavior`: Meta, TikTok and LinkedIn, matched by name; ids feed `TargetingSpec.behaviors` (details below) - `interestKeyword`: TikTok only. The \"Additional interests\" of TikTok Ads Manager (e.g. `folk` returns `Folk Music`), from TikTok's keyword recommendations for the seed `q` (details below) - `hashtag`: TikTok only. Hashtags recommended for the seed `q`, to target people who viewed videos with them (details below) - `income`: the household-income tiers the platform can target (Meta, TikTok, Google) (details below) - `language`: Google-only - `workPosition`, `workEmployer`, `workIndustry`: the Meta-only work demographics, whose ids feed `TargetingSpec.workPositions`/`workEmployers`/`workIndustries` - `industry`, `jobFunction`, `jobTitle`, `seniority`, `companySize`, `skill`: the LinkedIn-only B2B facets, whose URNs feed `TargetingSpec.industries`/`jobFunctions`/`jobTitles`/`seniorities`/`companySizes`/`skills` - `community`: Reddit only. Subreddits matching `q`. The id is the subreddit name for `TargetingSpec.communities` / `excludedCommunities`, `platformId` is Reddit's own id, and `audienceSize` its subscriber count when Reddit reports it - `conversationKeyword`: Reddit only. Reddit's keyword suggestions for the seed `q`. The id is the keyword for `TargetingSpec.conversationKeywords` / `excludedConversationKeywords` - `adCategory`: Spotify only. Spotify's ad categories matching `q` (e.g. `apps` returns `Technology - Apps`, id `ADV_32_266`). The id goes in `platformSpecificData.category` of an ad that creates a Spotify ad set  Availability of each dimension varies by platform. A dimension a platform cannot search returns a 400 naming `dimension`. It never falls back to another dimension, and every result's `type` is the requested dimension (or the geo level for `geo`).  Results are normalized across platforms into a single shape, so the same client code consumes Meta, TikTok, LinkedIn, X, Pinterest, Google and Reddit results.  ### `interestSuggestion` (Meta)  `q` lists interest names, case sensitive, names and not ids, in one of two forms:  - Comma-separated: `NBA,Michael Jordan` - For names that contain a comma, a JSON array of strings (`[\"Earth, Wind & Fire\",\"Yoga\"]`, URL-encoded). A `q` starting with `[` is always read as JSON.  A `q` with no name or malformed JSON returns 400 naming `q`.  Meta also suggests behaviors and demographics. Zernio keeps only interests, so every id goes in `TargetingSpec.interests`, like `interest` results. Zernio classifies them with a Meta call pinned to `en_US` (ids whose `path` starts with `Interests`).  Without `locale` results are in English. With another `locale`, a second call in that locale returns the same interests with localized names and `path`.  Zernio asks Meta for three times `limit` (at most 100) before filtering, so fewer than `limit` results can come back. Meta weights the first name heavily: a multi-name `q` mostly returns suggestions for the first one.  ### `behavior`  - Meta: its fixed behaviors catalog (e.g. `Small business owners`, `Frequent Travelers`). - TikTok: video and creator interaction categories (e.g. `Software & Apps`), with ids like `video:1913101` or `creator:24001` and `path` starting with `Video interactions` or `Creator interactions`. Hashtags are their own `hashtag` dimension. - LinkedIn: member behaviors (e.g. `Frequent Travelers`, `Job Seekers`, `Recently Promoted`), ids like `urn:li:memberBehavior:9`. - Google has no separate behavior catalog: its in-market and affinity segments come back from `interest`. - X removed behavior targeting from its Ads API.  ### `interestKeyword` and `hashtag` (TikTok)  - `interestKeyword` ids look like `keyword:123456` and go in `TargetingSpec.interests`, next to interest categories. Only keywords TikTok lets an ad group target come back (`status` `EFFECTIVE`). TikTok returns no audience size. - `hashtag` ids look like `hashtag:123456` and go in `TargetingSpec.behaviors`. Only hashtags TikTok reports `ONLINE` come back. - For `hashtag`, spaces in `q` are removed first, because TikTok recommends no hashtags for a multi-word seed (`acoustic guitar` searches `acousticguitar`).  For both, a `q` made only of prefixed ids (`keyword:101,keyword:102` or `hashtag:201`) looks those ids up instead of searching. Unavailable ones are included with their `status` (`INEFFECTIVE` or `OFFLINE`), so ids read back from an ad group (`interest_keyword_ids`, `actions` in `nativeSettings`) resolve to names.  An `interestKeyword` lookup takes at most 50 ids (more returns 400 naming `q`).  ### `income`  The id is the normalized tier (`top_5`, `top_10`, `top_10_25`, `top_25_50`) to pass as `TargetingSpec.incomeTier`, never a platform segment id.  - Meta: tiers are US-only ZIP-code percentiles (label and `audienceSize` come live from Meta). - TikTok: expresses all four. - Google: only `top_10`.  `q` is matched against the label, so `top` or `income` lists every tier.  ### TikTok `interest`  TikTok `interest` searches TikTok's interest category catalog (about 700 categories over four levels, `path` holds the parent categories), matched by name in Zernio. The ids are what `TargetingSpec.interests` sends to TikTok as `interest_category_ids`.  ### Meta `workIndustry` and Google `language`  Work industries are a fixed ~30-entry Meta catalog with no server-side query, so `workIndustry` matching, ranking and `limit` happen in Zernio.  `language` is likewise a fixed, checked-in table of Google's targetable `language_constant` rows (id, ISO code, name). It is matched by name or code, capped at 20, with no network call. Its ids feed `TargetingSpec.languages`.  ### Geo queries  For geo queries, `q` should contain only the locality name (e.g. `\"Amsterdam\"`, not `\"Amsterdam, NL\"`). Use `countryCode` to disambiguate.  ### TikTok geo  TikTok geo searches return every matching level in one list (`type` is `country`, `region`, `city`, `district`, or `metro` for DMA areas), and `geoType` is not applied.  `path` starts with the country code, then the parent regions from the top down, so same-name places can be told apart. In the US the regions are the state, then the county: Austin, Texas reads `[\"US\", \"Texas\", \"Travis\"]`.  Results are scoped to the advertiser's targetable markets (pass `adAccountId` when the connection holds several advertisers). A two-letter `q` also matches a country by ISO code (`q=GB` returns the United Kingdom first).  A `country` result's id is its ISO 3166-1 alpha-2 code, for `targeting.countries`. Every other id is TikTok's numeric location id, usable in `regions`/`cities`/`metros` keys on `POST /v1/ads/create`, `POST /v1/ads/boost` and `PUT /v1/ads/{adId}`.  ### LinkedIn geo  LinkedIn geo searches also return every matching level in one list. Neither `geoType` nor `countryCode` is applied: LinkedIn's typeahead only returns a name and a URN per result, with no level or country field to filter on.  - A result whose URN is a country Zernio holds a code for has `type: country` and its ISO 3166-1 alpha-2 code as the id, for `targeting.countries`. - Every other result has `type: region` and keeps its `urn:li:geo:*` URN as the id, usable as a `regions[].key` on `POST /v1/ads/create`, `POST /v1/ads/boost` and `POST /v1/ads/targeting/reach-estimate`.  LinkedIn puts countries and regions in the same `locations` facet, so both target the same way.  ### LinkedIn B2B  LinkedIn B2B searches (`industry`, `jobFunction`, `jobTitle`, `seniority`, `companySize`, `skill`) return the full URN to pass straight back, so no URN id fragment has to be assembled by hand:  - `urn:li:industry:4` - `urn:li:function:8` - `urn:li:title:9` - `urn:li:seniority:6` - `urn:li:staffCountRange:(51,200)` - `urn:li:skill:1346`  Only `industry`, `jobTitle` and `skill` are server-side name searches (LinkedIn's typeahead finder).  LinkedIn exposes no typeahead for job functions, seniorities and company sizes. Zernio fetches each whole table (26, 10 and 9 entries), caches it, and does the matching, ranking and `limit` cutoff itself. Those three never carry `audienceSize`.  `countryCode` and `geoType` are not applied to any of the four.  ### Google geo  Google geo searches resolve against Google's geoTargetConstants and return every matching level in one list.  `geoType` is not applied (Google's `target_type` is an open taxonomy that does not map one-to-one onto the `geoType` enum). Filter client-side on the returned `type` (`country`, `region`, `city`, `zip`, `metro`, or the lowercased Google target type for rarer levels). `countryCode` scopes the search to one country.  A `country` result's id is its ISO 3166-1 alpha-2 code, for `targeting.countries`. Every other id is Google's numeric criterion id, usable as a `regions`/`cities`/`zips`/`metros` `key` on `POST /v1/ads/create`.  Google city radius is not supported (pass a `customLocations` lat/lng pin for a radius). Country targeting also accepts plain ISO codes via `countries` with no search call.  ### Pinterest  Pinterest resolves against three whole-catalog endpoints (interests, locations, regions) with no server-side query or pagination. Matching, ranking and the `limit` cutoff all happen in Zernio.  The catalog is independent of any ad account and results never carry `audienceSize`. Names come back localized to the connected Pinterest account's language (there is no way to force a locale), so match against whatever language that account returns.  `geoType` routes to a different Pinterest catalog:  - `country` and `metro_area` read the locations catalog (`type` is `country` or `metro`) - `region` reads the regions catalog (`type` is `region`, its id a `regions[].key` on `POST /v1/ads/create`) - `all` and the default `city` merge both catalogs with honest per-entry `type`s, since Pinterest has no city-level catalog and `city` is an alias for `all`, not a literal city search - `zip`, `subcity`, `neighborhood`, `place` and `geo_market` return a 400: Pinterest exposes no postal-code catalog, pass postal codes directly as `targeting.zips: [{ key }]` on `POST /v1/ads/create`  ### Reddit  Reddit (`redditads` connection) searches `geo`, `interest`, `community` and `conversationKeyword`. Any other dimension returns 400.  Its geo search honours these `geoType` values (other values return 400):  - `city`: the default, a server-side city search - `zip`: `q` is the postal code - `country`, `region` and `metro_area`: matched in Zernio against Reddit's geolocation catalog - `all`  `countryCode` scopes every geo search. Each result's id is Reddit's geolocation id, usable as a `regions`/`metros`/`cities`/`zips` `key` (country ids go in `countries`).  `interest` matches Reddit's interest catalog in Zernio, with the category as `path`.  ### Apple Ads  Apple Ads (`appleads` connection) searches `geo` only, for the states and cities an ad group narrows its campaign's countries to. `geoType` is `region` (states and provinces) or `city`; other values return 400.  `countryCode` scopes the search (the US when omitted) and `adAccountId` is required. A one-letter `q` returns no results. Each result's id is Apple's location id, usable as a `regions`/`cities` `key` on the ad group. Apple has no targetable cities in some countries, such as Brazil.  ### Meta language  Meta matches `q` against names in one language and returns names and `path` in that language. Pass `locale` (e.g. `pl_PL`) to choose it.  Without `locale`:  - The `behavior` and `workIndustry` catalogs and `interestSuggestion` are in `en_US`. - `interest`, `geo`, `workPosition` and `workEmployer` follow the language of the Facebook user who connected the account (so a Russian-language Facebook user gets Russian paths, and Polish names need `locale=pl_PL`).  A non-English `behavior` or `workIndustry` query without `locale` never matches, so pass the locale of the names you search.  Meta's `interest` search matches its own interest names and has no fuzzy or synonym mode. A phrase Meta does not use as an interest name (e.g. `dental implants`) can return nothing while a shorter word (`dentistry`) does.  If Meta returns an empty `behavior`, `workIndustry` or `income` catalog, the request fails with a 502 `platform_api_error` instead of an empty `results` list. 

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
    public class SearchAdTargetingExample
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
            var apiInstance = new AdTargetingApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | Account ID (a connected account on the target ad platform).
            var q = "q_example";  // string | Search query. For geo, the locality name only (no region/country suffix). For `interestSuggestion`, the interest names: comma-separated, or a JSON array of strings when a name contains a comma (a `q` starting with `[` is read as JSON).
            var dimension = "geo";  // string? | What to search. Defaults to `interest` for backward compatibility with the deprecated /v1/ads/interests alias.  - `geo`: resolves locations (scope further with `geoType`). - `interest`/`behavior`: resolve audience entities (`behavior` on Meta, TikTok and LinkedIn). - `interestSuggestion`: suggests interests related to the names in `q` (Meta only). - `interestKeyword`/`hashtag`: resolve TikTok additional interests and hashtags (TikTok only). - `income`: resolves the normalized income tiers. - `language`: resolves Google's targetable language_constant table (Google only). - `workPosition`/`workEmployer`/`workIndustry`: resolve Meta work demographics. - `industry`/`jobFunction`/`jobTitle`/`seniority`/`companySize`/`skill`: resolve LinkedIn B2B facets (LinkedIn only). `jobTitle` returns `urn:li:title:*` URNs for `targeting.jobTitles`. - `adCategory`: resolves Spotify's ad categories for `platformSpecificData.category` (Spotify only). (optional)  (default to interest)
            var geoType = "all";  // string? | Only used when `dimension=geo`. The kind of location to resolve. `all` searches every type in one relevance-ranked call. Defaults to `city`. (optional)  (default to city)
            var countryCode = "countryCode_example";  // string? | ISO 3166-1 alpha-2 country code (e.g. NL) to scope a geo search. (optional) 
            var adAccountId = "adAccountId_example";  // string? | TikTok: the advertiser to search as, when the connection holds several, each with its own regions and catalogs; defaults to the first, and one the connection does not hold returns 400. Apple Ads: required, the Apple ad account id as `platformAdAccountId` shows it. (optional) 
            var locale = "locale_example";  // string? | Meta only (ignored on other platforms). The language Meta matches `q` against and names results and `path` in, as language_TERRITORY (e.g. `pl_PL`, `en_US`).  Applies to `geo`, `interest`, `interestSuggestion`, `behavior`, `workPosition`, `workEmployer` and `workIndustry`.  **Without it:** `behavior`, `workIndustry` and `interestSuggestion` use `en_US`; other searches use the language of the Facebook user who connected the account. `income` always uses `en_US`. (optional) 
            var limit = 25;  // int? | Maximum results to return. (optional)  (default to 25)

            try
            {
                // Search targeting options
                SearchAdTargeting200Response result = apiInstance.SearchAdTargeting(accountId, q, dimension, geoType, countryCode, adAccountId, locale, limit);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling AdTargetingApi.SearchAdTargeting: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the SearchAdTargetingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Search targeting options
    ApiResponse<SearchAdTargeting200Response> response = apiInstance.SearchAdTargetingWithHttpInfo(accountId, q, dimension, geoType, countryCode, adAccountId, locale, limit);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling AdTargetingApi.SearchAdTargetingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | Account ID (a connected account on the target ad platform). |  |
| **q** | **string** | Search query. For geo, the locality name only (no region/country suffix). For &#x60;interestSuggestion&#x60;, the interest names: comma-separated, or a JSON array of strings when a name contains a comma (a &#x60;q&#x60; starting with &#x60;[&#x60; is read as JSON). |  |
| **dimension** | **string?** | What to search. Defaults to &#x60;interest&#x60; for backward compatibility with the deprecated /v1/ads/interests alias.  - &#x60;geo&#x60;: resolves locations (scope further with &#x60;geoType&#x60;). - &#x60;interest&#x60;/&#x60;behavior&#x60;: resolve audience entities (&#x60;behavior&#x60; on Meta, TikTok and LinkedIn). - &#x60;interestSuggestion&#x60;: suggests interests related to the names in &#x60;q&#x60; (Meta only). - &#x60;interestKeyword&#x60;/&#x60;hashtag&#x60;: resolve TikTok additional interests and hashtags (TikTok only). - &#x60;income&#x60;: resolves the normalized income tiers. - &#x60;language&#x60;: resolves Google&#39;s targetable language_constant table (Google only). - &#x60;workPosition&#x60;/&#x60;workEmployer&#x60;/&#x60;workIndustry&#x60;: resolve Meta work demographics. - &#x60;industry&#x60;/&#x60;jobFunction&#x60;/&#x60;jobTitle&#x60;/&#x60;seniority&#x60;/&#x60;companySize&#x60;/&#x60;skill&#x60;: resolve LinkedIn B2B facets (LinkedIn only). &#x60;jobTitle&#x60; returns &#x60;urn:li:title:*&#x60; URNs for &#x60;targeting.jobTitles&#x60;. - &#x60;adCategory&#x60;: resolves Spotify&#39;s ad categories for &#x60;platformSpecificData.category&#x60; (Spotify only). | [optional] [default to interest] |
| **geoType** | **string?** | Only used when &#x60;dimension&#x3D;geo&#x60;. The kind of location to resolve. &#x60;all&#x60; searches every type in one relevance-ranked call. Defaults to &#x60;city&#x60;. | [optional] [default to city] |
| **countryCode** | **string?** | ISO 3166-1 alpha-2 country code (e.g. NL) to scope a geo search. | [optional]  |
| **adAccountId** | **string?** | TikTok: the advertiser to search as, when the connection holds several, each with its own regions and catalogs; defaults to the first, and one the connection does not hold returns 400. Apple Ads: required, the Apple ad account id as &#x60;platformAdAccountId&#x60; shows it. | [optional]  |
| **locale** | **string?** | Meta only (ignored on other platforms). The language Meta matches &#x60;q&#x60; against and names results and &#x60;path&#x60; in, as language_TERRITORY (e.g. &#x60;pl_PL&#x60;, &#x60;en_US&#x60;).  Applies to &#x60;geo&#x60;, &#x60;interest&#x60;, &#x60;interestSuggestion&#x60;, &#x60;behavior&#x60;, &#x60;workPosition&#x60;, &#x60;workEmployer&#x60; and &#x60;workIndustry&#x60;.  **Without it:** &#x60;behavior&#x60;, &#x60;workIndustry&#x60; and &#x60;interestSuggestion&#x60; use &#x60;en_US&#x60;; other searches use the language of the Facebook user who connected the account. &#x60;income&#x60; always uses &#x60;en_US&#x60;. | [optional]  |
| **limit** | **int?** | Maximum results to return. | [optional] [default to 25] |

### Return type

[**SearchAdTargeting200Response**](SearchAdTargeting200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Matching targeting options (normalized) |  -  |
| **400** | Missing or invalid query parameters |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required. Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **422** | Code &#x60;ads_connection_required&#x60;: the ads connection cannot reach the ad network. For example a TikTok or X account has no Ads token, a Snapchat connection only sends conversions, or the Google user behind a Google Ads connection reaches no enabled customer account.  Reconnect it with GET /v1/connect/{platform}/ads, then retry.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

