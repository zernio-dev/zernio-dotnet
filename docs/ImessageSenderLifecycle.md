# Zernio.Model.ImessageSenderLifecycle
A provisioned iMessage sender order and its lifecycle. Activation is asynchronous: poll GET /v1/imessage/senders/{senderId} or subscribe to account.connected.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**Kind** | **string** |  | [optional] 
**Region** | **string** |  | [optional] 
**Handle** | **string** | The sender handle once activation assigns it | [optional] 
**OptInLink** | **string** | imessage:// deep link that opens Messages on this sender with a prefilled text. Share it so contacts message you first (Apple only lets a sender reach contacts who wrote to it first); null until the handle is assigned. | [optional] 
**Status** | **string** | &#x60;awaiting_payment&#x60;: the first-month charge is still being confirmed by the card; the number is ordered automatically once it is paid (usually under 5 minutes), or the order fails with &#x60;failureReason&#x60; when the card declines or nothing confirms within 30 minutes. | [optional] 
**PriceCents** | **int** | Monthly price billed while the sender is active | [optional] 
**Provider** | **string** |  | [optional] 
**ProfileId** | **string** |  | [optional] 
**DisplayName** | **string** |  | [optional] 
**FailureReason** | **string** |  | [optional] 
**AccountId** | **string** | The messaging account created at activation | [optional] 
**CallForwardingAvailable** | **bool** | Whether callForwardingNumber can be set: true on phone senders ordered through Zernio, false on email senders and senders registered from your own provider account. | [optional] 
**CallForwardingNumber** | **string** | E.164 number that calls to this sender are forwarded to; null when forwarding is off. | [optional] 
**CreatedAt** | **DateTime** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

