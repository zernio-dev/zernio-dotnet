# Zernio.Api.OAuthServerApi

All URIs are relative to *https://zernio.com/api*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**DeleteOAuthClient**](OAuthServerApi.md#deleteoauthclient) | **DELETE** /oauth/register/{clientId} | Delete an OAuth client |
| [**ExchangeOAuthToken**](OAuthServerApi.md#exchangeoauthtoken) | **POST** /oauth/token | Exchange a code or refresh token |
| [**GetOAuthUserInfo**](OAuthServerApi.md#getoauthuserinfo) | **GET** /oauth/userinfo | Get the signed-in user |
| [**RegisterOAuthClient**](OAuthServerApi.md#registeroauthclient) | **POST** /oauth/register | Register an OAuth client |
| [**RevokeOAuthToken**](OAuthServerApi.md#revokeoauthtoken) | **POST** /oauth/revoke | Revoke a token |

<a id="deleteoauthclient"></a>
# **DeleteOAuthClient**
> void DeleteOAuthClient (string clientId)

Delete an OAuth client

Client deletion (RFC 7592). Send the `registration_access_token` from the registration response as `Authorization: Bearer <token>` to the `registration_client_uri`.  Every grant of the client is revoked: its access and refresh tokens stop working at once, its unused codes too, and it leaves every user's Connected apps. The `client_id` stops working.  A client registered before registration access tokens existed has none and cannot be deleted here. 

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
    public class DeleteOAuthClientExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OAuthServerApi(httpClient, config, httpClientHandler);
            var clientId = "clientId_example";  // string | The `client_id`, starting with late_cid_.

            try
            {
                // Delete an OAuth client
                apiInstance.DeleteOAuthClient(clientId);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OAuthServerApi.DeleteOAuthClient: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the DeleteOAuthClientWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Delete an OAuth client
    apiInstance.DeleteOAuthClientWithHttpInfo(clientId);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OAuthServerApi.DeleteOAuthClientWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **clientId** | **string** | The &#x60;client_id&#x60;, starting with late_cid_. |  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | Deleted. |  -  |
| **401** | &#x60;invalid_request&#x60; without a Bearer token; &#x60;invalid_token&#x60; for a wrong token, an unknown or already deleted client, or one without a registration access token. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="exchangeoauthtoken"></a>
# **ExchangeOAuthToken**
> OAuthTokenResponse ExchangeOAuthToken (string grantType, string clientId, string? clientSecret = null, string? code = null, string? redirectUri = null, string? codeVerifier = null, string? refreshToken = null, string? scope = null, string? resource = null)

Exchange a code or refresh token

The token endpoint (RFC 6749). Send `application/x-www-form-urlencoded` (a JSON body is also read). Confidential clients authenticate with `client_secret` in the body (`client_secret_post`) or HTTP Basic (`client_secret_basic`); public clients send only `client_id`.  - `authorization_code`: send `code`, the same `redirect_uri` as the authorization request, and `code_verifier`. A code is single-use and expires after 10 minutes. - `refresh_token`: send `refresh_token`. Every refresh returns a new refresh token and retires the one you sent. Pass `scope` to narrow the new tokens to a subset of the grant. - A retired refresh token keeps working for 60 seconds. The same client sending it again in that time usually gets the same new tokens the first refresh returned (best effort), so concurrent refreshes usually end on one token. - After those 60 seconds it works until its replacement is used, so a lost response does not log the user out. - Refresh token reuse: a retired refresh token sent again after that, once its replacement has been used, answers `invalid_grant` with `Refresh token reused. Use your newest refresh token, or start a new authorization.` - Only that token is refused: the grant and the current access and refresh tokens keep working.  Responses are sent with `Cache-Control: no-store`. 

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
    public class ExchangeOAuthTokenExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OAuthServerApi(httpClient, config, httpClientHandler);
            var grantType = "authorization_code";  // string | 
            var clientId = "clientId_example";  // string | 
            var clientSecret = "clientSecret_example";  // string? | Confidential clients using client_secret_post. (optional) 
            var code = "code_example";  // string? | authorization_code only. (optional) 
            var redirectUri = "redirectUri_example";  // string? | authorization_code only. Must equal the one sent to /oauth/authorize. (optional) 
            var codeVerifier = "codeVerifier_example";  // string? | authorization_code only. The PKCE verifier whose S256 hash was the code_challenge. (optional) 
            var refreshToken = "refreshToken_example";  // string? | refresh_token only. (optional) 
            var scope = "scope_example";  // string? | refresh_token only. A subset of the granted scope. (optional) 
            var resource = "resource_example";  // string? | Optional RFC 8707 resource indicator. Must match the one sent to /oauth/authorize, if any. (optional) 

            try
            {
                // Exchange a code or refresh token
                OAuthTokenResponse result = apiInstance.ExchangeOAuthToken(grantType, clientId, clientSecret, code, redirectUri, codeVerifier, refreshToken, scope, resource);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OAuthServerApi.ExchangeOAuthToken: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ExchangeOAuthTokenWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Exchange a code or refresh token
    ApiResponse<OAuthTokenResponse> response = apiInstance.ExchangeOAuthTokenWithHttpInfo(grantType, clientId, clientSecret, code, redirectUri, codeVerifier, refreshToken, scope, resource);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OAuthServerApi.ExchangeOAuthTokenWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **grantType** | **string** |  |  |
| **clientId** | **string** |  |  |
| **clientSecret** | **string?** | Confidential clients using client_secret_post. | [optional]  |
| **code** | **string?** | authorization_code only. | [optional]  |
| **redirectUri** | **string?** | authorization_code only. Must equal the one sent to /oauth/authorize. | [optional]  |
| **codeVerifier** | **string?** | authorization_code only. The PKCE verifier whose S256 hash was the code_challenge. | [optional]  |
| **refreshToken** | **string?** | refresh_token only. | [optional]  |
| **scope** | **string?** | refresh_token only. A subset of the granted scope. | [optional]  |
| **resource** | **string?** | Optional RFC 8707 resource indicator. Must match the one sent to /oauth/authorize, if any. | [optional]  |

### Return type

[**OAuthTokenResponse**](OAuthTokenResponse.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/x-www-form-urlencoded
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Tokens. |  -  |
| **400** | &#x60;invalid_request&#x60;, &#x60;invalid_grant&#x60; (code used, expired or not this client; redirect_uri mismatch; PKCE verification failed; refresh token revoked, expired or reused), &#x60;invalid_scope&#x60;, &#x60;invalid_target&#x60; or &#x60;unsupported_grant_type&#x60;. |  -  |
| **401** | &#x60;invalid_client&#x60;: wrong or missing client_secret for a confidential client. With HTTP Basic the response carries &#x60;WWW-Authenticate: Basic&#x60;. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getoauthuserinfo"></a>
# **GetOAuthUserInfo**
> GetOAuthUserInfo200Response GetOAuthUserInfo ()

Get the signed-in user

Who authorized the access token (OpenID Connect userinfo claims). Only an OAuth access token is accepted: an API key answers 401. `email` and `email_verified` need the `email` scope; a claim with no value is left out. Also answers POST. 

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
    public class GetOAuthUserInfoExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // Configure OAuth2 access token for authorization: oauth2
            config.AccessToken = "YOUR_ACCESS_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OAuthServerApi(httpClient, config, httpClientHandler);

            try
            {
                // Get the signed-in user
                GetOAuthUserInfo200Response result = apiInstance.GetOAuthUserInfo();
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OAuthServerApi.GetOAuthUserInfo: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetOAuthUserInfoWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the signed-in user
    ApiResponse<GetOAuthUserInfo200Response> response = apiInstance.GetOAuthUserInfoWithHttpInfo();
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OAuthServerApi.GetOAuthUserInfoWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters
This endpoint does not need any parameter.
### Return type

[**GetOAuthUserInfo200Response**](GetOAuthUserInfo200Response.md)

### Authorization

[oauth2](../README.md#oauth2)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The user. |  -  |
| **401** | &#x60;invalid_token&#x60;: missing, expired or revoked token, or not an OAuth access token. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="registeroauthclient"></a>
# **RegisterOAuthClient**
> OAuthClientRegistration RegisterOAuthClient (RegisterOAuthClientRequest registerOAuthClientRequest)

Register an OAuth client

Open dynamic client registration (RFC 7591): no API key and no approval step. Register once per app (or per install for native and MCP clients) and keep the `client_id`.  - `redirect_uris`: 1 to 10. https URIs, http loopback (`http://127.0.0.1`, `http://[::1]`, `http://localhost`, any port) and private-use app schemes (`myapp://callback`) are accepted. No fragments or embedded credentials. At `/oauth/authorize` the `redirect_uri` must match one exactly, except the port of a loopback URI. - `token_endpoint_auth_method`: `none` (public client, the default), `client_secret_post` or `client_secret_basic` (confidential). PKCE is required for every client either way. - `scope`: what the client may request, from the scopes of the `oauth2` security scheme. Omit it to allow every resource scope (`email` must be named). - `logo_uri`: shown on the consent screen. Kept only when it is a public https URL on the same registrable domain as every non-loopback redirect URI; otherwise dropped without an error. - The response carries a `registration_access_token` and a `registration_client_uri`: send `DELETE` there with the token to delete the client (RFC 7592). There is no endpoint to update a client: register a new one. - Google Antigravity (public client, every redirect URI on `antigravity.google`) registering exactly the metadata of an earlier registration gets a shared client back, the same `client_id` every time, without `registration_access_token` or `registration_client_uri`: nobody can delete a shared client. - Limited to 60 requests a minute and 20 new clients a minute per IP address (an IPv6 address counts by its /64). A registration answered with a shared client creates no client. 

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
    public class RegisterOAuthClientExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OAuthServerApi(httpClient, config, httpClientHandler);
            var registerOAuthClientRequest = new RegisterOAuthClientRequest(); // RegisterOAuthClientRequest | 

            try
            {
                // Register an OAuth client
                OAuthClientRegistration result = apiInstance.RegisterOAuthClient(registerOAuthClientRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OAuthServerApi.RegisterOAuthClient: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RegisterOAuthClientWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Register an OAuth client
    ApiResponse<OAuthClientRegistration> response = apiInstance.RegisterOAuthClientWithHttpInfo(registerOAuthClientRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OAuthServerApi.RegisterOAuthClientWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **registerOAuthClientRequest** | [**RegisterOAuthClientRequest**](RegisterOAuthClientRequest.md) |  |  |

### Return type

[**OAuthClientRegistration**](OAuthClientRegistration.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Registered. Store &#x60;client_secret&#x60; and &#x60;registration_access_token&#x60; (absent on a shared client) now; they are not shown again. |  -  |
| **400** | &#x60;invalid_client_metadata&#x60; (missing client_name, unknown scope or auth method, body not JSON) or &#x60;invalid_redirect_uri&#x60;. |  -  |
| **429** | More than 60 requests or 20 new clients a minute from this IP address. Wait for &#x60;Retry-After&#x60; seconds, or reuse the &#x60;client_id&#x60; you already have. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="revokeoauthtoken"></a>
# **RevokeOAuthToken**
> void RevokeOAuthToken (string token, string clientId, string? tokenTypeHint = null, string? clientSecret = null)

Revoke a token

Token revocation (RFC 7009). Send a current access token or any refresh token of the authorization, one already retired by a refresh included, as `token`, with the same client authentication as the token endpoint.  Revoking either one ends the whole authorization: every access and refresh token of that grant stops working at once, and the app leaves the user's Connected apps.  Answers 200 with an empty body whether or not the token was live, so a revoked, expired or unknown token tells you nothing. 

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
    public class RevokeOAuthTokenExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://zernio.com/api";
            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new OAuthServerApi(httpClient, config, httpClientHandler);
            var token = "token_example";  // string | 
            var clientId = "clientId_example";  // string | 
            var tokenTypeHint = "access_token";  // string? | Accepted and ignored. (optional) 
            var clientSecret = "clientSecret_example";  // string? | Confidential clients using client_secret_post. (optional) 

            try
            {
                // Revoke a token
                apiInstance.RevokeOAuthToken(token, clientId, tokenTypeHint, clientSecret);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling OAuthServerApi.RevokeOAuthToken: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RevokeOAuthTokenWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Revoke a token
    apiInstance.RevokeOAuthTokenWithHttpInfo(token, clientId, tokenTypeHint, clientSecret);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling OAuthServerApi.RevokeOAuthTokenWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **token** | **string** |  |  |
| **clientId** | **string** |  |  |
| **tokenTypeHint** | **string?** | Accepted and ignored. | [optional]  |
| **clientSecret** | **string?** | Confidential clients using client_secret_post. | [optional]  |

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/x-www-form-urlencoded
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Revoked, or nothing to revoke. |  -  |
| **400** | &#x60;invalid_request&#x60;: &#x60;token&#x60; is missing. |  -  |
| **401** | &#x60;invalid_client&#x60;: unknown client_id or wrong client_secret. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

