# Zernio.Api.UsageApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetAdsAddonAccess**](UsageApi.md#getadsaddonaccess) | **GET** /v1/user/ads-access | Check ads access |
| [**GetAnalyticsAddonAccess**](UsageApi.md#getanalyticsaddonaccess) | **GET** /v1/user/analytics-access | Check Analytics add-on access |
| [**GetBilling**](UsageApi.md#getbilling) | **GET** /v1/billing | Account billing snapshot (plan, cycle, balance, caps, status) |
| [**GetBillingDetails**](UsageApi.md#getbillingdetails) | **GET** /v1/billing/details | Get billing details |
| [**GetCallsUsage**](UsageApi.md#getcallsusage) | **GET** /v1/usage/calls | Calling usage and cost |
| [**GetInboxAddonAccess**](UsageApi.md#getinboxaddonaccess) | **GET** /v1/user/inbox-access | Check Inbox add-on access |
| [**GetSmsUsage**](UsageApi.md#getsmsusage) | **GET** /v1/usage/sms | SMS usage (volumes) |
| [**GetUsage**](UsageApi.md#getusage) | **GET** /v1/usage | Usage snapshot (default) or billed-spend metering (with params) |
| [**GetUsageStats**](UsageApi.md#getusagestats) | **GET** /v1/usage-stats | Get plan and usage snapshot (plan, limits, payment status) |
| [**GetXApiPricing**](UsageApi.md#getxapipricing) | **GET** /v1/billing/x-pricing | Get X API pricing table |
| [**UpdateAutoUpgrade**](UsageApi.md#updateautoupgrade) | **PATCH** /v1/user/auto-upgrade | Turn plan auto-upgrade on or off |
| [**UpdateBillingDetails**](UsageApi.md#updatebillingdetails) | **PATCH** /v1/billing/details | Update billing details |

<a id="getadsaddonaccess"></a>
# **GetAdsAddonAccess**
> GetAdsAddonAccess200Response GetAdsAddonAccess ()

Check ads access

Whether the caller can use the Ads endpoints (boosts, campaigns and ad accounts), and, on a legacy plan without ads, what ads would cost on that plan.  A teammate inherits access from the team or workspace that pays (`inheritedFromRootUser`). 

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
    public class GetAdsAddonAccessExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);

            try
            {
                // Check ads access
                GetAdsAddonAccess200Response result = apiInstance.GetAdsAddonAccess();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetAdsAddonAccess: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAdsAddonAccessWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check ads access
    ApiResponse<GetAdsAddonAccess200Response> response = apiInstance.GetAdsAddonAccessWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetAdsAddonAccessWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**GetAdsAddonAccess200Response**](GetAdsAddonAccess200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Access and add-on pricing. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getanalyticsaddonaccess"></a>
# **GetAnalyticsAddonAccess**
> GetAnalyticsAddonAccess200Response GetAnalyticsAddonAccess ()

Check Analytics add-on access

Whether the caller can use the Analytics endpoints, and what the analytics add-on would cost on their plan.  A teammate inherits access from the team or workspace that pays (`inheritedFromRootUser`). 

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
    public class GetAnalyticsAddonAccessExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);

            try
            {
                // Check Analytics add-on access
                GetAnalyticsAddonAccess200Response result = apiInstance.GetAnalyticsAddonAccess();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetAnalyticsAddonAccess: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAnalyticsAddonAccessWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check Analytics add-on access
    ApiResponse<GetAnalyticsAddonAccess200Response> response = apiInstance.GetAnalyticsAddonAccessWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetAnalyticsAddonAccessWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**GetAnalyticsAddonAccess200Response**](GetAnalyticsAddonAccess200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Access and add-on pricing. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getbilling"></a>
# **GetBilling**
> BillingSnapshot GetBilling ()

Account billing snapshot (plan, cycle, balance, caps, status)

The billing \"wallet/statement\" view: current plan, billing cycle, accrued balance + remaining credits this period, spend caps, and payment / access status. This is the billing half of the legacy `/v1/usage-stats` snapshot. The per-product consumption half is metering and lives on `GET /v1/usage`.  Accounts on usage-based billing get a populated `balance`; legacy Stripe accounts get `balance: null` plus a deprecated `legacy.limits` block and, when payment-blocked, `status.openInvoiceUrl` / `status.declineReason`. 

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
    public class GetBillingExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);

            try
            {
                // Account billing snapshot (plan, cycle, balance, caps, status)
                BillingSnapshot result = apiInstance.GetBilling();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetBilling: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetBillingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Account billing snapshot (plan, cycle, balance, caps, status)
    ApiResponse<BillingSnapshot> response = apiInstance.GetBillingWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetBillingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**BillingSnapshot**](BillingSnapshot.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Billing snapshot |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getbillingdetails"></a>
# **GetBillingDetails**
> BillingDetails GetBillingDetails ()

Get billing details

The name, address and tax ids your invoices are issued to: the billing owner's details, as Billing > Billing details shows them. Top-ups over EUR 400 need a name and street address here (`billing_address_required` on `POST /v1/balance/top-ups`).  - 400: billing has no customer yet (add a payment method first). - 403: a profile-scoped key or a connect token, or a role in the workspace that cannot see its billing. - 409 `plan_managed_manually`: the plan is managed by the Zernio team; contact support.  Needs a full-access key or a signed-in session. 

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
    public class GetBillingDetailsExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);

            try
            {
                // Get billing details
                BillingDetails result = apiInstance.GetBillingDetails();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetBillingDetails: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetBillingDetailsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get billing details
    ApiResponse<BillingDetails> response = apiInstance.GetBillingDetailsWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetBillingDetailsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**BillingDetails**](BillingDetails.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The billing details |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **409** | Code &#x60;plan_managed_manually&#x60;: the plan is managed by the Zernio team. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getcallsusage"></a>
# **GetCallsUsage**
> GetCallsUsage200Response GetCallsUsage (DateTime? since = null, DateTime? until = null, string? channel = null, string? number = null, string? groupBy = null, string? profileId = null, string? externalId = null)

Calling usage and cost

Aggregated calling usage across your numbers, both channels (WhatsApp Business Calling + regular phone/PSTN): call counts, answered counts, minutes, and cost. Use it for cost visibility or to rebill your own customers per number.  Costs come from each call's billing snapshot, so this endpoint always agrees with the invoice: `billableUSD` is what Zernio bills; `metaUSD` is the WhatsApp per-minute charge Meta bills directly to your WABA (display only, never billed by Zernio).  Optional `groupBy` returns a breakdown by UTC day, by your number, by channel, or by profile. Defaults to the last 30 days.  ### Per profile  A call belongs to the profile of the account (number) it was placed on.  - `profileId` or `externalId` scopes every figure to one profile. - `groupBy=profile` returns one group per profile carrying its `profileId` and `externalId`. - Calls on numbers outside any of your profiles count in `totals` but in no group. - A profile-scoped API key or member only ever sees its own profiles' calls, with or without a filter (since 1.630.0), so `totals` and every group cover those profiles only. Full-access keys and sessions see the whole team. 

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
    public class GetCallsUsageExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);
            var since = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Start of the window (inclusive). Default 30 days before `until`. (optional) 
            var until = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | End of the window (exclusive). Default now. (optional) 
            var channel = "whatsapp";  // string? |  (optional) 
            var number = "number_example";  // string? | Scope to calls involving this number (typically one of YOUR numbers). E.164, leading + optional. (optional) 
            var groupBy = "day";  // string? |  (optional) 
            var profileId = "profileId_example";  // string? | Scope to the calls of this profile. Mutually exclusive with `externalId`. 404 when the profile is not in your team or outside a scoped key's profiles. (optional) 
            var externalId = "externalId_example";  // string? | Same as `profileId`, naming the profile by the `externalId` you set on it. 404 when none of your visible profiles carries it; 400 when two of them do. (optional) 

            try
            {
                // Calling usage and cost
                GetCallsUsage200Response result = apiInstance.GetCallsUsage(since, until, channel, number, groupBy, profileId, externalId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetCallsUsage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetCallsUsageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Calling usage and cost
    ApiResponse<GetCallsUsage200Response> response = apiInstance.GetCallsUsageWithHttpInfo(since, until, channel, number, groupBy, profileId, externalId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetCallsUsageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **since** | **DateTime?** | Start of the window (inclusive). Default 30 days before &#x60;until&#x60;. | [optional]  |
| **until** | **DateTime?** | End of the window (exclusive). Default now. | [optional]  |
| **channel** | **string?** |  | [optional]  |
| **number** | **string?** | Scope to calls involving this number (typically one of YOUR numbers). E.164, leading + optional. | [optional]  |
| **groupBy** | **string?** |  | [optional]  |
| **profileId** | **string?** | Scope to the calls of this profile. Mutually exclusive with &#x60;externalId&#x60;. 404 when the profile is not in your team or outside a scoped key&#39;s profiles. | [optional]  |
| **externalId** | **string?** | Same as &#x60;profileId&#x60;, naming the profile by the &#x60;externalId&#x60; you set on it. 404 when none of your visible profiles carries it; 400 when two of them do. | [optional]  |

### Return type

[**GetCallsUsage200Response**](GetCallsUsage200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Usage totals (+ breakdown when groupBy is set). |  -  |
| **400** | since must be before until, &#x60;profileId&#x60; together with &#x60;externalId&#x60;, or an &#x60;externalId&#x60; shared by two of your profiles. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | The profile named by &#x60;profileId&#x60; / &#x60;externalId&#x60; is not visible to the caller. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getinboxaddonaccess"></a>
# **GetInboxAddonAccess**
> GetInboxAddonAccess200Response GetInboxAddonAccess ()

Check Inbox add-on access

Whether the caller can use the Inbox (comments, DMs and reviews), and what the inbox add-on would cost on their plan.  A teammate inherits access from the team or workspace that pays (`inheritedFromRootUser`). On current plans the Inbox is included; the add-on is needed only on legacy plans. 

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
    public class GetInboxAddonAccessExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);

            try
            {
                // Check Inbox add-on access
                GetInboxAddonAccess200Response result = apiInstance.GetInboxAddonAccess();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetInboxAddonAccess: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetInboxAddonAccessWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check Inbox add-on access
    ApiResponse<GetInboxAddonAccess200Response> response = apiInstance.GetInboxAddonAccessWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetInboxAddonAccessWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**GetInboxAddonAccess200Response**](GetInboxAddonAccess200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Access and add-on pricing. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getsmsusage"></a>
# **GetSmsUsage**
> GetSmsUsage200Response GetSmsUsage (DateTime? since = null, DateTime? until = null, string? number = null, string? groupBy = null, string? profileId = null, string? externalId = null)

SMS usage (volumes)

Aggregated SMS/MMS volumes across your numbers: sent, received, and total message counts, with an optional breakdown by UTC day or by number. Defaults to the last 30 days.  Volumes only, deliberately: SMS cost is carrier-rated asynchronously and billed to your invoice, so per-message cost is not available here. Calling usage (GET /v1/usage/calls) does include billable cost.  ### Per profile  A message belongs to the profile of the SMS number it went through.  - `profileId` or `externalId` scopes the counts to one profile. Combined with `number`, only that number's messages on that profile count. - `groupBy=profile` returns one group per profile carrying its `profileId` and `externalId`. - Alphanumeric sender IDs sit on no profile, so their messages count in `totals` but in no group. - A profile-scoped API key or member only ever sees its own profiles' messages, with or without a filter (since 1.630.0). Full-access keys and sessions see every number. 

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
    public class GetSmsUsageExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);
            var since = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | Start of the window (inclusive). Default 30 days before `until`. (optional) 
            var until = DateTime.Parse("2013-10-20T19:20:30+01:00");  // DateTime? | End of the window (exclusive). Default now. (optional) 
            var number = "number_example";  // string? | Scope to one of YOUR SMS-enabled numbers (E.164, leading + optional). (optional) 
            var groupBy = "day";  // string? |  (optional) 
            var profileId = "profileId_example";  // string? | Scope to the messages of this profile. Mutually exclusive with `externalId`. 404 when the profile is not in your team or outside a scoped key's profiles. (optional) 
            var externalId = "externalId_example";  // string? | Same as `profileId`, naming the profile by the `externalId` you set on it. 404 when none of your visible profiles carries it; 400 when two of them do. (optional) 

            try
            {
                // SMS usage (volumes)
                GetSmsUsage200Response result = apiInstance.GetSmsUsage(since, until, number, groupBy, profileId, externalId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetSmsUsage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetSmsUsageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // SMS usage (volumes)
    ApiResponse<GetSmsUsage200Response> response = apiInstance.GetSmsUsageWithHttpInfo(since, until, number, groupBy, profileId, externalId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetSmsUsageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **since** | **DateTime?** | Start of the window (inclusive). Default 30 days before &#x60;until&#x60;. | [optional]  |
| **until** | **DateTime?** | End of the window (exclusive). Default now. | [optional]  |
| **number** | **string?** | Scope to one of YOUR SMS-enabled numbers (E.164, leading + optional). | [optional]  |
| **groupBy** | **string?** |  | [optional]  |
| **profileId** | **string?** | Scope to the messages of this profile. Mutually exclusive with &#x60;externalId&#x60;. 404 when the profile is not in your team or outside a scoped key&#39;s profiles. | [optional]  |
| **externalId** | **string?** | Same as &#x60;profileId&#x60;, naming the profile by the &#x60;externalId&#x60; you set on it. 404 when none of your visible profiles carries it; 400 when two of them do. | [optional]  |

### Return type

[**GetSmsUsage200Response**](GetSmsUsage200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Volume totals (+ breakdown when groupBy is set). |  -  |
| **400** | since must be before until, &#x60;profileId&#x60; together with &#x60;externalId&#x60;, or an &#x60;externalId&#x60; shared by two of your profiles. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | &#x60;number&#x60; doesn&#39;t match any of your SMS-enabled numbers, or the profile named by &#x60;profileId&#x60; / &#x60;externalId&#x60; is not visible to the caller. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getusage"></a>
# **GetUsage**
> GetUsage200Response GetUsage (bool? reconcile = null, string? range = null, DateOnly? from = null, DateOnly? to = null, string? granularity = null, string? groupBy = null, string? profileId = null, string? externalId = null, string? accountId = null)

Usage snapshot (default) or billed-spend metering (with params)

Dual-mode endpoint, selected by query params, and fully backward compatible.  ### Without metering params (the default)  Returns the plan / quota / usage snapshot: plan name, billing period, limits, usage counts, access state. Identical to `GET /v1/usage-stats`. Existing integrations keep working unchanged.  ### With `range`, `granularity`, `from`, or `to`  Returns usage METERING: billed spend (USD) by product family over the window, at `day` / `month` / `total` granularity. Product families: `accounts`, `numbers`, `imessage`, `rcs`, `calls`, `sms`, `messages`, `verify`, `dlc`, `xApi`, `ads`, `automations`, `websiteEvents`, `credits`, `other`.  Data comes from the usage-based invoice breakdown (the CHARGE view, which always reconciles with what gets billed). Also served at `GET /v1/usage/daily`.  Usage-based accounts only: legacy Stripe accounts get `{ \"supported\": false, \"days\": [] }`.  ### Attribution (metering mode)  `groupBy=profile|account` adds an `attribution` breakdown of the window's spend per profile or account. It is assembled from your own records and pro-rated against the invoice so `sum(groups) + unattributed` equals `totals` exactly.  `profileId` / `accountId` instead project the whole payload (`days`, `totals`, `lineItems`) onto that one group:  - `peaks`, `callUsage` and `tax` are then `null` (team-level facts). - Projected `days` spread the group's period share over each day (usage is attributed per period, not per day). - `profileId` / `accountId` on their own do not select metering mode: pair them with `range`. - `externalId` names the profile by the id you set on it (`POST /v1/profiles`), so you can bill a tenant without storing our profile id.  With `groupBy=profile`, each group also carries `profileId` and `externalId`.  Profile-scoped API keys and members only see their profiles' groups (`attribution.restricted: true`, with `totals` summing the visible groups).  Credits, managed messages, RCS messages, ad automations, Verify and website events are always unattributed.  iMessage sender and RCS agent fees go to the profile of the sender or agent. Automation runs split each day's fee by that day's runs.  A 10DLC fee goes to a profile only when its registration names one. Registrations filed by API or dashboard belong to the owner and stay unattributed.  A caller that sees the whole workspace gets `restricted: false` and the same `totals` as without `groupBy`.  Since 1.822.0, shares are measured over what the workspace's bill carries (before, over everything its members held in any workspace):  - Its own profiles count, whoever connected their accounts. What its members hold on other bills takes no share. - A profile moved between workspaces counts on each bill for the days it was there. - What the bill carried for a profile that moved out, or still carries from outside the workspace, is `unattributed` and never named.  Since 1.817.0 every billed account has one even price: the window's `accounts` total, after tiers and the monthly credit, divided by the accounts connected now (since 1.822.0, the ones the bill carries). Before, the oldest accounts took the credit and could show $0. Your invoice did not change.  Example: 5 accounts cost $30 minus the $12 credit, $18, so $3.60 each. A profile with 2 of them shows $7.20. In a contract's first month, a credit carried over is unattributed instead, so they show $6.00 each.  Since 1.630.0 a profile-scoped key or member never gets the team payload in metering mode: without `groupBy` or a filter, `days`, `totals` and `lineItems` are projected onto its visible profiles, `peaks`, `callUsage` and `tax` are `null`, and no `attribution` is returned. Full-access keys and sessions keep the team payload.  ### Related endpoints  - Per-domain consumption *volumes*: `GET /v1/usage/calls` and `GET /v1/usage/sms`. - The billing statement (balance, credits, caps, payment status): `GET /v1/billing`. 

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
    public class GetUsageExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);
            var reconcile = true;  // bool? | Snapshot mode only. For Stripe subscription users, `true` forces a subscription reconciliation pass even when cached plan data looks complete.  (optional) 
            var range = "cycle";  // string? | Window to report. `cycle` / `prev-cycle` resolve to the customer's real billing-period bounds (falling back to a trailing 30 days when no invoice exists yet); `7d`…`12mo` are trailing windows; `custom` uses `from` / `to`.  (optional)  (default to cycle)
            var from = DateOnly.Parse("2013-10-20");  // DateOnly? | Inclusive start (UTC date). Required when `range=custom`. (optional) 
            var to = DateOnly.Parse("2013-10-20");  // DateOnly? | Inclusive end (UTC date). Required when `range=custom`. Max span 366 days. (optional) 
            var granularity = "day";  // string? | Bucketing of the `days` series: `day` (one row per UTC day), `month` (one row per calendar month, dated to the 1st), or `total` (no series, read `totals`). Does not affect `totals`.  (optional)  (default to day)
            var groupBy = "profile";  // string? | Metering mode. Adds `attribution`: the window's spend split per profile or per account (keys are ids; resolve names via `GET /v1/profiles` / `GET /v1/accounts`). (optional) 
            var profileId = "profileId_example";  // string? | Metering mode (pair with `range`). Project the payload onto this profile's attributed share. Mutually exclusive with `externalId` and `accountId`, and `groupBy` (if given) must be `profile`; 404 when the profile is not in your team (or outside a scoped key's profiles). (optional) 
            var externalId = "externalId_example";  // string? | Metering mode (pair with `range`). Same as `profileId`, naming the profile by the `externalId` you set on it. Ignored without metering params. 404 when none of your visible profiles carries it; 400 when two of them do (externalId is unique per user, not per team), then filter by `profileId`. (optional) 
            var accountId = "accountId_example";  // string? | Metering mode (pair with `range`). Project the payload onto this account's attributed share. Mutually exclusive with `profileId` and `externalId`, and `groupBy` (if given) must be `account`; 404 when the account is not visible to the caller. (optional) 

            try
            {
                // Usage snapshot (default) or billed-spend metering (with params)
                GetUsage200Response result = apiInstance.GetUsage(reconcile, range, from, to, granularity, groupBy, profileId, externalId, accountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetUsage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetUsageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Usage snapshot (default) or billed-spend metering (with params)
    ApiResponse<GetUsage200Response> response = apiInstance.GetUsageWithHttpInfo(reconcile, range, from, to, granularity, groupBy, profileId, externalId, accountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetUsageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **reconcile** | **bool?** | Snapshot mode only. For Stripe subscription users, &#x60;true&#x60; forces a subscription reconciliation pass even when cached plan data looks complete.  | [optional]  |
| **range** | **string?** | Window to report. &#x60;cycle&#x60; / &#x60;prev-cycle&#x60; resolve to the customer&#39;s real billing-period bounds (falling back to a trailing 30 days when no invoice exists yet); &#x60;7d&#x60;…&#x60;12mo&#x60; are trailing windows; &#x60;custom&#x60; uses &#x60;from&#x60; / &#x60;to&#x60;.  | [optional] [default to cycle] |
| **from** | **DateOnly?** | Inclusive start (UTC date). Required when &#x60;range&#x3D;custom&#x60;. | [optional]  |
| **to** | **DateOnly?** | Inclusive end (UTC date). Required when &#x60;range&#x3D;custom&#x60;. Max span 366 days. | [optional]  |
| **granularity** | **string?** | Bucketing of the &#x60;days&#x60; series: &#x60;day&#x60; (one row per UTC day), &#x60;month&#x60; (one row per calendar month, dated to the 1st), or &#x60;total&#x60; (no series, read &#x60;totals&#x60;). Does not affect &#x60;totals&#x60;.  | [optional] [default to day] |
| **groupBy** | **string?** | Metering mode. Adds &#x60;attribution&#x60;: the window&#39;s spend split per profile or per account (keys are ids; resolve names via &#x60;GET /v1/profiles&#x60; / &#x60;GET /v1/accounts&#x60;). | [optional]  |
| **profileId** | **string?** | Metering mode (pair with &#x60;range&#x60;). Project the payload onto this profile&#39;s attributed share. Mutually exclusive with &#x60;externalId&#x60; and &#x60;accountId&#x60;, and &#x60;groupBy&#x60; (if given) must be &#x60;profile&#x60;; 404 when the profile is not in your team (or outside a scoped key&#39;s profiles). | [optional]  |
| **externalId** | **string?** | Metering mode (pair with &#x60;range&#x60;). Same as &#x60;profileId&#x60;, naming the profile by the &#x60;externalId&#x60; you set on it. Ignored without metering params. 404 when none of your visible profiles carries it; 400 when two of them do (externalId is unique per user, not per team), then filter by &#x60;profileId&#x60;. | [optional]  |
| **accountId** | **string?** | Metering mode (pair with &#x60;range&#x60;). Project the payload onto this account&#39;s attributed share. Mutually exclusive with &#x60;profileId&#x60; and &#x60;externalId&#x60;, and &#x60;groupBy&#x60; (if given) must be &#x60;account&#x60;; 404 when the account is not visible to the caller. | [optional]  |

### Return type

[**GetUsage200Response**](GetUsage200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Snapshot (no metering params) or billed spend by product over the window (with metering params).  |  -  |
| **400** | Invalid query parameter, conflicting filters (&#x60;profileId&#x60; / &#x60;externalId&#x60; / &#x60;accountId&#x60;), or an &#x60;externalId&#x60; shared by two of your profiles. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | The profile (&#x60;profileId&#x60; / &#x60;externalId&#x60;) or account is not visible to the caller. |  -  |
| **429** | The billing backend is rate limiting reads (code &#x60;rate_limited&#x60;). Wait &#x60;Retry-After&#x60; seconds and retry. Before 1.81.0 this surfaced as a 500.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  * Retry-After - Seconds to wait before sending the request again. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getusagestats"></a>
# **GetUsageStats**
> UsageStats GetUsageStats (bool? reconcile = null, string? profileId = null, string? externalId = null)

Get plan and usage snapshot (plan, limits, payment status)

The plan / quota / payment-status snapshot: current plan name, billing period, plan limits, usage counts, and access state.  Identical to a bare `GET /v1/usage` call (this path is its deprecated alias).  ### Related endpoints  - Billed spend by product: call `GET /v1/usage` with `range` / `granularity` params. - Billed spend per profile, by your own `externalId`: `GET /v1/usage?range=cycle&groupBy=profile` ([what each customer costs you](/multi-tenant)). - The statement view (balance, credits, caps, payment status) lives at `GET /v1/billing`.  ### Response shape  The response shape depends on the account's `billingSystem`:  - Stripe users: per-period `usage.uploads` / `usage.profiles` counters. - Usage-based billing users: `usage.connectedAccounts`, `usage.xApiCallsByOperation` (per-operation X API call counts; resolve keys via `GET /v1/billing/x-pricing`), plus a `spend` block with `currentPeriodCents`, `xSpendCents`, and `xSpendLimitCents`.  The legacy `usage.xApiCalls` 3-tier aggregate is still emitted for back-compat. It excludes the $0.200 URL tier and any future tiers, so new clients should consume `xApiCallsByOperation` only.  ### Per profile  `profileId` or `externalId` adds a `profile` block with the counters that are meaningful per profile (`usage.connectedAccounts`). Everything else (plan, limits, uploads, X usage, spend, payment state) stays team-level. These filters work on this path only: a bare `GET /v1/usage` ignores them.  Since 1.630.0 a profile-scoped API key or member gets a `profiles` array with one block per profile it can see (or the single `profile` block when it filters), and `usage.connectedAccounts` / `usage.profiles` count only those profiles.  Plan, billing and payment fields are unchanged. Full-access keys and sessions keep the team counts and get no `profiles` array. 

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
    public class GetUsageStatsExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);
            var reconcile = true;  // bool? | For Stripe subscription users, `true` forces a subscription reconciliation pass even when cached plan data looks complete. Omit the parameter, or pass `false`, to use the default first-time-only reconciliation behavior. Invalid boolean values are rejected.  (optional) 
            var profileId = "profileId_example";  // string? | Add the `profile` block for this profile. Mutually exclusive with `externalId`. 404 when the profile is not in your team or outside a scoped key's profiles. (optional) 
            var externalId = "externalId_example";  // string? | Same as `profileId`, naming the profile by the `externalId` you set on it. 404 when none of your visible profiles carries it; 400 when two of them do. (optional) 

            try
            {
                // Get plan and usage snapshot (plan, limits, payment status)
                UsageStats result = apiInstance.GetUsageStats(reconcile, profileId, externalId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetUsageStats: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetUsageStatsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get plan and usage snapshot (plan, limits, payment status)
    ApiResponse<UsageStats> response = apiInstance.GetUsageStatsWithHttpInfo(reconcile, profileId, externalId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetUsageStatsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **reconcile** | **bool?** | For Stripe subscription users, &#x60;true&#x60; forces a subscription reconciliation pass even when cached plan data looks complete. Omit the parameter, or pass &#x60;false&#x60;, to use the default first-time-only reconciliation behavior. Invalid boolean values are rejected.  | [optional]  |
| **profileId** | **string?** | Add the &#x60;profile&#x60; block for this profile. Mutually exclusive with &#x60;externalId&#x60;. 404 when the profile is not in your team or outside a scoped key&#39;s profiles. | [optional]  |
| **externalId** | **string?** | Same as &#x60;profileId&#x60;, naming the profile by the &#x60;externalId&#x60; you set on it. 404 when none of your visible profiles carries it; 400 when two of them do. | [optional]  |

### Return type

[**UsageStats**](UsageStats.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Usage stats |  -  |
| **400** | Invalid query parameter, &#x60;profileId&#x60; together with &#x60;externalId&#x60;, or an &#x60;externalId&#x60; shared by two of your profiles. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **404** | The user, or the profile named by &#x60;profileId&#x60; / &#x60;externalId&#x60;, was not found.  Code &#x60;user_not_found&#x60;: the user record behind the request was not found. |  -  |
| **429** | The billing backend is rate limiting reads (code &#x60;rate_limited&#x60;). Wait &#x60;Retry-After&#x60; seconds and retry. Before 1.81.0 this surfaced as a 500.  Also sent when the request is over this API key&#39;s own request limit (see &#x60;ApiKeyRateLimited&#x60;): the body is then &#x60;ApiKeyRateLimitError&#x60;, with &#x60;Retry-After&#x60; and &#x60;X-RateLimit-*&#x60; headers. |  * Retry-After - Seconds to wait before sending the request again. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getxapipricing"></a>
# **GetXApiPricing**
> XApiPricing GetXApiPricing ()

Get X API pricing table

Returns Zernio's canonical X API pricing table. Each X action has its own billing product and its own rate, and Zernio passes X API costs through at exact rates with zero markup.  The response is identical for every authenticated user (pricing is universal), so it is safe to cache on the client for the duration of a billing period.  To compute your own per-operation spend, pair this endpoint with `GET /v1/usage-stats`, which returns `usage.xApiCallsByOperation` keyed by the same `operation` field you get here. 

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
    public class GetXApiPricingExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);

            try
            {
                // Get X API pricing table
                XApiPricing result = apiInstance.GetXApiPricing();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.GetXApiPricing: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetXApiPricingWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get X API pricing table
    ApiResponse<XApiPricing> response = apiInstance.GetXApiPricingWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.GetXApiPricingWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**XApiPricing**](XApiPricing.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | X pricing table |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateautoupgrade"></a>
# **UpdateAutoUpgrade**
> UpdateAutoUpgrade200Response UpdateAutoUpgrade (UpdateAutoUpgradeRequest updateAutoUpgradeRequest)

Turn plan auto-upgrade on or off

When on, a legacy paid plan moves to the next tier instead of refusing a post or account over its limit. Set on the account that pays: a billing admin changes the owner's setting.  Only the owner or a billing admin may call this, with a full-access API key: a restricted (`zrk_`) key gets 403. Not available on the Free or Unlimited plans or to AppSumo users (403 `feature_not_available`). 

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
    public class UpdateAutoUpgradeExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);
            var updateAutoUpgradeRequest = new UpdateAutoUpgradeRequest(); // UpdateAutoUpgradeRequest | 

            try
            {
                // Turn plan auto-upgrade on or off
                UpdateAutoUpgrade200Response result = apiInstance.UpdateAutoUpgrade(updateAutoUpgradeRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.UpdateAutoUpgrade: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateAutoUpgradeWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Turn plan auto-upgrade on or off
    ApiResponse<UpdateAutoUpgrade200Response> response = apiInstance.UpdateAutoUpgradeWithHttpInfo(updateAutoUpgradeRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.UpdateAutoUpgradeWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **updateAutoUpgradeRequest** | [**UpdateAutoUpgradeRequest**](UpdateAutoUpgradeRequest.md) |  |  |

### Return type

[**UpdateAutoUpgrade200Response**](UpdateAutoUpgrade200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The new setting. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The caller may not manage billing, the key is restricted, or the plan has no auto-upgrade (&#x60;feature_not_available&#x60;).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatebillingdetails"></a>
# **UpdateBillingDetails**
> BillingDetails UpdateBillingDetails (UpdateBillingDetailsRequest updateBillingDetailsRequest)

Update billing details

Sets the name, address and tax id your invoices are issued to. Omitted fields keep their value; send at least one. Answers the details as saved.  An address is checked with Stripe Tax when it is saved, so one that gives no tax location is refused here instead of on a later invoice.  An address with only `country` (and `postal_code`) clears the street fields. A valid address also lifts a suspension that was only for an invalid billing address.  `taxId` replaces the tax id on file (one at a time); `null` removes it. An EU VAT number is then checked with VIES by Stripe (`verification` on `GET /v1/billing/details`); one VIES confirms makes top-ups reverse charged.  - 400 `invalid_billing_address`: the address gives no tax location. Check the postal code, state and country. Nothing was changed. - 400 `invalid_tax_id`: the tax id is not valid for its type. The address and name, when sent, are already saved. - 400: an empty body, a field out of range or an unsupported `taxId.type`; or billing has no customer yet. - 403: a profile-scoped key, a connect token, or a role that cannot manage the workspace's billing. - 409 `plan_managed_manually`: the plan is managed by the Zernio team; contact support.  Needs an owner, admin or billing admin, signed in or through a full-access key they created. 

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
    public class UpdateBillingDetailsExample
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
            var apiInstance = new UsageApi(httpClient, config, httpClientHandler);
            var updateBillingDetailsRequest = new UpdateBillingDetailsRequest(); // UpdateBillingDetailsRequest | 

            try
            {
                // Update billing details
                BillingDetails result = apiInstance.UpdateBillingDetails(updateBillingDetailsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling UsageApi.UpdateBillingDetails: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateBillingDetailsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update billing details
    ApiResponse<BillingDetails> response = apiInstance.UpdateBillingDetailsWithHttpInfo(updateBillingDetailsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling UsageApi.UpdateBillingDetailsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **updateBillingDetailsRequest** | [**UpdateBillingDetailsRequest**](UpdateBillingDetailsRequest.md) |  |  |

### Return type

[**BillingDetails**](BillingDetails.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The billing details as saved |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The API key, OAuth grant or team member may not perform this operation. Seven cases:  1. The operation&#39;s resource group (see the operation&#39;s x-resource-group) is disabled on the key. Fix: create a key with the group enabled in the dashboard API keys tab and revoke the old one. 2. The operation is admin-plane (x-resource-group admin-plane: API keys, invites, connected apps, member identity), never grantable to restricted keys. The error reads \&quot;Restricted API keys cannot manage API keys, invites, or member identity.\&quot; Fix: a full-access key or the dashboard, never a new restricted key. 3. On webhook subscription writes, delivery-log reads and replays, a named event maps to a resource group the key does not hold. A restricted key can never create or edit a subscription broader than itself (a no-messages key cannot subscribe to, test-fire, redeliver or read logs for message.* events). 4. The key, or a connected app&#39;s grant, can only read the operation&#39;s resource group and the operation writes (POST, PATCH, PUT or DELETE). The error reads \&quot;... can only read the &#39;&lt;group&gt;&#39; resource group\&quot;. Fix: a read-write key with the group enabled, or reconnect the app and grant it write access. 5. The key was handed over (shared with an integration): it reads, publishes and sends, and every other write is refused. The error reads \&quot;A handed-over API key can only read and publish.\&quot; Fix: a current key from the dashboard. 6. The key has read-only permission and the operation writes (POST, PATCH, PUT or DELETE, or one of the few GETs that bill per call). The error reads \&quot;This API key has read-only permission. Use a read-write key to perform this action.\&quot; Fix: a read-write key. 7. The member behind the key has read-only access (viewer or approver) and the operation writes: the error reads \&quot;Your access is read-only.\&quot; An approver can only approve or reject the posts of their profiles. Fix: a key of a member with write access.  Cases 1 to 5 are restricted keys (zrk_ prefix). An OAuth grant is refused the same way when its scopes do not cover the resource group. &#x60;required_group&#x60; is set when a resource group is the reason.  An AI app&#39;s connection (OAuth) is refused in one line that names the area it lacks and where to get it: reconnecting Zernio in the app when that grants the area, otherwise the Zernio dashboard or an API key with the area enabled.  |  -  |
| **409** | Code &#x60;plan_managed_manually&#x60;: the plan is managed by the Zernio team. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

