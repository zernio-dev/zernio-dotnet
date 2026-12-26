# Zernio.Model.ConnectWhatsAppCredentialsRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ProfileId** | **string** | Your Zernio profile ID | 
**AccessToken** | **string** | Permanent System User access token from Meta Business Suite | 
**WabaId** | **string** | WhatsApp Business Account ID from Meta | 
**PhoneNumberId** | **string** | Phone Number ID from Meta WhatsApp Manager | 
**Pin** | **string** | The 6-digit two-step verification PIN set on the number. Required if you enabled two-step verification for it, otherwise Meta rejects the Cloud API registration with error 133005 and the number cannot send messages. | [optional] 
**OauthAppId** | **string** | The issuing WhatsApp app&#39;s Zernio ID (see /v1/connect/oauth-apps). Zernio verifies webhook signatures with that app&#39;s secret. Without oauthAppId, Zernio authenticates the callback with a signed WABA-specific URL and filters events by WABA ID without verifying the Meta app&#39;s body signature. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

