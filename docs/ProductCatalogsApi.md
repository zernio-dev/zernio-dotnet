# Zernio.Api.ProductCatalogsApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**BatchAdCatalogProducts**](ProductCatalogsApi.md#batchadcatalogproducts) | **POST** /v1/ads/catalogs/{catalogId}/products/batch | Create, update or delete products in bulk |
| [**CreateAdCatalog**](ProductCatalogsApi.md#createadcatalog) | **POST** /v1/ads/catalogs | Create a Meta product catalog |
| [**CreateAdCatalogFeed**](ProductCatalogsApi.md#createadcatalogfeed) | **POST** /v1/ads/catalogs/{catalogId}/feeds | Create a product feed |
| [**CreateAdCatalogFeedUpload**](ProductCatalogsApi.md#createadcatalogfeedupload) | **POST** /v1/ads/catalogs/{catalogId}/feeds/{feedId}/uploads | Fetch a feed file now |
| [**CreateAdCatalogProduct**](ProductCatalogsApi.md#createadcatalogproduct) | **POST** /v1/ads/catalogs/{catalogId}/products | Add a product to a catalog |
| [**CreateAdCatalogProductSet**](ProductCatalogsApi.md#createadcatalogproductset) | **POST** /v1/ads/catalogs/{catalogId}/product-sets | Create a product set |
| [**DeleteAdCatalog**](ProductCatalogsApi.md#deleteadcatalog) | **DELETE** /v1/ads/catalogs/{catalogId} | Delete a product catalog |
| [**DeleteAdCatalogProduct**](ProductCatalogsApi.md#deleteadcatalogproduct) | **DELETE** /v1/ads/catalogs/{catalogId}/products/{productId} | Delete a product |
| [**DeleteAdCatalogProductSet**](ProductCatalogsApi.md#deleteadcatalogproductset) | **DELETE** /v1/ads/catalogs/{catalogId}/product-sets/{productSetId} | Delete a product set |
| [**GetAdCatalog**](ProductCatalogsApi.md#getadcatalog) | **GET** /v1/ads/catalogs/{catalogId} | Get a product catalog |
| [**GetAdCatalogBatch**](ProductCatalogsApi.md#getadcatalogbatch) | **GET** /v1/ads/catalogs/{catalogId}/batches/{handle} | Get a bulk request&#39;s status |
| [**GetAdCatalogProduct**](ProductCatalogsApi.md#getadcatalogproduct) | **GET** /v1/ads/catalogs/{catalogId}/products/{productId} | Get a product |
| [**ListAdCatalogFeedUploads**](ProductCatalogsApi.md#listadcatalogfeeduploads) | **GET** /v1/ads/catalogs/{catalogId}/feeds/{feedId}/uploads | List a feed&#39;s uploads |
| [**ListAdCatalogFeeds**](ProductCatalogsApi.md#listadcatalogfeeds) | **GET** /v1/ads/catalogs/{catalogId}/feeds | List a catalog&#39;s product feeds |
| [**ListAdCatalogProductSets**](ProductCatalogsApi.md#listadcatalogproductsets) | **GET** /v1/ads/catalogs/{catalogId}/product-sets | List a catalog&#39;s product sets |
| [**ListAdCatalogProducts**](ProductCatalogsApi.md#listadcatalogproducts) | **GET** /v1/ads/catalogs/{catalogId}/products | List a catalog&#39;s products |
| [**ListAdCatalogs**](ProductCatalogsApi.md#listadcatalogs) | **GET** /v1/ads/catalogs | List Meta product catalogs |
| [**UpdateAdCatalogProduct**](ProductCatalogsApi.md#updateadcatalogproduct) | **PUT** /v1/ads/catalogs/{catalogId}/products/{productId} | Update a product |
| [**UpdateAdCatalogProductSet**](ProductCatalogsApi.md#updateadcatalogproductset) | **PUT** /v1/ads/catalogs/{catalogId}/product-sets/{productSetId} | Update a product set |

<a id="batchadcatalogproducts"></a>
# **BatchAdCatalogProducts**
> BatchAdCatalogProducts202Response BatchAdCatalogProducts (string catalogId, BatchAdCatalogProductsRequest batchAdCatalogProductsRequest)

Create, update or delete products in bulk

Creates, updates or deletes up to 5,000 catalog products in one request, processed in the background by Meta.  Up to 5000 CREATE / UPDATE / DELETE requests keyed by `retailerId`, processed asynchronously by Meta. Returns handles; poll GET /v1/ads/catalogs/{catalogId}/batches/{handle} for the outcome and per-item errors. CREATE requests need name, url, imageUrl, price and currency. 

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
    public class BatchAdCatalogProductsExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var batchAdCatalogProductsRequest = new BatchAdCatalogProductsRequest(); // BatchAdCatalogProductsRequest | 

            try
            {
                // Create, update or delete products in bulk
                BatchAdCatalogProducts202Response result = apiInstance.BatchAdCatalogProducts(catalogId, batchAdCatalogProductsRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.BatchAdCatalogProducts: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the BatchAdCatalogProductsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create, update or delete products in bulk
    ApiResponse<BatchAdCatalogProducts202Response> response = apiInstance.BatchAdCatalogProductsWithHttpInfo(catalogId, batchAdCatalogProductsRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.BatchAdCatalogProductsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **batchAdCatalogProductsRequest** | [**BatchAdCatalogProductsRequest**](BatchAdCatalogProductsRequest.md) |  |  |

### Return type

[**BatchAdCatalogProducts202Response**](BatchAdCatalogProducts202Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Accepted by Meta |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createadcatalog"></a>
# **CreateAdCatalog**
> CreateAdCatalog201Response CreateAdCatalog (CreateAdCatalogRequest createAdCatalogRequest)

Create a Meta product catalog

Creates a Meta product catalog that can power catalog ads, Instagram and Facebook Shops, and a WhatsApp Business catalog.  Creates a Meta Commerce catalog in the business portfolio (resolved like GET). The same catalog serves Advantage+ catalog ads, Instagram/Facebook Shops and the WhatsApp Business catalog: link it to a WhatsApp number with POST /v1/whatsapp/catalogs. Needs catalog_management on the Meta login. 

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
    public class CreateAdCatalogExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var createAdCatalogRequest = new CreateAdCatalogRequest(); // CreateAdCatalogRequest | 

            try
            {
                // Create a Meta product catalog
                CreateAdCatalog201Response result = apiInstance.CreateAdCatalog(createAdCatalogRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateAdCatalogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a Meta product catalog
    ApiResponse<CreateAdCatalog201Response> response = apiInstance.CreateAdCatalogWithHttpInfo(createAdCatalogRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createAdCatalogRequest** | [**CreateAdCatalogRequest**](CreateAdCatalogRequest.md) |  |  |

### Return type

[**CreateAdCatalog201Response**](CreateAdCatalog201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Catalog created |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required.  &#x60;account_parked&#x60;: the account is parked. Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry (https://docs.zernio.com/guides/connecting-accounts#parking). |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createadcatalogfeed"></a>
# **CreateAdCatalogFeed**
> CreateAdCatalogFeed201Response CreateAdCatalogFeed (string catalogId, CreateAdCatalogFeedRequest createAdCatalogFeedRequest)

Create a product feed

Creates a product feed that imports a CSV, TSV or XML product file into a Meta catalog, on a schedule or on demand.  A feed pulls a CSV/TSV/XML product file from a URL. With `schedule` Meta fetches it on a cadence; without it, trigger fetches with POST /v1/ads/catalogs/{catalogId}/feeds/{feedId}/uploads. 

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
    public class CreateAdCatalogFeedExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var createAdCatalogFeedRequest = new CreateAdCatalogFeedRequest(); // CreateAdCatalogFeedRequest | 

            try
            {
                // Create a product feed
                CreateAdCatalogFeed201Response result = apiInstance.CreateAdCatalogFeed(catalogId, createAdCatalogFeedRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogFeed: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateAdCatalogFeedWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a product feed
    ApiResponse<CreateAdCatalogFeed201Response> response = apiInstance.CreateAdCatalogFeedWithHttpInfo(catalogId, createAdCatalogFeedRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogFeedWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **createAdCatalogFeedRequest** | [**CreateAdCatalogFeedRequest**](CreateAdCatalogFeedRequest.md) |  |  |

### Return type

[**CreateAdCatalogFeed201Response**](CreateAdCatalogFeed201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Feed created |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createadcatalogfeedupload"></a>
# **CreateAdCatalogFeedUpload**
> CreateAdCatalogFeedUpload202Response CreateAdCatalogFeedUpload (string catalogId, string feedId, CreateAdCatalogFeedUploadRequest createAdCatalogFeedUploadRequest)

Fetch a feed file now

Asks Meta to import a product file into a feed right away instead of waiting for its schedule.  Asks Meta to fetch the product file at `url` into the feed. Processing is asynchronous: read the outcome with GET uploads. 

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
    public class CreateAdCatalogFeedUploadExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var feedId = "feedId_example";  // string | 
            var createAdCatalogFeedUploadRequest = new CreateAdCatalogFeedUploadRequest(); // CreateAdCatalogFeedUploadRequest | 

            try
            {
                // Fetch a feed file now
                CreateAdCatalogFeedUpload202Response result = apiInstance.CreateAdCatalogFeedUpload(catalogId, feedId, createAdCatalogFeedUploadRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogFeedUpload: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateAdCatalogFeedUploadWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Fetch a feed file now
    ApiResponse<CreateAdCatalogFeedUpload202Response> response = apiInstance.CreateAdCatalogFeedUploadWithHttpInfo(catalogId, feedId, createAdCatalogFeedUploadRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogFeedUploadWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **feedId** | **string** |  |  |
| **createAdCatalogFeedUploadRequest** | [**CreateAdCatalogFeedUploadRequest**](CreateAdCatalogFeedUploadRequest.md) |  |  |

### Return type

[**CreateAdCatalogFeedUpload202Response**](CreateAdCatalogFeedUpload202Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **202** | Fetch started |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createadcatalogproduct"></a>
# **CreateAdCatalogProduct**
> CreateAdCatalogProduct201Response CreateAdCatalogProduct (string catalogId, CreateAdCatalogProductRequest createAdCatalogProductRequest)

Add a product to a catalog

Adds a single product to a Meta catalog, keyed by your own SKU for later lookups and updates.  `retailerId` is your SKU and stays the handle for later lookups and batch updates. For many products at once use POST /v1/ads/catalogs/{catalogId}/products/batch. Needs catalog_management on the Meta login. 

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
    public class CreateAdCatalogProductExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var createAdCatalogProductRequest = new CreateAdCatalogProductRequest(); // CreateAdCatalogProductRequest | 

            try
            {
                // Add a product to a catalog
                CreateAdCatalogProduct201Response result = apiInstance.CreateAdCatalogProduct(catalogId, createAdCatalogProductRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogProduct: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateAdCatalogProductWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Add a product to a catalog
    ApiResponse<CreateAdCatalogProduct201Response> response = apiInstance.CreateAdCatalogProductWithHttpInfo(catalogId, createAdCatalogProductRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogProductWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **createAdCatalogProductRequest** | [**CreateAdCatalogProductRequest**](CreateAdCatalogProductRequest.md) |  |  |

### Return type

[**CreateAdCatalogProduct201Response**](CreateAdCatalogProduct201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Product created |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createadcatalogproductset"></a>
# **CreateAdCatalogProductSet**
> CreateAdCatalogProductSet201Response CreateAdCatalogProductSet (string catalogId, CreateAdCatalogProductSetRequest createAdCatalogProductSetRequest)

Create a product set

Creates a product set, a filtered group of catalog products (by SKU, brand and so on) to promote in catalog ads.  A product set is a filter over the catalog, e.g. `{\"retailer_id\": {\"is_any\": [\"sku-1\", \"sku-2\"]}}` or `{\"brand\": {\"i_contains\": \"acme\"}}` (Meta's product set filter syntax). 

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
    public class CreateAdCatalogProductSetExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var createAdCatalogProductSetRequest = new CreateAdCatalogProductSetRequest(); // CreateAdCatalogProductSetRequest | 

            try
            {
                // Create a product set
                CreateAdCatalogProductSet201Response result = apiInstance.CreateAdCatalogProductSet(catalogId, createAdCatalogProductSetRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogProductSet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateAdCatalogProductSetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a product set
    ApiResponse<CreateAdCatalogProductSet201Response> response = apiInstance.CreateAdCatalogProductSetWithHttpInfo(catalogId, createAdCatalogProductSetRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.CreateAdCatalogProductSetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **createAdCatalogProductSetRequest** | [**CreateAdCatalogProductSetRequest**](CreateAdCatalogProductSetRequest.md) |  |  |

### Return type

[**CreateAdCatalogProductSet201Response**](CreateAdCatalogProductSet201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Product set created |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteadcatalog"></a>
# **DeleteAdCatalog**
> DeleteAdCatalog200Response DeleteAdCatalog (string catalogId, string accountId, string? catalogAccountId = null)

Delete a product catalog

Deletes a Meta product catalog and all its products, removing it from any ads or WhatsApp numbers that use it.  Ads and WhatsApp numbers that use it lose their catalog. 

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
    public class DeleteAdCatalogExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // Delete a product catalog
                DeleteAdCatalog200Response result = apiInstance.DeleteAdCatalog(catalogId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.DeleteAdCatalog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteAdCatalogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a product catalog
    ApiResponse<DeleteAdCatalog200Response> response = apiInstance.DeleteAdCatalogWithHttpInfo(catalogId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.DeleteAdCatalogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**DeleteAdCatalog200Response**](DeleteAdCatalog200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Deleted |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteadcatalogproduct"></a>
# **DeleteAdCatalogProduct**
> DeleteAdCatalogProduct200Response DeleteAdCatalogProduct (string catalogId, string productId, string accountId, string? catalogAccountId = null)

Delete a product

Removes one product from a Meta catalog. 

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
    public class DeleteAdCatalogProductExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var productId = "productId_example";  // string | Meta product item ID (from the products list; not the retailer id)
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // Delete a product
                DeleteAdCatalogProduct200Response result = apiInstance.DeleteAdCatalogProduct(catalogId, productId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.DeleteAdCatalogProduct: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteAdCatalogProductWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a product
    ApiResponse<DeleteAdCatalogProduct200Response> response = apiInstance.DeleteAdCatalogProductWithHttpInfo(catalogId, productId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.DeleteAdCatalogProductWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **productId** | **string** | Meta product item ID (from the products list; not the retailer id) |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**DeleteAdCatalogProduct200Response**](DeleteAdCatalogProduct200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Deleted |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="deleteadcatalogproductset"></a>
# **DeleteAdCatalogProductSet**
> DeleteAdCatalogProductSet200Response DeleteAdCatalogProductSet (string catalogId, string productSetId, string accountId, string? catalogAccountId = null)

Delete a product set

Deletes a product set from a Meta catalog. 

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
    public class DeleteAdCatalogProductSetExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var productSetId = "productSetId_example";  // string | 
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // Delete a product set
                DeleteAdCatalogProductSet200Response result = apiInstance.DeleteAdCatalogProductSet(catalogId, productSetId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.DeleteAdCatalogProductSet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteAdCatalogProductSetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete a product set
    ApiResponse<DeleteAdCatalogProductSet200Response> response = apiInstance.DeleteAdCatalogProductSetWithHttpInfo(catalogId, productSetId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.DeleteAdCatalogProductSetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **productSetId** | **string** |  |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**DeleteAdCatalogProductSet200Response**](DeleteAdCatalogProductSet200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Deleted |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getadcatalog"></a>
# **GetAdCatalog**
> CreateAdCatalog201Response GetAdCatalog (string catalogId, string accountId, string? catalogAccountId = null)

Get a product catalog

Shows one Meta product catalog and its details. 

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
    public class GetAdCatalogExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // Get a product catalog
                CreateAdCatalog201Response result = apiInstance.GetAdCatalog(catalogId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.GetAdCatalog: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAdCatalogWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a product catalog
    ApiResponse<CreateAdCatalog201Response> response = apiInstance.GetAdCatalogWithHttpInfo(catalogId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.GetAdCatalogWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**CreateAdCatalog201Response**](CreateAdCatalog201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Catalog |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getadcatalogbatch"></a>
# **GetAdCatalogBatch**
> GetAdCatalogBatch200Response GetAdCatalogBatch (string catalogId, string handle, string accountId, string? catalogAccountId = null)

Get a bulk request's status

Shows whether a bulk catalog product request has finished, with any per-product errors. 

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
    public class GetAdCatalogBatchExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var handle = "handle_example";  // string | Handle returned by the batch call
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // Get a bulk request's status
                GetAdCatalogBatch200Response result = apiInstance.GetAdCatalogBatch(catalogId, handle, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.GetAdCatalogBatch: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAdCatalogBatchWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a bulk request's status
    ApiResponse<GetAdCatalogBatch200Response> response = apiInstance.GetAdCatalogBatchWithHttpInfo(catalogId, handle, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.GetAdCatalogBatchWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **handle** | **string** | Handle returned by the batch call |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**GetAdCatalogBatch200Response**](GetAdCatalogBatch200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Batch status |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getadcatalogproduct"></a>
# **GetAdCatalogProduct**
> CreateAdCatalogProduct201Response GetAdCatalogProduct (string catalogId, string productId, string accountId, string? catalogAccountId = null)

Get a product

Shows one product from a Meta catalog. 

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
    public class GetAdCatalogProductExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var productId = "productId_example";  // string | Meta product item ID (from the products list; not the retailer id)
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // Get a product
                CreateAdCatalogProduct201Response result = apiInstance.GetAdCatalogProduct(catalogId, productId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.GetAdCatalogProduct: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetAdCatalogProductWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a product
    ApiResponse<CreateAdCatalogProduct201Response> response = apiInstance.GetAdCatalogProductWithHttpInfo(catalogId, productId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.GetAdCatalogProductWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **productId** | **string** | Meta product item ID (from the products list; not the retailer id) |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**CreateAdCatalogProduct201Response**](CreateAdCatalogProduct201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Product |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listadcatalogfeeduploads"></a>
# **ListAdCatalogFeedUploads**
> ListAdCatalogFeedUploads200Response ListAdCatalogFeedUploads (string catalogId, string feedId, string accountId, string? catalogAccountId = null)

List a feed's uploads

Lists a product feed's past file imports so you can check how each one went. 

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
    public class ListAdCatalogFeedUploadsExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var feedId = "feedId_example";  // string | 
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // List a feed's uploads
                ListAdCatalogFeedUploads200Response result = apiInstance.ListAdCatalogFeedUploads(catalogId, feedId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogFeedUploads: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListAdCatalogFeedUploadsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List a feed's uploads
    ApiResponse<ListAdCatalogFeedUploads200Response> response = apiInstance.ListAdCatalogFeedUploadsWithHttpInfo(catalogId, feedId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogFeedUploadsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **feedId** | **string** |  |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**ListAdCatalogFeedUploads200Response**](ListAdCatalogFeedUploads200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Uploads, newest first |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listadcatalogfeeds"></a>
# **ListAdCatalogFeeds**
> ListAdCatalogFeeds200Response ListAdCatalogFeeds (string catalogId, string accountId, string? catalogAccountId = null)

List a catalog's product feeds

Lists the product feeds that keep a Meta catalog filled from your product files. 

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
    public class ListAdCatalogFeedsExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // List a catalog's product feeds
                ListAdCatalogFeeds200Response result = apiInstance.ListAdCatalogFeeds(catalogId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogFeeds: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListAdCatalogFeedsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List a catalog's product feeds
    ApiResponse<ListAdCatalogFeeds200Response> response = apiInstance.ListAdCatalogFeedsWithHttpInfo(catalogId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogFeedsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**ListAdCatalogFeeds200Response**](ListAdCatalogFeeds200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Feeds |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listadcatalogproductsets"></a>
# **ListAdCatalogProductSets**
> ListAdCatalogProductSets200Response ListAdCatalogProductSets (string catalogId, string accountId, string? catalogAccountId = null)

List a catalog's product sets

Lists a Meta catalog's product sets, the groups of products a catalog ad promotes.  Pass the chosen set id, not the parent catalog id, as `promotedObject.productSetId` on POST /v1/ads/create with `goal: catalog_sales`. 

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
    public class ListAdCatalogProductSetsExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 

            try
            {
                // List a catalog's product sets
                ListAdCatalogProductSets200Response result = apiInstance.ListAdCatalogProductSets(catalogId, accountId, catalogAccountId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogProductSets: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListAdCatalogProductSetsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List a catalog's product sets
    ApiResponse<ListAdCatalogProductSets200Response> response = apiInstance.ListAdCatalogProductSetsWithHttpInfo(catalogId, accountId, catalogAccountId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogProductSetsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |

### Return type

[**ListAdCatalogProductSets200Response**](ListAdCatalogProductSets200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Product sets |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listadcatalogproducts"></a>
# **ListAdCatalogProducts**
> ListAdCatalogProducts200Response ListAdCatalogProducts (string catalogId, string accountId, string? catalogAccountId = null, int? limit = null, string? after = null, string? retailerId = null)

List a catalog's products

Lists the products in a Meta catalog, or looks one up by your own SKU.  Filter by your own `retailerId` to look one up. `price` and `salePrice` come back formatted by Meta (for example \"€49.90\"). 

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
    public class ListAdCatalogProductsExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account's own. catalog_management is pending Meta App Review, so your connections do not hold it yet (optional) 
            var limit = 25;  // int? |  (optional)  (default to 25)
            var after = "after_example";  // string? | Cursor from the previous page's `nextCursor` (optional) 
            var retailerId = "retailerId_example";  // string? | Only the product with this retailer id (your SKU) (optional) 

            try
            {
                // List a catalog's products
                ListAdCatalogProducts200Response result = apiInstance.ListAdCatalogProducts(catalogId, accountId, catalogAccountId, limit, after, retailerId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogProducts: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListAdCatalogProductsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List a catalog's products
    ApiResponse<ListAdCatalogProducts200Response> response = apiInstance.ListAdCatalogProductsWithHttpInfo(catalogId, accountId, catalogAccountId, limit, after, retailerId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogProductsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose Meta login carries catalog_management; its token performs the call instead of the account&#39;s own. catalog_management is pending Meta App Review, so your connections do not hold it yet | [optional]  |
| **limit** | **int?** |  | [optional] [default to 25] |
| **after** | **string?** | Cursor from the previous page&#39;s &#x60;nextCursor&#x60; | [optional]  |
| **retailerId** | **string?** | Only the product with this retailer id (your SKU) | [optional]  |

### Return type

[**ListAdCatalogProducts200Response**](ListAdCatalogProducts200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Products |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listadcatalogs"></a>
# **ListAdCatalogs**
> ListAdCatalogs200Response ListAdCatalogs (string accountId, string? catalogAccountId = null, string? adAccountId = null, string? businessId = null)

List Meta product catalogs

Lists the Meta product catalogs a business portfolio owns or has been shared, for catalog and shopping ads.  ### Which business  The business comes from the first that applies:  1. `businessId` 2. the ad account's owner (`adAccountId`) 3. the WhatsApp Business Account's owner, when `accountId` is a WhatsApp connection 4. the only business the Meta login can see  ### Permission  Listing catalogs needs catalog_management on the Meta login. The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio's Meta app.  So your connections get the 403 below (Meta's code 100 \"This application has not been approved to use this api\"), and neither reconnecting nor passing catalogAccountId changes that.  Creating a catalog_sales ad from a known product set ID does not need it (see promotedObject.productSetId on POST /v1/ads/create). 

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
    public class ListAdCatalogsExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var accountId = "accountId_example";  // string | A facebook, instagram, metaads or whatsapp account ID
            var catalogAccountId = "catalogAccountId_example";  // string? | A facebook, instagram or metaads account whose token is used instead of the account's own (needed for WhatsApp connections, whose token cannot manage catalogs). It works only when its Meta login carries catalog_management, and catalog_management is pending Meta App Review, so your connections do not hold it yet. (optional) 
            var adAccountId = "adAccountId_example";  // string? | Meta ad account ID (act_...) whose owner business to list (optional) 
            var businessId = "businessId_example";  // string? | Meta business portfolio ID to list. When it is omitted and the Meta login can see several portfolios, the 400 carries `details.businesses` (id + name) so a client can offer the choice. (optional) 

            try
            {
                // List Meta product catalogs
                ListAdCatalogs200Response result = apiInstance.ListAdCatalogs(accountId, catalogAccountId, adAccountId, businessId);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogs: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListAdCatalogsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List Meta product catalogs
    ApiResponse<ListAdCatalogs200Response> response = apiInstance.ListAdCatalogsWithHttpInfo(accountId, catalogAccountId, adAccountId, businessId);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.ListAdCatalogsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **accountId** | **string** | A facebook, instagram, metaads or whatsapp account ID |  |
| **catalogAccountId** | **string?** | A facebook, instagram or metaads account whose token is used instead of the account&#39;s own (needed for WhatsApp connections, whose token cannot manage catalogs). It works only when its Meta login carries catalog_management, and catalog_management is pending Meta App Review, so your connections do not hold it yet. | [optional]  |
| **adAccountId** | **string?** | Meta ad account ID (act_...) whose owner business to list | [optional]  |
| **businessId** | **string?** | Meta business portfolio ID to list. When it is omitted and the Meta login can see several portfolios, the 400 carries &#x60;details.businesses&#x60; (id + name) so a client can offer the choice. | [optional]  |

### Return type

[**ListAdCatalogs200Response**](ListAdCatalogs200Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Catalogs |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The account or requested resource was not found or is not accessible. An account ID may have been disconnected and removed. Read GET /v1/accounts for current account IDs. |  -  |
| **409** | The account exists but is inactive or needs reconnection. Reconnect it, then read GET /v1/accounts for its current account ID before retrying. Code: ads_connection_required. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateadcatalogproduct"></a>
# **UpdateAdCatalogProduct**
> CreateAdCatalogProduct201Response UpdateAdCatalogProduct (string catalogId, string productId, UpdateAdCatalogProductRequest updateAdCatalogProductRequest)

Update a product

Changes some fields of a catalog product, such as its price or image, leaving the rest as they are.  `retailerId` cannot change. 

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
    public class UpdateAdCatalogProductExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var productId = "productId_example";  // string | Meta product item ID (from the products list; not the retailer id)
            var updateAdCatalogProductRequest = new UpdateAdCatalogProductRequest(); // UpdateAdCatalogProductRequest | 

            try
            {
                // Update a product
                CreateAdCatalogProduct201Response result = apiInstance.UpdateAdCatalogProduct(catalogId, productId, updateAdCatalogProductRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.UpdateAdCatalogProduct: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateAdCatalogProductWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a product
    ApiResponse<CreateAdCatalogProduct201Response> response = apiInstance.UpdateAdCatalogProductWithHttpInfo(catalogId, productId, updateAdCatalogProductRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.UpdateAdCatalogProductWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **productId** | **string** | Meta product item ID (from the products list; not the retailer id) |  |
| **updateAdCatalogProductRequest** | [**UpdateAdCatalogProductRequest**](UpdateAdCatalogProductRequest.md) |  |  |

### Return type

[**CreateAdCatalogProduct201Response**](CreateAdCatalogProduct201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Product updated |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="updateadcatalogproductset"></a>
# **UpdateAdCatalogProductSet**
> CreateAdCatalogProductSet201Response UpdateAdCatalogProductSet (string catalogId, string productSetId, UpdateAdCatalogProductSetRequest updateAdCatalogProductSetRequest)

Update a product set

Changes a product set's name or the filter that decides which products it includes. 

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
    public class UpdateAdCatalogProductSetExample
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
            var apiInstance = new ProductCatalogsApi(httpClient, config, httpClientHandler);
            var catalogId = "catalogId_example";  // string | Meta product catalog ID (from GET /v1/ads/catalogs)
            var productSetId = "productSetId_example";  // string | 
            var updateAdCatalogProductSetRequest = new UpdateAdCatalogProductSetRequest(); // UpdateAdCatalogProductSetRequest | 

            try
            {
                // Update a product set
                CreateAdCatalogProductSet201Response result = apiInstance.UpdateAdCatalogProductSet(catalogId, productSetId, updateAdCatalogProductSetRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling ProductCatalogsApi.UpdateAdCatalogProductSet: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the UpdateAdCatalogProductSetWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Update a product set
    ApiResponse<CreateAdCatalogProductSet201Response> response = apiInstance.UpdateAdCatalogProductSetWithHttpInfo(catalogId, productSetId, updateAdCatalogProductSetRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling ProductCatalogsApi.UpdateAdCatalogProductSetWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **catalogId** | **string** | Meta product catalog ID (from GET /v1/ads/catalogs) |  |
| **productSetId** | **string** |  |  |
| **updateAdCatalogProductSetRequest** | [**UpdateAdCatalogProductSetRequest**](UpdateAdCatalogProductSetRequest.md) |  |  |

### Return type

[**CreateAdCatalogProductSet201Response**](CreateAdCatalogProductSet201Response.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Product set updated |  -  |
| **400** | Invalid request |  -  |
| **401** | Missing or invalid API key. &#x60;code&#x60; is &#x60;missing_credentials&#x60; when no Authorization header was sent and &#x60;invalid_credentials&#x60; when the key is unknown, revoked or expired. |  -  |
| **402** | A billing gate that runs before the operation, for API keys and OAuth tokens. &#x60;code&#x60; says which:  - &#x60;PAYMENT_REQUIRED&#x60; (uppercase): the account or its workspace is paused, for an unpaid bill (pay it at &#x60;billingUrl&#x60;) or by a hold Zernio placed (contact support). The body has no &#x60;type&#x60; and no &#x60;reason&#x60;. - &#x60;workspace_billing_required&#x60;: a write (POST, PUT, PATCH or DELETE, except the POSTs that only read, such as validations and previews) in a workspace with no billing set up yet. Reads keep working. Set up billing for the workspace in the dashboard.  |  -  |
| **403** | The Meta login behind the account lacks catalog_management (code insufficient_permissions). The permission is pending Meta App Review: until it is approved, Meta grants it only to people with a role on Zernio&#39;s Meta app, so neither reconnecting nor passing catalogAccountId adds it for your connections.  Also 403 &#x60;insufficient_permissions&#x60; when the caller may not perform the operation: a restricted API key or OAuth grant without its resource group (&#x60;required_group&#x60; names it), or, on a write, read-only access. |  -  |
| **404** | The resource does not exist or the caller cannot see it. Some operations send only &#x60;error&#x60;.  Otherwise the body is the error envelope and &#x60;code&#x60; names what was not found, for example &#x60;account_not_found&#x60;, &#x60;profile_not_found&#x60;, &#x60;post_not_found&#x60;, &#x60;workflow_not_found&#x60; or &#x60;resource_not_found&#x60;.  |  -  |
| **409** | The account is parked (code &#x60;account_parked&#x60;, &#x60;details.accountId&#x60; names it). A parked account stays connected and its history stays readable, but Zernio makes no platform calls for it except refreshing its login token, so a call that needs the platform is refused.  Unpark it in the dashboard or with &#x60;POST /v2/accounts/unpark&#x60;, then retry. See https://docs.zernio.com/guides/connecting-accounts#parking. |  -  |
| **429** | Every request authenticated with an API key or OAuth token counts against its per-minute limit (shared by the team, or by the workspace for a workspace key). Over it, the request is refused before anything runs and can be sent again unchanged.  Analytics reads count on a 10-second window holding a sixth of the per-minute limit instead.  &#x60;Retry-After&#x60; gives the seconds to wait. Responses that went through the limiter carry &#x60;X-RateLimit-Limit&#x60;, &#x60;X-RateLimit-Remaining&#x60; and &#x60;X-RateLimit-Reset&#x60; (Unix seconds) when it reported its counters, so a client can slow down before reaching the limit.  Some routes have a tighter limit of their own (polling and analytics reads): &#x60;details.scope&#x60; and &#x60;details.window&#x60; then name it. A route with its own limit for callers without a key (or for one action) answers with the standard error body instead.  |  * Retry-After - Seconds to wait before sending the request again. <br>  * X-RateLimit-Limit - Requests allowed in the window. <br>  * X-RateLimit-Remaining - Requests left in the window. <br>  * X-RateLimit-Reset - When the window resets, in Unix seconds. <br>  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

