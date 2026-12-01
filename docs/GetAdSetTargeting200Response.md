# Zernio.Model.GetAdSetTargeting200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AdSetId** | **string** |  | [optional] 
**Targeting** | [**TargetingSpec**](TargetingSpec.md) | Only the keys the ad group sets. &#x60;regions&#x60;, &#x60;metros&#x60;, &#x60;cities&#x60; and &#x60;zips&#x60; entries carry &#x60;{ key, name }&#x60;; &#x60;interests&#x60; carry &#x60;{ id, name }&#x60;. | [optional] 
**StartDate** | **string** | The ad group&#39;s start_time, null when it has none. | [optional] 
**EndDate** | **string** | The ad group&#39;s end_time, null when it runs continuously. | [optional] 
**UnmappedTargeting** | [**GetAdSetTargeting200ResponseUnmappedTargeting**](GetAdSetTargeting200ResponseUnmappedTargeting.md) |  | [optional] 
**Creatives** | [**List&lt;GetAdSetTargeting200ResponseCreativesInner&gt;**](GetAdSetTargeting200ResponseCreativesInner.md) | LinkedIn only. The ad set&#39;s ads, read live. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

