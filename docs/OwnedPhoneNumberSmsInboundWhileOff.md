# Zernio.Model.OwnedPhoneNumberSmsInboundWhileOff
Present when texts reached this number while SMS was off. Those texts are not stored and cannot be recovered; turn on SMS to receive them. Holds no message content.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LastAt** | **DateTime** | When the last such text arrived. | [optional] 
**Count** | **int** | How many arrived since SMS was last turned off. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

