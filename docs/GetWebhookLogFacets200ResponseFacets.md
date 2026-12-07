# Zernio.Model.GetWebhookLogFacets200ResponseFacets

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **Dictionary&lt;string, int&gt;** | Deliveries per outcome (&#x60;success&#x60;, &#x60;failed&#x60;). An outcome with no deliveries is absent. | 
**Event** | **Dictionary&lt;string, int&gt;** | Deliveries per event type (e.g. &#x60;post.published&#x60;). An event with no deliveries is absent. | 
**LatencyAvgMs** | **int** | Average response time of your endpoints in milliseconds, over deliveries with a recorded response time. 0 when there are none. | 
**LatencyP95Ms** | **int** | 95th-percentile response time in milliseconds. 0 when there are none. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

