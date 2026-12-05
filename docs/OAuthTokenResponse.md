# Zernio.Model.OAuthTokenResponse

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AccessToken** | **string** | Send as Authorization: Bearer. Starts with late_at_. | 
**TokenType** | **string** |  | 
**ExpiresIn** | **int** | Seconds until the access token expires (3600). | 
**RefreshToken** | **string** | Starts with late_rt_. Lasts 30 days and is replaced by a new one on every refresh. | 
**Scope** | **string** | Space-separated scopes the tokens carry. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

