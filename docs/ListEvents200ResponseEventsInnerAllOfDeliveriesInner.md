# Zernio.Model.ListEvents200ResponseEventsInnerAllOfDeliveriesInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Platform** | **string** | Ad platform of the destination, such as &#x60;metaads&#x60;; empty when the send failed before the platform was known. | [optional] 
**Status** | **string** | &#x60;dropped&#x60;: not sent, the visitor did not consent. | [optional] 
**EventNameSent** | **string** | The event name this destination got when its forwarding rule&#39;s &#x60;eventNameMap&#x60; renamed the event. Null when it got the name the event arrived with, and on sends logged before Zernio recorded it. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

