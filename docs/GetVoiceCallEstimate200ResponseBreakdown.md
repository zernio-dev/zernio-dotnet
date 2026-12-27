# Zernio.Model.GetVoiceCallEstimate200ResponseBreakdown

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TelnyxCostUSD** | **decimal** | Connection subtotal for reference. Use billableCostUSD for the quoted charge. | [optional] 
**CarrierCostUSD** | **decimal** | Routing component of the connection subtotal, excluding call control. | [optional] 
**CallControlCostUSD** | **decimal** | Call control component of the connection subtotal. Zero on SIP trunks. | [optional] 
**RecordingCostUSD** | **decimal** | Component amount. Read billableCostUSD for the Zernio charge. | [optional] 
**TranscriptionCostUSD** | **decimal** | Component amount. Read billableCostUSD for the Zernio charge. | [optional] 
**BrandedCallUSD** | **decimal** | Branded Calling surcharge, 0 unless &#x60;from&#x60; is a verified branded number calling a US destination. | [optional] 
**BillableCostUSD** | **decimal** | What Zernio bills for the call. | [optional] 
**TotalCostUSD** | **decimal** | Equals billableCostUSD (no separate Meta bill on PSTN); kept for shape parity with the WhatsApp estimate. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

