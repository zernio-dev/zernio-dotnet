# Zernio.Model.CreateHighDemandPeriodRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Stage** | **bool** | Send true to store this write as a staged change instead of applying it. The response is &#x60;202&#x60; with the change, and POST /v1/ads/changes/{changeId}/confirm applies it later. Cannot be combined with &#x60;validateOnly&#x60;. | [optional] 
**AccountId** | **string** | Zernio SocialAccount id used to resolve the Meta token. | 
**CampaignId** | **string** | Platform campaign id. Exactly one of campaignId / adSetId. | [optional] 
**AdSetId** | **string** | Platform ad set id. Exactly one of campaignId / adSetId. | [optional] 
**BudgetValue** | **decimal** | With ABSOLUTE, a budget in the ad account&#39;s currency in WHOLE units (50 &#x3D; $50.00). With MULTIPLIER, a factor of the existing budget (2 &#x3D; double it) and NOT a currency amount. | 
**BudgetValueType** | **string** |  | 
**TimeStart** | **int** | Unix seconds, on a 15-minute boundary (:00, :15, :30, :45). | 
**TimeEnd** | **int** | Unix seconds, on a 15-minute boundary and after timeStart. | 
**RecurrenceType** | **string** |  | [optional] 
**Currency** | **string** | Optional. The ABSOLUTE amount is always read in the ad account&#39;s currency, taken from Meta; a currency that would convert it differently (one zero-decimal, the other not) is a 400. Ignored for MULTIPLIER. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

