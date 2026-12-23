# Zernio.Model.GetImessageSender200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Success** | **bool** |  | [optional] 
**Sender** | [**ImessageSenderLifecycle**](ImessageSenderLifecycle.md) |  | [optional] 
**Health** | [**GetImessageSender200ResponseHealth**](GetImessageSender200ResponseHealth.md) |  | [optional] 
**ImessageLink** | **string** | Provider-hosted opt-in page for this sender (opens Messages on any Apple device); null until the sender is active or when the provider cannot report it. | [optional] 
**AutoPresence** | **string** | What a contact sees as soon as their message arrives: off (nothing), read, or typing, which also marks the conversation read. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

