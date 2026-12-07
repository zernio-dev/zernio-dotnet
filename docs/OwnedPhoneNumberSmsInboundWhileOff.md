# Zernio.Model.OwnedPhoneNumberSmsInboundWhileOff
Present when texts reached this number while SMS was off. They are kept for 30 days and delivered to the Inbox (and the message.received webhook) once SMS is turned on, with their original time; the record clears then. Holds no message content.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LastAt** | **DateTime** | When the last such text arrived. | [optional] 
**Count** | **int** | How many arrived since SMS was last turned off. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

