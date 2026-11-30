# Zernio.Model.AuthProviderError
Google and Microsoft: what the token endpoint answered when it refused to renew the account, recorded when the refusal disconnected it. Null in account health when the account is connected or the cause is something else.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Code** | **string** | The most specific code: the first AADSTS code for Microsoft (for example AADSTS53003, blocked by Conditional Access), otherwise the OAuth error. | 
**Error** | **string** | The OAuth error, such as invalid_grant or interaction_required. | 
**Message** | **string** | The provider&#39;s error description, whitespace collapsed and cut to 500 characters. Microsoft&#39;s includes its trace and correlation IDs. | 
**ErrorCodes** | **List&lt;int&gt;** | Microsoft only: every AADSTS code in the answer, as numbers. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

