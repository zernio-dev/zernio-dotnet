# Zernio.Model.SendEvents200ResponseDestinationsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AccountId** | **string** |  | [optional] 
**DestinationId** | **string** |  | [optional] 
**Platform** | **string** |  | [optional] 
**EventsSent** | **int** | Events the platform accepted. | [optional] 
**EventsFailed** | **int** |  | [optional] 
**EventsDropped** | **int** | Events this destination did not get because the visitor did not consent (see Consent above). | [optional] 
**Drops** | [**List&lt;ConsentDrop&gt;**](ConsentDrop.md) |  | [optional] 
**EventsSkipped** | **int** | Events not sent to this destination: already accepted (same eventId and eventName within 48 hours), being sent by another request, or repeated earlier in this request. With &#x60;testCode&#x60;, also those of a platform without a test mode (&#x60;TEST_MODE_UNSUPPORTED&#x60;). | [optional] 
**Skipped** | [**List&lt;SendEvents200ResponseDestinationsInnerSkippedInner&gt;**](SendEvents200ResponseDestinationsInnerSkippedInner.md) |  | [optional] 
**Failures** | [**List&lt;SendEvents200ResponseDestinationsInnerFailuresInner&gt;**](SendEvents200ResponseDestinationsInnerFailuresInner.md) |  | [optional] 
**RetryingEventIds** | **List&lt;string&gt;** | Events refused only for now that were queued again on their own; their outcome shows on GET /v1/events/{eventId}. | [optional] 
**ProcessingRequests** | [**List&lt;SendEvents200ResponseDestinationsInnerProcessingRequestsInner&gt;**](SendEvents200ResponseDestinationsInnerProcessingRequestsInner.md) | Google Ads only: requests Google accepted to process later, with the events of each. Their final outcome shows on GET /v1/events/{eventId}. | [optional] 
**Error** | **string** | Set when the destination could not be reached at all (account disconnected, unsupported platform, platform error). | [optional] 
**Retrying** | **bool** | The destination failed for now (platform error, timeout, rate limit) and the send is queued for retries; its outcome shows on GET /v1/events/{eventId}. | [optional] 
**TraceId** | **string** | The platform trace ID of the send (Meta &#x60;fbtrace_id&#x60;, Google &#x60;requestId&#x60;, TikTok &#x60;request_id&#x60;), to quote to the platform support. Absent when the platform returns none. | [optional] 
**PlatformMessages** | **List&lt;string&gt;** | Meta&#39;s &#x60;messages&#x60; (warnings about the events it accepted), each distinct one once, at most 20. Absent when the platform sent none. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

