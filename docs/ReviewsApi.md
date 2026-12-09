# Zernio.Api.ReviewsApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteInboxReviewReply**](ReviewsApi.md#deleteinboxreviewreply) | **DELETE** /v1/inbox/reviews/{reviewId}/reply | Delete review reply |
| [**ListInboxReviews**](ReviewsApi.md#listinboxreviews) | **GET** /v1/inbox/reviews | List reviews |
| [**ReplyToInboxReview**](ReviewsApi.md#replytoinboxreview) | **POST** /v1/inbox/reviews/{reviewId}/reply | Reply to review |

<a id="deleteinboxreviewreply"></a>
# **DeleteInboxReviewReply**
> DeleteInboxReviewReply200Response DeleteInboxReviewReply (string reviewId, DeleteInboxReviewReplyRequest deleteInboxReviewReplyRequest)

Delete review reply

Delete a reply to a review (Google Business Profile only). Requires accountId in request body.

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
    public class DeleteInboxReviewReplyExample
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
            var apiInstance = new ReviewsApi(httpClient, config, httpClientHandler);
            var reviewId = "reviewId_example";  // string | 
            var deleteInboxReviewReplyRequest = new DeleteInboxReviewReplyRequest(); // DeleteInboxReviewReplyRequest | 

            try
            {
                // Delete review reply
                DeleteInboxReviewReply200Response result = apiInstance.DeleteInboxReviewReply(reviewId, deleteInboxReviewReplyRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ReviewsApi.DeleteInboxReviewReply: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteInboxReviewReplyWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete review reply
    ApiResponse<DeleteInboxReviewReply200Response> response = apiInstance.DeleteInboxReviewReplyWithHttpInfo(reviewId, deleteInboxReviewReplyRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ReviewsApi.DeleteInboxReviewReplyWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **reviewId** | **string** |  |  |
| **deleteInboxReviewReplyRequest** | [**DeleteInboxReviewReplyRequest**](DeleteInboxReviewReplyRequest.md) |  |  |

### Return type

[**DeleteInboxReviewReply200Response**](DeleteInboxReviewReply200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Reply deleted |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Inbox add-on required (legacy plans only; usage-based plans include the Inbox)  Also 403 &#x60;INBOX_REQUIRED&#x60; when the account has no Inbox access (legacy plans need the Inbox add-on; &#x60;trialAvailable&#x60; says whether a trial can start).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The platform no longer has this review or its reply. Permanent: do not retry. |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **502** | The platform failed the call (upstream 5xx or an unreadable response). Transient: safe to retry with backoff. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listinboxreviews"></a>
# **ListInboxReviews**
> ListInboxReviews200Response ListInboxReviews (string? profileId = null, string? platform = null, int? minRating = null, int? maxRating = null, bool? hasReply = null, string? sortBy = null, string? sortOrder = null, int? limit = null, string? cursor = null, string? accountId = null)

List reviews

Fetch reviews from all connected Facebook Pages and Google Business Profile accounts. Aggregates data with filtering and sorting options. Supported platforms: Facebook, Google Business Profile.  Each account's reviews are read from the platform page by page within a 20-second budget per request, so very large accounts can come back truncated; those accounts are listed in meta.truncatedAccounts. Each account's listing is cached for up to 60 seconds. 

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
    public class ListInboxReviewsExample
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
            var apiInstance = new ReviewsApi(httpClient, config, httpClientHandler);
            var profileId = "profileId_example";  // string? |  (optional) 
            var platform = "facebook";  // string? |  (optional) 
            var minRating = 56;  // int? | Reviews without a star rating (Facebook recommendations) never match. (optional) 
            var maxRating = 56;  // int? | Reviews without a star rating (Facebook recommendations) never match. (optional) 
            var hasReply = true;  // bool? | Filter by reply status (optional) 
            var sortBy = "date";  // string? | rating puts reviews without a star rating last in both orders. (optional)  (default to date)
            var sortOrder = "asc";  // string? |  (optional)  (default to desc)
            var limit = 25;  // int? |  (optional)  (default to 25)
            var cursor = "cursor_example";  // string? | Pass back pagination.nextCursor of the previous page unchanged, with the same sortBy and sortOrder. (optional) 
            var accountId = "accountId_example";  // string? | One account id, or several comma-separated. (optional) 

            try
            {
                // List reviews
                ListInboxReviews200Response result = apiInstance.ListInboxReviews(profileId, platform, minRating, maxRating, hasReply, sortBy, sortOrder, limit, cursor, accountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ReviewsApi.ListInboxReviews: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListInboxReviewsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List reviews
    ApiResponse<ListInboxReviews200Response> response = apiInstance.ListInboxReviewsWithHttpInfo(profileId, platform, minRating, maxRating, hasReply, sortBy, sortOrder, limit, cursor, accountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ReviewsApi.ListInboxReviewsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **profileId** | **string?** |  | [optional]  |
| **platform** | **string?** |  | [optional]  |
| **minRating** | **int?** | Reviews without a star rating (Facebook recommendations) never match. | [optional]  |
| **maxRating** | **int?** | Reviews without a star rating (Facebook recommendations) never match. | [optional]  |
| **hasReply** | **bool?** | Filter by reply status | [optional]  |
| **sortBy** | **string?** | rating puts reviews without a star rating last in both orders. | [optional] [default to date] |
| **sortOrder** | **string?** |  | [optional] [default to desc] |
| **limit** | **int?** |  | [optional] [default to 25] |
| **cursor** | **string?** | Pass back pagination.nextCursor of the previous page unchanged, with the same sortBy and sortOrder. | [optional]  |
| **accountId** | **string?** | One account id, or several comma-separated. | [optional]  |

### Return type

[**ListInboxReviews200Response**](ListInboxReviews200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Aggregated reviews |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Inbox add-on required (legacy plans only; usage-based plans include the Inbox)  Also 403 &#x60;INBOX_REQUIRED&#x60; when the account has no Inbox access (legacy plans need the Inbox add-on; &#x60;trialAvailable&#x60; says whether a trial can start).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="replytoinboxreview"></a>
# **ReplyToInboxReview**
> ReplyToInboxReview200Response ReplyToInboxReview (string reviewId, ReplyToInboxReviewRequest replyToInboxReviewRequest, string? idempotencyKey = null)

Reply to review

Post a reply to a review. Requires accountId in request body.  Google Business Profile replies are limited to 4096 bytes (UTF-8), which is fewer than 4096 characters when the text has multi-byte characters such as emoji or accents. A longer reply returns 400 `invalid_field_value`.  ### Idempotency  Send an `Idempotency-Key` header to make retries safe (e.g. after a client-side timeout where delivery is unknown).  - Same key + same body: replays the original response (with `Idempotent-Replayed: true`) instead of sending the reply to the platform again. - Same key + different body: returns 422. - A key still in flight: returns 409.  Keys are retained for 24 hours and are scoped to the credential and to this exact path. Reusing a key against a different reviewId returns 422 rather than replaying the other review's response.  ### Failed requests  Only successful (2xx) responses are stored for replay. If the request throws or returns a non-2xx status the key is released, so the header protects the \"request succeeded but the response was lost\" case.  After an ambiguous failure (a 5xx or a network timeout), fetch the review before retrying with the same key. Treat a missing reply as inconclusive rather than as proof nothing was sent. 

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
    public class ReplyToInboxReviewExample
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
            var apiInstance = new ReviewsApi(httpClient, config, httpClientHandler);
            var reviewId = "reviewId_example";  // string | Review ID (URL-encoded for Google Business Profile)
            var replyToInboxReviewRequest = new ReplyToInboxReviewRequest(); // ReplyToInboxReviewRequest | 
            var idempotencyKey = "idempotencyKey_example";  // string? | Optional client-generated unique key (e.g. a UUID) that makes retries safe.  - Same key + same body: replays the original response. - Same key + different body: 422. - Key still processing: 409.  A request cut off mid-handler (e.g. by a function timeout) can leave its key in progress, answering 409 until the key expires after 24 hours.  On the Ads create, boost and duplicate endpoints, a same-body retry runs again once the cut-off request started more than 15 minutes ago.  (optional) 

            try
            {
                // Reply to review
                ReplyToInboxReview200Response result = apiInstance.ReplyToInboxReview(reviewId, replyToInboxReviewRequest, idempotencyKey);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ReviewsApi.ReplyToInboxReview: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ReplyToInboxReviewWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Reply to review
    ApiResponse<ReplyToInboxReview200Response> response = apiInstance.ReplyToInboxReviewWithHttpInfo(reviewId, replyToInboxReviewRequest, idempotencyKey);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ReviewsApi.ReplyToInboxReviewWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **reviewId** | **string** | Review ID (URL-encoded for Google Business Profile) |  |
| **replyToInboxReviewRequest** | [**ReplyToInboxReviewRequest**](ReplyToInboxReviewRequest.md) |  |  |
| **idempotencyKey** | **string?** | Optional client-generated unique key (e.g. a UUID) that makes retries safe.  - Same key + same body: replays the original response. - Same key + different body: 422. - Key still processing: 409.  A request cut off mid-handler (e.g. by a function timeout) can leave its key in progress, answering 409 until the key expires after 24 hours.  On the Ads create, boost and duplicate endpoints, a same-body retry runs again once the cut-off request started more than 15 minutes ago.  | [optional]  |

### Return type

[**ReplyToInboxReview200Response**](ReplyToInboxReview200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Reply posted |  -  |
| **400** | Facebook refused the reply for this review (code platform_api_error, platform facebook, Meta error 12 echoed in platformError). Permanent for that review: Graph cannot address its underlying post, and it usually already carries a reply from the Page, which the review listing reports under hasReply. Do not retry. |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | Inbox add-on required (legacy plans only; usage-based plans include the Inbox)  Also 403 &#x60;INBOX_REQUIRED&#x60; when the account has no Inbox access (legacy plans need the Inbox add-on; &#x60;trialAvailable&#x60; says whether a trial can start).  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The platform no longer has this review (deleted or not addressable by this account). Permanent for that review: do not retry. |  -  |
| **409** | Same Idempotency-Key still processing; retry after a short backoff  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **422** | Idempotency-Key reused with a different request |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |
| **502** | The platform failed the call (upstream 5xx or an unreadable response). Transient: safe to retry with backoff. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

