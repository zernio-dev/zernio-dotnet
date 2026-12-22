# Zernio.Model.GetEvent200ResponseDeliveriesInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**AccountId** | **string** |  | [optional] 
**DestinationId** | **string** |  | [optional] 
**Platform** | **string** |  | [optional] 
**Status** | **string** | &#x60;dropped&#x60;: not sent; &#x60;errorCode&#x60; says why (&#x60;consent_denied&#x60; or &#x60;consent_missing&#x60;; Google also &#x60;click_expired&#x60; or &#x60;braid_one_per_click&#x60;). | [optional] 
**Attempt** | **int** | Send attempt (1 &#x3D; the first). | [optional] 
**Error** | **string** |  | [optional] 
**ErrorCode** | **string** |  | [optional] 
**SentAt** | **DateTime** |  | [optional] 
**ValueSent** | **decimal?** | The value this destination got, after its forwarding rule&#39;s &#x60;eventValues&#x60; or &#x60;valueOverride&#x60;. Null when it got none, and on sends before 2026-11-24. | [optional] 
**CurrencySent** | **string** | The currency sent with &#x60;valueSent&#x60;. | [optional] 
**EventNameSent** | **string** | The event name this destination got when its forwarding rule&#39;s &#x60;eventNameMap&#x60; renamed the event. Null when it got the name the event arrived with, and on sends logged before Zernio recorded it. | [optional] 
**SentPayload** | **Dictionary&lt;string, Object&gt;** | What this destination got for the event, without personal data: identifiers show as present, hashes and click ids as their first 8 characters, and fields Zernio does not know to be safe as &#x60;[redacted]&#x60;. Long lists and texts are shortened. Null when not sent, and on older sends. | [optional] 
**PlatformReply** | **Dictionary&lt;string, Object&gt;** | What the platform answered to that send, when it says more than accepted or refused (Meta, Google Ads, Campaign Manager 360, TikTok, Pinterest, Snapchat): counts, codes, statuses and trace ids, with its messages as &#x60;[redacted]&#x60;. Null otherwise. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

