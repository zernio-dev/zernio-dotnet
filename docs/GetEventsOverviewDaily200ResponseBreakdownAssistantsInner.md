# Zernio.Model.GetEventsOverviewDaily200ResponseBreakdownAssistantsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Assistant** | **string** | chatgpt, claude, perplexity, gemini, copilot, meta_ai, grok, deepseek, mistral, you, phind or poe; &#x60;unknown&#x60; for an assistant touch that named none. | [optional] 
**Conversions** | **int** | The conversions it touched. | [optional] 
**Credit** | [**Dictionary&lt;string, GetEventsOverviewDaily200ResponseBreakdownAssistantsInnerCreditValue&gt;**](GetEventsOverviewDaily200ResponseBreakdownAssistantsInnerCreditValue.md) | Per credit model (first_touch, last_non_direct, linear, position_based, time_decay, w_shaped), its share of the conversions (summed, so fractional) and of their value in the currency of &#x60;totals&#x60;. A model where it got no share is absent. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

