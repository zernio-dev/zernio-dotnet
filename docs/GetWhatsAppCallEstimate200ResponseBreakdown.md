# Zernio.Model.GetWhatsAppCallEstimate200ResponseBreakdown

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MetaMinutes** | **int** |  | [optional] 
**MetaCostUSD** | **decimal** | Estimated Meta per-minute charge, billed by Meta directly to your WABA. Display only; not billed by Zernio. | [optional] 
**TelnyxCostUSD** | **decimal** | Component amount. Read billableCostUSD for the Zernio charge. | [optional] 
**RecordingCostUSD** | **decimal** | Component amount. Read billableCostUSD for the Zernio charge. | [optional] 
**BillableCostUSD** | **decimal** | Estimated Zernio charge for the requested minutes. Meta bills its fees separately. | [optional] 
**TotalCostUSD** | **decimal** | Estimated full cost incl. the Meta portion you pay directly. Display only. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

