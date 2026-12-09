# Zernio.Model.OAuthClientRegistration

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientId** | **string** | Starts with late_cid_. | 
**ClientName** | **string** |  | 
**ClientSecret** | **string** | Shown once. Enforced at the token and revocation endpoints when token_endpoint_auth_method is client_secret_post or client_secret_basic. For a public client (none) it is returned for compatibility and never checked: do not rely on it. | 
**ClientIdIssuedAt** | **int** | Unix seconds. | 
**ClientSecretExpiresAt** | **int** | 0 (never expires). | 
**RedirectUris** | **List&lt;string&gt;** |  | 
**GrantTypes** | **List&lt;OAuthClientRegistration.GrantTypesEnum&gt;** |  | 
**ResponseTypes** | **List&lt;OAuthClientRegistration.ResponseTypesEnum&gt;** |  | 
**TokenEndpointAuthMethod** | **string** |  | 
**Scope** | **string** | Space-separated scopes the client may request. | 
**LogoUri** | **string** | Present when the logo was kept (see the request field). | [optional] 
**RegistrationAccessToken** | **string** | Shown once. Authenticates DELETE on registration_client_uri (RFC 7592). Absent on a shared client. | [optional] 
**RegistrationClientUri** | **string** | https://zernio.com/api/oauth/register/{client_id}. Absent on a shared client. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

