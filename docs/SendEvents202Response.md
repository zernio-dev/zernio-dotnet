# Zernio.Model.SendEvents202Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**EventsReceived** | **int** |  | [optional] 
**Stored** | **bool** |  | [optional] 
**QueuedDestinations** | **int** | Destinations whose sends were queued. | [optional] 
**Destinations** | **List&lt;Object&gt;** |  | [optional] 
**TestCode** | **string** | Always &#x60;null&#x60;: requests with a test code send now and answer 200. | [optional] 
**Warnings** | [**List&lt;EventSendWarning&gt;**](EventSendWarning.md) | Left out when there is nothing to warn about; see the 200 answer. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

