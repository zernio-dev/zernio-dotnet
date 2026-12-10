# Zernio.Model.WebhookPayloadWhatsAppAccountHealthUpdatedHealth

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Source** | **string** | &#x60;status_check&#x60; is Zernio&#39;s periodic read of every number (each number about every 16 hours). &#x60;number_info&#x60; is a live read of the number&#39;s info through the API. | 
**Changed** | **List&lt;WebhookPayloadWhatsAppAccountHealthUpdatedHealth.ChangedEnum&gt;** | Which parts of the health changed in this event. | 
**SendBlocked** | **bool** | True when Meta blocks the number from starting new conversations (&#x60;health_status.can_send_message&#x60; is BLOCKED). A limited number is not blocked. | 
**PreviousSendBlocked** | **bool** |  | 
**SendBlockReasons** | **List&lt;string&gt;** | The reasons Meta gives for the block. Empty when the number is not blocked. | 
**SendBlockSolution** | **string** | Meta&#39;s suggested fix for the block. Null when the number is not blocked or Meta gives none. | 
**PhoneStatus** | **string** | The number&#39;s status on Meta, for example CONNECTED, FLAGGED, RESTRICTED, BANNED, DISCONNECTED. | 
**PreviousPhoneStatus** | **string** |  | 
**InboundReachesZernio** | **bool** | False when Meta reports that incoming messages for this number no longer reach Zernio&#39;s app. | 
**PreviousInboundReachesZernio** | **bool** |  | 
**DisplayPhoneNumber** | **string** |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

