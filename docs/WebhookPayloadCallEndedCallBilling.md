# Zernio.Model.WebhookPayloadCallEndedCallBilling

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**MetaCostUSD** | **decimal** | Meta per-minute charge. Billed by Meta DIRECTLY to your WhatsApp Business Account payment method (your separate Meta invoice). Zernio does NOT charge this. Display only. | [optional] 
**TelnyxCostUSD** | **decimal** | Component amount. Read billableCostUSD for the Zernio charge. | [optional] 
**RecordingCostUSD** | **decimal** | Component amount. Read billableCostUSD for the Zernio charge. | [optional] 
**BillableCostUSD** | **decimal** | The amount Zernio charges you. Meta bills its fees separately. | [optional] 
**TotalCostUSD** | **decimal** | Combined total of the Zernio charge and any fees billed directly by Meta. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

