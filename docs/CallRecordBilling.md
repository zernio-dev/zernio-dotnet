# Zernio.Model.CallRecordBilling

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MetaMinutes** | **decimal** |  | [optional] 
**TelnyxSeconds** | **decimal** |  | [optional] 
**TranscriptionSeconds** | **decimal** |  | [optional] 
**TranscriptionCostUSD** | **decimal** | Your price for transcription. | [optional] 
**MetaCostUSD** | **decimal** | WhatsApp channel only. Meta per-minute charge, billed by Meta directly to your WABA. Display only; not billed by Zernio. | [optional] 
**TelnyxCostUSD** | **decimal** | Your price for the connection. | [optional] 
**RecordingCostUSD** | **decimal** | Your price for recording. | [optional] 
**BillableCostUSD** | **decimal** | The amount Zernio charges you. Meta bills its fees separately. | [optional] 
**TotalCostUSD** | **decimal** | Full cost incl. any Meta portion you pay directly. Display only. | [optional] 
**Currency** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

