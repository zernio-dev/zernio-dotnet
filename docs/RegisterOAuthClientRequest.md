# Zernio.Model.RegisterOAuthClientRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ClientName** | **string** | Shown on the consent screen and in Connected apps. Cut to 200 characters. | 
**RedirectUris** | **List&lt;string&gt;** |  | 
**TokenEndpointAuthMethod** | **string** |  | [optional] [default to TokenEndpointAuthMethodEnum.None]
**GrantTypes** | **List&lt;RegisterOAuthClientRequest.GrantTypesEnum&gt;** | Unknown values are ignored. Default [authorization_code]; refresh works either way. | [optional] 
**ResponseTypes** | **List&lt;RegisterOAuthClientRequest.ResponseTypesEnum&gt;** |  | [optional] 
**Scope** | **string** | Space-separated scopes. Unknown scopes are refused. | [optional] 
**LogoUri** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

