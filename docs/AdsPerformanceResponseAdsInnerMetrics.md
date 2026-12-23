# Zernio.Model.AdsPerformanceResponseAdsInnerMetrics

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Spend** | **decimal** | In the ad&#39;s currency. | [optional] 
**Impressions** | **int** |  | [optional] 
**Reach** | **int** | People who saw the ad. De-duplicated over the range on Meta and TikTok when the platform returns it; otherwise, and on other networks, the sum of each day&#39;s reach, which counts a person once per day. | [optional] 
**Frequency** | **decimal** | Average times each person saw the ad: &#x60;impressions / reach&#x60;. 0 when the platform reports no reach. | [optional] 
**Clicks** | **int** |  | [optional] 
**Ctr** | **decimal** | Percent. | [optional] 
**Conversions** | **decimal** | Results over the range (see AdMetrics.conversions). | [optional] 
**CostPerConversion** | **decimal** |  | [optional] 
**PurchaseValue** | **decimal** |  | [optional] 
**Roas** | **decimal** |  | [optional] 
**ConversionsByType** | **Dictionary&lt;string, decimal&gt;** | &#x60;conversions&#x60; split by what was counted (Meta action_type, Google conversion action name or Microsoft Ads conversion goal name). Reddit lists every standard event (&#x60;purchase&#x60;, &#x60;lead&#x60;, &#x60;sign_up&#x60;, &#x60;add_to_cart&#x60;, &#x60;add_to_wishlist&#x60;, &#x60;page_visit&#x60;, &#x60;view_content&#x60;, &#x60;search&#x60;, &#x60;custom&#x60;), each click-through plus view-through, so only the key event&#39;s entry is part of &#x60;conversions&#x60;. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

