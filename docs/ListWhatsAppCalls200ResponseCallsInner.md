# Zernio.Model.ListWhatsAppCalls200ResponseCallsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**Direction** | **string** |  | [optional] 
**From** | **string** |  | [optional] 
**To** | **string** |  | [optional] 
**Status** | **string** |  | [optional] 
**StartedAt** | **DateTime** |  | [optional] 
**EndedAt** | **DateTime** |  | [optional] 
**DurationSeconds** | **int** |  | [optional] 
**EndReason** | **string** | Why the call ended. &#x60;rejected&#x60;: the other party declined or was busy. &#x60;meta_rejected&#x60;: WhatsApp refused to place an outbound WhatsApp call before the person was rung, usually because they have not allowed calls from your business or the number cannot take business calls. | [optional] 
**RecordingUrl** | **string** |  | [optional] 
**Billing** | [**ListWhatsAppCalls200ResponseCallsInnerBilling**](ListWhatsAppCalls200ResponseCallsInnerBilling.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

