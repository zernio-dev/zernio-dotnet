# Zernio.Model.ManagedConversions
Where the conversion tracking of an ad account by Zernio stands: `connected` (the profile's tracked sales and leads are sent to it), `needs_tag` (the profile tracks no site yet: add the tracking tag first) or `not_connected` (with `reason`).

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**State** | **string** |  | 
**Automatic** | **bool** | With &#x60;connected&#x60;: true only in the answer of the call that just connected it (when the account opened, or &#x60;POST .../conversions&#x60;). Later reads, &#x60;GET /v1/ads/budget&#x60; included, give false. | [optional] 
**Destinations** | [**List&lt;ManagedConversionsDestinationsInner&gt;**](ManagedConversionsDestinationsInner.md) | With &#x60;connected&#x60;: the conversion destinations sending to the account. | [optional] 
**MissedEvents** | [**List&lt;ManagedConversionsMissedEventsInner&gt;**](ManagedConversionsMissedEventsInner.md) | With &#x60;connected&#x60;, only right after connecting: events the network refused while the others connected. Set them up from Conversions. | [optional] 
**Reason** | **string** | With &#x60;not_connected&#x60;: why. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

