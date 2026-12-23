# Zernio.Api.LeadGenApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**ArchiveLeadForm**](LeadGenApi.md#archiveleadform) | **DELETE** /v1/ads/lead-forms/{formId} | Archive a lead form |
| [**CountLeads**](LeadGenApi.md#countleads) | **GET** /v1/ads/leads/counts | Count leads by status |
| [**CreateLead**](LeadGenApi.md#createlead) | **POST** /v1/leads | Create a lead from your own form |
| [**CreateLeadForm**](LeadGenApi.md#createleadform) | **POST** /v1/ads/lead-forms | Create a lead form |
| [**CreateTestLead**](LeadGenApi.md#createtestlead) | **POST** /v1/ads/lead-forms/{formId}/test-leads | Create a test lead |
| [**DeleteLead**](LeadGenApi.md#deletelead) | **DELETE** /v1/ads/leads/{id} | Delete a Meta lead |
| [**DeleteTestLead**](LeadGenApi.md#deletetestlead) | **DELETE** /v1/ads/lead-forms/{formId}/test-leads | Delete a test lead |
| [**GetLeadForm**](LeadGenApi.md#getleadform) | **GET** /v1/ads/lead-forms/{formId} | Get a lead form |
| [**ListFormLeads**](LeadGenApi.md#listformleads) | **GET** /v1/ads/lead-forms/{formId}/leads | List leads for a single form |
| [**ListLeadForms**](LeadGenApi.md#listleadforms) | **GET** /v1/ads/lead-forms | List lead forms |
| [**ListLeads**](LeadGenApi.md#listleads) | **GET** /v1/ads/leads | List submitted leads |
| [**UpdateLead**](LeadGenApi.md#updatelead) | **PATCH** /v1/ads/leads/{id} | Update a lead&#39;s status |

<a id="archiveleadform"></a>
# **ArchiveLeadForm**
> ArchiveLeadForm200Response ArchiveLeadForm (string formId, string accountId, bool? stage = null, string? pageId = null)

Archive a lead form

Archives a lead form so it can no longer be used (neither Meta nor LinkedIn allows deleting one).  Neither platform hard-deletes a form; this archives it (Meta status=ARCHIVED; LinkedIn state=ARCHIVED via PARTIAL_UPDATE). Meta forms must belong to the Page the accountId manages. 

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
    public class ArchiveLeadFormExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var formId = "formId_example";  // string | Numeric form id (Meta leadgen_form id or LinkedIn leadForm id).
            var accountId = "accountId_example";  // string | Connected Meta ads, facebook, instagram or linkedin ads account id (selects the platform).  - A Meta ads connection resolves its Page through the Facebook account linked to the same profile. - An Instagram account uses the Page its ads run under: its own linked Page, else the Facebook or business-login Meta ads account on the same profile.
            var stage = true;  // bool? | Send true to store this write as a staged change instead of applying it. The response is `202` with the change, and POST /v1/ads/changes/{changeId}/confirm applies it later. (optional) 
            var pageId = "pageId_example";  // string? | Meta only. Acts on this Facebook Page instead of the connection's default one, for a Facebook or Meta ads connection that manages several Pages (a business login, for example). Must be a Page the connection manages, else a 400. Omit it to use the default Page. (optional) 

            try
            {
                // Archive a lead form
                ArchiveLeadForm200Response result = apiInstance.ArchiveLeadForm(formId, accountId, stage, pageId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.ArchiveLeadForm: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ArchiveLeadFormWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Archive a lead form
    ApiResponse<ArchiveLeadForm200Response> response = apiInstance.ArchiveLeadFormWithHttpInfo(formId, accountId, stage, pageId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.ArchiveLeadFormWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **formId** | **string** | Numeric form id (Meta leadgen_form id or LinkedIn leadForm id). |  |
| **accountId** | **string** | Connected Meta ads, facebook, instagram or linkedin ads account id (selects the platform).  - A Meta ads connection resolves its Page through the Facebook account linked to the same profile. - An Instagram account uses the Page its ads run under: its own linked Page, else the Facebook or business-login Meta ads account on the same profile. |  |
| **stage** | **bool?** | Send true to store this write as a staged change instead of applying it. The response is &#x60;202&#x60; with the change, and POST /v1/ads/changes/{changeId}/confirm applies it later. | [optional]  |
| **pageId** | **string?** | Meta only. Acts on this Facebook Page instead of the connection&#39;s default one, for a Facebook or Meta ads connection that manages several Pages (a business login, for example). Must be a Page the connection manages, else a 400. Omit it to use the default Page. | [optional]  |

### Return type

[**ArchiveLeadForm200Response**](ArchiveLeadForm200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Archived. |  -  |
| **202** | Sent with &#x60;stage: true&#x60;. The change was validated and stored, and nothing was written to the ad network. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Code &#x60;ad_account_not_selected&#x60;. The connection has selected ad accounts (its ad-account scope, set with the dashboard picker or GET /v1/connect/{platform}/ads with adAccountIds) and the targeted ad account is not among them. The connection may not act on it, even though its token can reach it.  &#x60;details&#x60; carries &#x60;accountId&#x60; (the connection), &#x60;adAccountId&#x60; (the refused ad account) and &#x60;selectedAdAccountIds&#x60;.  Fix: add the ad account to the selection (adAccountIds replaces the whole selection, so pass the ids already selected plus this one) or use a connection that has it selected. Connections without a selection keep reaching every ad account their token can manage.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access.  |  -  |
| **404** | No lead form with that id on the Page this account manages. |  -  |
| **409** | The account exists but is disconnected (deactivated, or flagged as needing reconnection). Code &#x60;account_disconnected&#x60;.  &#x60;details&#x60; names the account (&#x60;accountId&#x60;, &#x60;platform&#x60;, &#x60;username&#x60;) with its &#x60;disconnectReason&#x60;, &#x60;disconnectionType&#x60;, &#x60;unhealthySince&#x60; and &#x60;action: reconnect&#x60;.  Reconnect the account (its accountId stays the same), then retry. The disconnect is also sent as the &#x60;account.disconnected&#x60; webhook.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="countleads"></a>
# **CountLeads**
> CountLeads200Response CountLeads (string? accountId = null, string? campaignId = null)

Count leads by status

Counts your team's stored Meta leads per status, for a status filter or a \"new leads\" badge.  Every status is present, with 0 when no lead has it.  Ads access is included on usage-based plans; on a legacy plan, switch to usage-based billing. 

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
    public class CountLeadsExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string? | Count one connected account only. (optional) 
            var campaignId = "campaignId_example";  // string? | The platform campaign id the leads came from. (optional) 

            try
            {
                // Count leads by status
                CountLeads200Response result = apiInstance.CountLeads(accountId, campaignId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.CountLeads: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CountLeadsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Count leads by status
    ApiResponse<CountLeads200Response> response = apiInstance.CountLeadsWithHttpInfo(accountId, campaignId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.CountLeadsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string?** | Count one connected account only. | [optional]  |
| **campaignId** | **string?** | The platform campaign id the leads came from. | [optional]  |

### Return type

[**CountLeads200Response**](CountLeads200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Lead counts. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (included on usage-based plans; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createlead"></a>
# **CreateLead**
> CreateLead200Response CreateLead (CreateLeadRequest createLeadRequest)

Create a lead from your own form

Stores a lead from a form on your own site or app, posted by your backend. It joins the leads from ad networks: it is listed on `GET /v1/ads/leads` (`platform: web`), fires `lead.received`, starts lead workflows, and moves through statuses with `PATCH /v1/ads/leads/{id}`.  - **Lead event.** A `Lead` event is stored and sent through the profile's forwarding rules that take the `form_leads` source, like an event sent to `POST /v1/events`. - **Attribution.** Pass the ad click ids from the landing URL in `clickIds` (a raw `fbclid` becomes Meta's `fbc`) and the Zernio tag's visitor id (`_zid` cookie) in `visitorId`. - **Earlier visits.** Zernio adds the click ids it saw on that visitor's, email's or phone's earlier website visits. Qualifying or converting the lead later sends those ids with the stage event. - **Idempotent by `leadId`.** Posting the same `leadId` again returns the stored lead with `created: false` and sends nothing twice. Without `leadId`, every call creates a lead.  A tracked website can capture form leads without any code: turn on lead capture for the site.  Ads access is included on usage-based plans; on a legacy plan, switch to usage-based billing. 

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
    public class CreateLeadExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var createLeadRequest = new CreateLeadRequest(); // CreateLeadRequest | 

            try
            {
                // Create a lead from your own form
                CreateLead200Response result = apiInstance.CreateLead(createLeadRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.CreateLead: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateLeadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a lead from your own form
    ApiResponse<CreateLead200Response> response = apiInstance.CreateLeadWithHttpInfo(createLeadRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.CreateLeadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createLeadRequest** | [**CreateLeadRequest**](CreateLeadRequest.md) |  |  |

### Return type

[**CreateLead200Response**](CreateLead200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | A lead with this &#x60;leadId&#x60; was already stored: it is returned unchanged. |  -  |
| **201** | The lead was created. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (included on usage-based plans; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The profile is not reachable with this key (&#x60;profile_not_found&#x60;). |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createleadform"></a>
# **CreateLeadForm**
> CreateLeadForm200Response CreateLeadForm (CreateLeadFormRequest createLeadFormRequest)

Create a lead form

Creates a lead form on a Facebook Page or LinkedIn Company Page to collect contact details from ads.  The form content goes inside `platformSpecificData` for both platforms (the shape is selected by the accountId's platform).  Ads access is included on usage-based plans; on a legacy plan, switch to usage-based billing.  NOT idempotent: a retry creates a second form.  ### Meta  Created on the connected Facebook Page (POST /{page-id}/leadgen_forms). `accountId` may be:  - the `metaads` ads connection (its Page comes from the Facebook account linked to the same profile) - an Instagram account (the Page its ads run under: its own linked Page, else the Facebook or business-login Meta ads account on the same profile) - the Facebook account itself  The old top-level Meta fields (questions, thankYou*, contextCard, …) are DEPRECATED but still accepted while platformSpecificData is absent. Mixing both shapes is a 400.  thankYouEnableMessenger, isPhoneSmsVerifyEnabled, shouldEnforceWorkEmail, customDisclaimer, businessPhoneNumber and countryCode are accepted only inside platformSpecificData (top-level is a 400).  Meta prefilled question types (EMAIL, PHONE, FULL_NAME, …) must omit label/key; CUSTOM questions require both.  ### LinkedIn  Created on the ad account's Company Page. LinkedIn exposes only free-text and multiple-choice questions via API (prefilled-from-profile fields are Campaign Manager UI-only). 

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
    public class CreateLeadFormExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var createLeadFormRequest = new CreateLeadFormRequest(); // CreateLeadFormRequest | 

            try
            {
                // Create a lead form
                CreateLeadForm200Response result = apiInstance.CreateLeadForm(createLeadFormRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.CreateLeadForm: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateLeadFormWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a lead form
    ApiResponse<CreateLeadForm200Response> response = apiInstance.CreateLeadFormWithHttpInfo(createLeadFormRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.CreateLeadFormWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createLeadFormRequest** | [**CreateLeadFormRequest**](CreateLeadFormRequest.md) |  |  |

### Return type

[**CreateLeadForm200Response**](CreateLeadForm200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Created form. |  -  |
| **202** | Sent with &#x60;stage: true&#x60;. The change was validated and stored, and nothing was written to the ad network. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Forbidden. One of:  - Ads access required (included on usage-based plans; on a legacy plan, switch to usage-based billing). - Code &#x60;ad_account_not_selected&#x60;: the connection has selected ad accounts and the ad account this request targets is not among them. &#x60;details&#x60; carries &#x60;accountId&#x60;, &#x60;adAccountId&#x60; and &#x60;selectedAdAccountIds&#x60;.  To fix &#x60;ad_account_not_selected&#x60;, add the ad account to the selection (GET /v1/connect/{platform}/ads with adAccountIds, which replaces the selection) or use a connection that has it selected.  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **409** | The account exists but is disconnected (deactivated, or flagged as needing reconnection). Code &#x60;account_disconnected&#x60;.  &#x60;details&#x60; names the account (&#x60;accountId&#x60;, &#x60;platform&#x60;, &#x60;username&#x60;) with its &#x60;disconnectReason&#x60;, &#x60;disconnectionType&#x60;, &#x60;unhealthySince&#x60; and &#x60;action: reconnect&#x60;.  Reconnect the account (its accountId stays the same), then retry. The disconnect is also sent as the &#x60;account.disconnected&#x60; webhook.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **422** | Meta rejected the lead form. Code 3 is Meta&#39;s generic app-capability error and does not name a field; when the request set isPhoneSmsVerifyEnabled, the response names that field as the one to drop first. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createtestlead"></a>
# **CreateTestLead**
> CreateTestLead200Response CreateTestLead (string formId, CreateTestLeadRequest createTestLeadRequest)

Create a test lead

Submits a test lead to a Meta lead form so you can check your lead retrieval without running ads.  Submits a test lead against the form (POST /{form-id}/test_leads) to exercise retrieval without waiting for real ad impressions. Meta allows one test lead per form at a time. 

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
    public class CreateTestLeadExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var formId = "formId_example";  // string | 
            var createTestLeadRequest = new CreateTestLeadRequest(); // CreateTestLeadRequest | 

            try
            {
                // Create a test lead
                CreateTestLead200Response result = apiInstance.CreateTestLead(formId, createTestLeadRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.CreateTestLead: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateTestLeadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a test lead
    ApiResponse<CreateTestLead200Response> response = apiInstance.CreateTestLeadWithHttpInfo(formId, createTestLeadRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.CreateTestLeadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **formId** | **string** |  |  |
| **createTestLeadRequest** | [**CreateTestLeadRequest**](CreateTestLeadRequest.md) |  |  |

### Return type

[**CreateTestLead200Response**](CreateTestLead200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Test lead created. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (code &#x60;ads_addon_required&#x60;). Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account exists but is disconnected (deactivated, or flagged as needing reconnection). Code &#x60;account_disconnected&#x60;.  &#x60;details&#x60; names the account (&#x60;accountId&#x60;, &#x60;platform&#x60;, &#x60;username&#x60;) with its &#x60;disconnectReason&#x60;, &#x60;disconnectionType&#x60;, &#x60;unhealthySince&#x60; and &#x60;action: reconnect&#x60;.  Reconnect the account (its accountId stays the same), then retry. The disconnect is also sent as the &#x60;account.disconnected&#x60; webhook.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletelead"></a>
# **DeleteLead**
> DeleteLead200Response DeleteLead (string id, string? accountId = null)

Delete a Meta lead

Permanently erases one Meta lead from Zernio, with its answers, consent responses and status, and asks Meta to delete it too. Use it for a data erasure request.  Zernio's copy is erased whatever Meta answers. `metaDeletion` says what happened on Meta:  - `deleted`: Meta removed the lead. - `not_found`: Meta no longer has the lead, or the connection can no longer read it. - `kept`: Meta refused and still holds the lead. Meta deletes test leads through the API but can keep real ones until its own retention expires them. Delete it in Meta's Leads Center too. Until then, a lead among the form's newest can be stored again by the next lead sync. - `failed`: Meta could not be reached (an expired token or a disconnected Page, for example). `metaError` carries the reason. The lead may still be on Meta, so a later lead sync can store it again, as with `kept`.  Contacts, conversations and conversion events created from the lead are not erased. `lead.received` webhooks already delivered stay with their receiver.  `{id}` is the Zernio lead id or the Meta `leadgenId` together with the `accountId` query parameter. Only Meta leads (`platform: facebook`) can be deleted; any other lead is a 400.  Ads access is included on usage-based plans; on a legacy plan, switch to usage-based billing. 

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
    public class DeleteLeadExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | Zernio lead id, or the Meta leadgenId (then accountId is required).
            var accountId = "accountId_example";  // string? | Required when `{id}` is a Meta leadgenId: the facebook or metaads account that received the lead. (optional) 

            try
            {
                // Delete a Meta lead
                DeleteLead200Response result = apiInstance.DeleteLead(id, accountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.DeleteLead: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteLeadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a Meta lead
    ApiResponse<DeleteLead200Response> response = apiInstance.DeleteLeadWithHttpInfo(id, accountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.DeleteLeadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | Zernio lead id, or the Meta leadgenId (then accountId is required). |  |
| **accountId** | **string?** | Required when &#x60;{id}&#x60; is a Meta leadgenId: the facebook or metaads account that received the lead. | [optional]  |

### Return type

[**DeleteLead200Response**](DeleteLead200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The lead was erased from Zernio. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (included on usage-based plans; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | Lead not found or not accessible. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deletetestlead"></a>
# **DeleteTestLead**
> DeleteTestLead200Response DeleteTestLead (string formId, string accountId, string? leadId = null)

Delete a test lead

Deletes the test lead on a Meta lead form so you can submit a new one (Meta allows only one at a time).  Removes a test lead created for the form (DELETE /{leadgen_id}). Meta keeps one test lead per form and refuses a second until the first is gone.  - The same test lead appears in Meta's Lead Ads Testing Tool. - Meta only deletes test leads; a real lead is refused. 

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
    public class DeleteTestLeadExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var formId = "formId_example";  // string | 
            var accountId = "accountId_example";  // string | The facebook or metaads account whose Page owns the form.
            var leadId = "leadId_example";  // string? | The test lead id returned by createTestLead (or shown in the Testing Tool). Omitted = the test lead currently on the form. (optional) 

            try
            {
                // Delete a test lead
                DeleteTestLead200Response result = apiInstance.DeleteTestLead(formId, accountId, leadId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.DeleteTestLead: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteTestLeadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a test lead
    ApiResponse<DeleteTestLead200Response> response = apiInstance.DeleteTestLeadWithHttpInfo(formId, accountId, leadId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.DeleteTestLeadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **formId** | **string** |  |  |
| **accountId** | **string** | The facebook or metaads account whose Page owns the form. |  |
| **leadId** | **string?** | The test lead id returned by createTestLead (or shown in the Testing Tool). Omitted &#x3D; the test lead currently on the form. | [optional]  |

### Return type

[**DeleteTestLead200Response**](DeleteTestLead200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Test lead deleted. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (code &#x60;ads_addon_required&#x60;). Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The form has no test lead. |  -  |
| **409** | The account exists but is disconnected (deactivated, or flagged as needing reconnection). Code &#x60;account_disconnected&#x60;.  &#x60;details&#x60; names the account (&#x60;accountId&#x60;, &#x60;platform&#x60;, &#x60;username&#x60;) with its &#x60;disconnectReason&#x60;, &#x60;disconnectionType&#x60;, &#x60;unhealthySince&#x60; and &#x60;action: reconnect&#x60;.  Reconnect the account (its accountId stays the same), then retry. The disconnect is also sent as the &#x60;account.disconnected&#x60; webhook.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getleadform"></a>
# **GetLeadForm**
> GetLeadForm200Response GetLeadForm (string formId, string accountId, string? pageId = null, string? fields = null)

Get a lead form

Shows a lead form in full, including its questions and thank-you page.  Returns the full form, including the thank-you page, so a form can be diffed against what was created. Meta forms are scoped to the Page the accountId manages: a form on any other Page is a 404, never a read. 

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
    public class GetLeadFormExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var formId = "formId_example";  // string | Numeric form id (Meta leadgen_form id or LinkedIn leadForm id).
            var accountId = "accountId_example";  // string | Connected Meta ads, facebook, instagram or linkedin ads account id (selects the platform).  - Meta ads connection: resolves its Page through the Facebook account linked to the same profile. - Instagram account: uses the Page its ads run under (its own linked Page, else the Facebook or business-login Meta ads account on the same profile).
            var pageId = "pageId_example";  // string? | Meta only. Acts on this Facebook Page instead of the connection's default one, for a Facebook or Meta ads connection that manages several Pages (a business login, for example). Must be a Page the connection manages, else a 400. Omit it to use the default Page. (optional) 
            var fields = name,thank_you_page{title,body,button_type,website_url};  // string? | Meta only. A Graph field selection for GET /{form-id}, replacing the default projection, so fields Meta adds later are reachable without an API change.  - Field names, commas and {} expansion only. Anything else (Graph field modifiers such as .limit(), or characters that could open another query parameter) is a 400. - `privacy_policy` and `custom_disclaimer` work as you named them on create: they are read from `legal_content` and returned under that name, unless `fields` also names `legal_content`. - A name Meta cannot read is a 400 `invalid_field_value` on `fields`, saying what to use instead when there is a known name. `is_phone_sms_verify_enabled` and `should_enforce_work_email` can be set on create but never read. - Ownership of the form is verified before the selection runs, so this cannot reach any Page but the one accountId manages.  (optional) 

            try
            {
                // Get a lead form
                GetLeadForm200Response result = apiInstance.GetLeadForm(formId, accountId, pageId, fields);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.GetLeadForm: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetLeadFormWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a lead form
    ApiResponse<GetLeadForm200Response> response = apiInstance.GetLeadFormWithHttpInfo(formId, accountId, pageId, fields);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.GetLeadFormWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **formId** | **string** | Numeric form id (Meta leadgen_form id or LinkedIn leadForm id). |  |
| **accountId** | **string** | Connected Meta ads, facebook, instagram or linkedin ads account id (selects the platform).  - Meta ads connection: resolves its Page through the Facebook account linked to the same profile. - Instagram account: uses the Page its ads run under (its own linked Page, else the Facebook or business-login Meta ads account on the same profile). |  |
| **pageId** | **string?** | Meta only. Acts on this Facebook Page instead of the connection&#39;s default one, for a Facebook or Meta ads connection that manages several Pages (a business login, for example). Must be a Page the connection manages, else a 400. Omit it to use the default Page. | [optional]  |
| **fields** | **string?** | Meta only. A Graph field selection for GET /{form-id}, replacing the default projection, so fields Meta adds later are reachable without an API change.  - Field names, commas and {} expansion only. Anything else (Graph field modifiers such as .limit(), or characters that could open another query parameter) is a 400. - &#x60;privacy_policy&#x60; and &#x60;custom_disclaimer&#x60; work as you named them on create: they are read from &#x60;legal_content&#x60; and returned under that name, unless &#x60;fields&#x60; also names &#x60;legal_content&#x60;. - A name Meta cannot read is a 400 &#x60;invalid_field_value&#x60; on &#x60;fields&#x60;, saying what to use instead when there is a known name. &#x60;is_phone_sms_verify_enabled&#x60; and &#x60;should_enforce_work_email&#x60; can be set on create but never read. - Ownership of the form is verified before the selection runs, so this cannot reach any Page but the one accountId manages.  | [optional]  |

### Return type

[**GetLeadForm200Response**](GetLeadForm200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Form metadata. Meta forms follow MetaLeadForm; LinkedIn forms return LinkedIn&#39;s own adForm shape. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (code &#x60;ads_addon_required&#x60;). Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | No lead form with that id on the Page this account manages. |  -  |
| **409** | The account exists but is disconnected (deactivated, or flagged as needing reconnection). Code &#x60;account_disconnected&#x60;.  &#x60;details&#x60; names the account (&#x60;accountId&#x60;, &#x60;platform&#x60;, &#x60;username&#x60;) with its &#x60;disconnectReason&#x60;, &#x60;disconnectionType&#x60;, &#x60;unhealthySince&#x60; and &#x60;action: reconnect&#x60;.  Reconnect the account (its accountId stays the same), then retry. The disconnect is also sent as the &#x60;account.disconnected&#x60; webhook. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listformleads"></a>
# **ListFormLeads**
> ListFormLeads200Response ListFormLeads (string formId, string accountId, string? pageId = null, int? limit = null, string? cursor = null, int? since = null)

List leads for a single form

Lists the leads submitted through one Meta lead form.  It serves the leads Zernio stored when the form has at least one stored lead matching `since`, newest stored first. Otherwise it reads them live from Meta. No parameter forces a live read, but a `since` later than every stored lead reads the first page live.  Stored reads are all or nothing per form: once a stored lead matches, a lead the webhook missed appears only after recovery stores it.  ### Accounts  Accepts either of these with leads_retrieval access to the form:  - a Facebook account - a metaads business-login account, which uses its system-user token without a posting parent  ### Freshness  Leads are stored within seconds through Meta's webhook. A recovery pass stores the leads the webhook missed and sends them as `lead.received` too.  Recovered leads usually arrive within 15 minutes for Pages with a lead in the last 7 days, up to 4 hours for Pages with forms but no recent lead, and up to 3 days for a Page's first lead form. Failing Meta reads add up to 24 hours.  Reading this endpoint does not trigger that pass. A live read that finds leads only moves the Page's next pass forward.  No mode guarantees that every lead submitted in the last few minutes is on a page. To close a recovery window, read again from the start after the Page's next pass and deduplicate on `id`.  ### What recovery skips  For a form with no stored lead, recovery reaches back 7 days. It reads only the first 200 forms Meta lists for a Page and skips archived or deleted forms. It stores at most 50 new leads per form per pass, leaving the rest for the next pass.  A form whose missed backlog is too deep to page through is skipped and logged, so recovery is not proof that every lead is stored.  ### meta.lastCheckedAt  For stored leads, it is when the recovery pass last ran for the Page. That includes a pass that failed, and one parked because the account or the Page token is missing, which reads no forms. A pass cut short by the recovery job's time budget is not recorded.  Passes can also skip forms, so the value can be recent while leads are missing, including on an empty page. It is `null` when the account has had no pass.  For live reads, it is when Meta was read. With content retained, that read is cached for 5 minutes. With zero content retention, every read is live and uncached.  ### Paging  Pass `pagination.cursor` back as `cursor` while `hasMore` is true. Pages are not a snapshot: leads stored after the first page, recovered ones included, sort first and appear only when you read from the start again. Deduplicate on `id`.  Stored pages walk Zernio's own ids, so a resumed cursor neither skips nor repeats leads that were stored when the walk started. `since` filters on Meta's created time.  Live pages follow Meta's cursor and each page is cached separately for up to 5 minutes, so one walk can mix moments.  A live cursor stays live even once leads are stored. A stored cursor does not survive a switch to zero content retention mid-walk: start again from the first page.  ### Zero content retention  Every page is read live from Meta, uncached, and nothing is stored. Completeness is what Meta returns. As on every live page, leads come without `leadId` and `status`, `createdTime` is Meta's and `lastCheckedAt` is the time of that read.  The 48-hour sweep in the leads docs is about `lead.received` webhook delivery, not this endpoint.  ### Limits  `limit` is 1 to 100 (default 25). The plan's per-minute API rate limit applies, and live reads also count against Meta's own limits.  The route needs ads access and has no per-request charge. Zernio does not expire stored leads on a schedule; live reads return what Meta still holds. 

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
    public class ListFormLeadsExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var formId = "formId_example";  // string | 
            var accountId = "accountId_example";  // string | 
            var pageId = "pageId_example";  // string? | Meta only. Reads a form on this Facebook Page instead of the connection's default one, with that Page's token. Must be a Page the connection manages, else a 400, and the form must belong to it, else a 404. (optional) 
            var limit = 25;  // int? |  (optional)  (default to 25)
            var cursor = "cursor_example";  // string? | The pagination.cursor of the previous page. (optional) 
            var since = 56;  // int? | Unix seconds. (optional) 

            try
            {
                // List leads for a single form
                ListFormLeads200Response result = apiInstance.ListFormLeads(formId, accountId, pageId, limit, cursor, since);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.ListFormLeads: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListFormLeadsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List leads for a single form
    ApiResponse<ListFormLeads200Response> response = apiInstance.ListFormLeadsWithHttpInfo(formId, accountId, pageId, limit, cursor, since);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.ListFormLeadsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **formId** | **string** |  |  |
| **accountId** | **string** |  |  |
| **pageId** | **string?** | Meta only. Reads a form on this Facebook Page instead of the connection&#39;s default one, with that Page&#39;s token. Must be a Page the connection manages, else a 400, and the form must belong to it, else a 404. | [optional]  |
| **limit** | **int?** |  | [optional] [default to 25] |
| **cursor** | **string?** | The pagination.cursor of the previous page. | [optional]  |
| **since** | **int?** | Unix seconds. | [optional]  |

### Return type

[**ListFormLeads200Response**](ListFormLeads200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Leads for the form. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (code &#x60;ads_addon_required&#x60;). Included on usage-based plans; on a legacy plan, switch to usage-based billing.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is disconnected (deactivated, or flagged as needing reconnection). Code &#x60;account_disconnected&#x60;.  &#x60;details&#x60; names the account (&#x60;accountId&#x60;, &#x60;platform&#x60;, &#x60;username&#x60;) with its &#x60;disconnectReason&#x60;, &#x60;disconnectionType&#x60;, &#x60;unhealthySince&#x60; and &#x60;action: reconnect&#x60;.  Reconnect the account (its accountId stays the same), then retry. The disconnect is also sent as the &#x60;account.disconnected&#x60; webhook. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listleadforms"></a>
# **ListLeadForms**
> ListLeadForms200Response ListLeadForms (string accountId, string? adAccountId = null, string? pageId = null, int? limit = null, string? cursor = null)

List lead forms

Lists the lead forms on a Facebook Page or LinkedIn Company Page.  Meta: forms on the connected Facebook Page. Pass either the `metaads` ads connection (the Page is taken from the Facebook account linked to it) or the Facebook account itself. LinkedIn: forms owned by the ad account's Company Page. Pass `adAccountId` (LinkedIn forms are org-owned).  Ads access is included on usage-based plans; on a legacy plan, switch to usage-based billing. 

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
    public class ListLeadFormsExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | Connected Meta ads, Facebook, Instagram or LinkedIn ads account ID.  - Meta ads connection: resolves its Page through the Facebook account linked to the same profile. - Instagram account: uses the Page its ads run under (its own linked Page, else the Facebook or business-login Meta ads account on the same profile).
            var adAccountId = "adAccountId_example";  // string? | LinkedIn only: the LinkedIn ad account id (used to resolve the owning organization). Required for LinkedIn. (optional) 
            var pageId = "pageId_example";  // string? | Meta only. Acts on this Facebook Page instead of the connection's default one, for a Facebook or Meta ads connection that manages several Pages (a business login, for example). Must be a Page the connection manages, else a 400. Omit it to use the default Page. (optional) 
            var limit = 25;  // int? |  (optional)  (default to 25)
            var cursor = "cursor_example";  // string? |  (optional) 

            try
            {
                // List lead forms
                ListLeadForms200Response result = apiInstance.ListLeadForms(accountId, adAccountId, pageId, limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.ListLeadForms: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListLeadFormsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List lead forms
    ApiResponse<ListLeadForms200Response> response = apiInstance.ListLeadFormsWithHttpInfo(accountId, adAccountId, pageId, limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.ListLeadFormsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | Connected Meta ads, Facebook, Instagram or LinkedIn ads account ID.  - Meta ads connection: resolves its Page through the Facebook account linked to the same profile. - Instagram account: uses the Page its ads run under (its own linked Page, else the Facebook or business-login Meta ads account on the same profile). |  |
| **adAccountId** | **string?** | LinkedIn only: the LinkedIn ad account id (used to resolve the owning organization). Required for LinkedIn. | [optional]  |
| **pageId** | **string?** | Meta only. Acts on this Facebook Page instead of the connection&#39;s default one, for a Facebook or Meta ads connection that manages several Pages (a business login, for example). Must be a Page the connection manages, else a 400. Omit it to use the default Page. | [optional]  |
| **limit** | **int?** |  | [optional] [default to 25] |
| **cursor** | **string?** |  | [optional]  |

### Return type

[**ListLeadForms200Response**](ListLeadForms200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Forms list. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (included on usage-based plans; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is disconnected (deactivated, or flagged as needing reconnection). Code &#x60;account_disconnected&#x60;.  &#x60;details&#x60; names the account (&#x60;accountId&#x60;, &#x60;platform&#x60;, &#x60;username&#x60;) with its &#x60;disconnectReason&#x60;, &#x60;disconnectionType&#x60;, &#x60;unhealthySince&#x60; and &#x60;action: reconnect&#x60;.  Reconnect the account (its accountId stays the same), then retry. The disconnect is also sent as the &#x60;account.disconnected&#x60; webhook. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listleads"></a>
# **ListLeads**
> ListLeads200Response ListLeads (string? formId = null, string? accountId = null, string? accountIds = null, string? status = null, string? campaignId = null, string? platform = null, string? q = null, string? adAccountId = null, int? limit = null, int? since = null, string? cursor = null)

List submitted leads

Lists the leads submitted through your Meta, Google or LinkedIn lead forms, newest first.  Returns submitted Lead Gen leads for your team, newest-first, with keyset pagination on `cursor`.  Ads access is included on usage-based plans; on a legacy plan, switch to usage-based billing.  ### Meta (default)  Leads are served from the persisted cache, ingested in real time from the `leadgen` webhook.  ### Google  Google lead form submissions are stored like Meta leads and listed with them, usually within 15 minutes of the submission.  - Each lead says its network in `platform` (`meta`, `google`, `linkedin`), and `platform=google` lists only Google leads. - `leadgenId` is the submission id and `formId` the lead form asset id. - Answers are keyed like Meta's (`email`, `phone_number`, `full_name`), custom questions by their text. - Statuses work as for Meta leads.  ### LinkedIn  LinkedIn lead form responses are also stored and listed with the other networks (`platform: linkedin`), usually within 15 minutes, once they reach Zernio. So are TikTok Instant Form leads (`platform: tiktok`), as TikTok sends them.  When `accountId` is a LinkedIn ads account, `adAccountId` is required. Leads are fetched live from LinkedIn's `leadFormResponses`: LinkedIn has no webhook and enforces 90-day retention, so nothing is persisted.  Reading LinkedIn responses needs the `r_marketing_leadgen_automation` permission. Accounts connected before it was added must reconnect. 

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
    public class ListLeadsExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var formId = "formId_example";  // string? | Filter to a single lead form. (optional) 
            var accountId = "accountId_example";  // string? | Filter to a single connected account. LinkedIn ads accounts switch to the live fetch. (optional) 
            var accountIds = "accountIds_example";  // string? | Meta only. Comma-separated connected account ids, to list several accounts at once. Without accountId or accountIds every account of the team is listed. (optional) 
            var status = new,contacted;  // string? | Meta only. Comma-separated lead statuses: new, contacted, unreachable, qualified, converted, disqualified. (optional) 
            var campaignId = "campaignId_example";  // string? | Meta only. The platform campaign id the lead came from. (optional) 
            var platform = "meta";  // string? | Only leads of this network.  - `web`: your own website and API forms. - `meta` and `google` list stored leads of that network (no LinkedIn live fetch). - `linkedin` requires accountId to be a LinkedIn ads connection (400 otherwise).  Without it, every stored network is listed, and an accountId that is a LinkedIn ads connection switches to the live fetch. (optional) 
            var q = "q_example";  // string? | Meta only. Case-insensitive text search over the lead's answers and the form name. (optional) 
            var adAccountId = "adAccountId_example";  // string? | LinkedIn only: the LinkedIn ad account id whose responses to read (owner-scoped finder). (optional) 
            var limit = 25;  // int? |  (optional)  (default to 25)
            var since = 1757404800;  // int? | Unix seconds; only leads created at/after this timestamp. Millisecond timestamps return 400 with instructions to divide by 1000. (optional) 
            var cursor = "cursor_example";  // string? | Keyset cursor from a previous response's pagination.cursor (Meta: AdLead id; LinkedIn: numeric start offset). (optional) 

            try
            {
                // List submitted leads
                ListLeads200Response result = apiInstance.ListLeads(formId, accountId, accountIds, status, campaignId, platform, q, adAccountId, limit, since, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.ListLeads: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListLeadsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List submitted leads
    ApiResponse<ListLeads200Response> response = apiInstance.ListLeadsWithHttpInfo(formId, accountId, accountIds, status, campaignId, platform, q, adAccountId, limit, since, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.ListLeadsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **formId** | **string?** | Filter to a single lead form. | [optional]  |
| **accountId** | **string?** | Filter to a single connected account. LinkedIn ads accounts switch to the live fetch. | [optional]  |
| **accountIds** | **string?** | Meta only. Comma-separated connected account ids, to list several accounts at once. Without accountId or accountIds every account of the team is listed. | [optional]  |
| **status** | **string?** | Meta only. Comma-separated lead statuses: new, contacted, unreachable, qualified, converted, disqualified. | [optional]  |
| **campaignId** | **string?** | Meta only. The platform campaign id the lead came from. | [optional]  |
| **platform** | **string?** | Only leads of this network.  - &#x60;web&#x60;: your own website and API forms. - &#x60;meta&#x60; and &#x60;google&#x60; list stored leads of that network (no LinkedIn live fetch). - &#x60;linkedin&#x60; requires accountId to be a LinkedIn ads connection (400 otherwise).  Without it, every stored network is listed, and an accountId that is a LinkedIn ads connection switches to the live fetch. | [optional]  |
| **q** | **string?** | Meta only. Case-insensitive text search over the lead&#39;s answers and the form name. | [optional]  |
| **adAccountId** | **string?** | LinkedIn only: the LinkedIn ad account id whose responses to read (owner-scoped finder). | [optional]  |
| **limit** | **int?** |  | [optional] [default to 25] |
| **since** | **int?** | Unix seconds; only leads created at/after this timestamp. Millisecond timestamps return 400 with instructions to divide by 1000. | [optional]  |
| **cursor** | **string?** | Keyset cursor from a previous response&#39;s pagination.cursor (Meta: AdLead id; LinkedIn: numeric start offset). | [optional]  |

### Return type

[**ListLeads200Response**](ListLeads200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Lead list. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (included on usage-based plans; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;ads_addon_required&#x60; when the account has no ads access (usage-based plans include it; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **502** | The platform returned a server error. |  -  |
| **503** | An upstream service or database is temporarily unavailable. Retry after the indicated delay. A timed-out write may have completed upstream; check its outcome before resubmitting. |  * Retry-After - Minimum delay in seconds before retrying. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updatelead"></a>
# **UpdateLead**
> UpdateLead200Response UpdateLead (string id, UpdateLeadRequest updateLeadRequest)

Update a lead's status

Sets the status of a lead (and optionally its value) so you can track it from lead to sale.  Moving a lead to `qualified` stores a `QualifiedLead` event, and to `converted` a `Purchase` with the lead's value. Moving away from a stage retracts its event.  Each stage event is also sent to the ad platforms, but only through the forwarding rules that list that event name in `eventNames`. A rule taking every event name never gets them, so a won lead is never counted as a second sale next to your store's or Stripe's own.  Meta leads are matched by their lead id. Website and API form leads (`platform: web`) are matched by the email, phone and ad click ids they arrived with, and are sent under the `form_leads` source.  `{id}` is the Zernio lead id (`id` on `GET /v1/ads/leads`, `leadId` on `GET /v1/ads/lead-forms/{formId}/leads`) or the Meta `leadgenId` together with `accountId` in the body.  Ads access is included on usage-based plans; on a legacy plan, switch to usage-based billing. 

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
    public class UpdateLeadExample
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
            var apiInstance = new LeadGenApi(httpClient, config, httpClientHandler);
            var id = "id_example";  // string | Zernio lead id, or the Meta leadgenId (then accountId is required).
            var updateLeadRequest = new UpdateLeadRequest(); // UpdateLeadRequest | 

            try
            {
                // Update a lead's status
                UpdateLead200Response result = apiInstance.UpdateLead(id, updateLeadRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling LeadGenApi.UpdateLead: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateLeadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a lead's status
    ApiResponse<UpdateLead200Response> response = apiInstance.UpdateLeadWithHttpInfo(id, updateLeadRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling LeadGenApi.UpdateLeadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | Zernio lead id, or the Meta leadgenId (then accountId is required). |  |
| **updateLeadRequest** | [**UpdateLeadRequest**](UpdateLeadRequest.md) |  |  |

### Return type

[**UpdateLead200Response**](UpdateLead200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The updated lead. |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Ads access required (included on usage-based plans; on a legacy plan, switch to usage-based billing).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | Lead not found or not accessible. |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

