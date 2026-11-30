# Zernio.Model.ConnectWhopAdsCredentials200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AccountId** | **string** | The Zernio account id (platform &#x60;whopads&#x60;) to use as &#x60;{accountId}&#x60; on the tracking-tags routes. | [optional] 
**WhopAccountId** | **string** | The Whop account id (&#x60;biz_...&#x60;), which is also the tracking tag id. | [optional] 
**AccountName** | **string** |  | [optional] 
**SalesWebhookRegistered** | **bool** | Whether Zernio registered its sales webhook on the account. False when the key lacks the developer:manage_webhook permission: the pixel works and sales are not counted. | [optional] 
**RedirectUrl** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

