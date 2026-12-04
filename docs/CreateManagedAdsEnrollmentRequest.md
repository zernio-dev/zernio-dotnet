# Zernio.Model.CreateManagedAdsEnrollmentRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LegalName** | **string** | The business&#39;s registered name. | 
**Website** | **string** | The business&#39;s website (http or https). | 
**Industry** | **string** | The business&#39;s industry. &#x60;crypto&#x60;, &#x60;gambling&#x60;, &#x60;finance&#x60;, &#x60;health&#x60;, &#x60;weight_loss&#x60;, &#x60;political&#x60;, &#x60;dating&#x60;, &#x60;adult&#x60;, &#x60;weapons&#x60; and &#x60;tobacco&#x60; are refused (400): Meta and Google restrict them. | 
**VatId** | **string** | An EU VAT number (checked with VIES), or the business&#39;s tax id elsewhere. | 
**Country** | **string** | Two-letter country code of the business. | 
**Currency** | **string** | Only USD for now (the default). | [optional] 
**ContactName** | **string** |  | 
**ContactEmail** | **string** | An address on the website&#39;s domain. A code to confirm it is emailed to it. | 
**ContactPhone** | **string** |  | [optional] 
**RegisteredAddress** | **string** | The registered address. Defaults to the workspace&#39;s billing address. | [optional] 
**AcceptFee** | **bool** | Must be true: accepts the Zernio fee on media spend. | 
**SwitchBilling** | **bool** | True to switch a per-seat workspace to usage-based billing in the same request. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

