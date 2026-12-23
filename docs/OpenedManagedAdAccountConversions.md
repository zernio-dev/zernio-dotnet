# Zernio.Model.OpenedManagedAdAccountConversions
Whether Zernio connected the profile's conversion tracking to the new account.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**State** | **string** |  | [optional] 
**Automatic** | **bool** |  | [optional] 
**Destinations** | [**List&lt;OpenedManagedAdAccountConversionsDestinationsInner&gt;**](OpenedManagedAdAccountConversionsDestinationsInner.md) |  | [optional] 
**PixelId** | **string** | Meta only: the Pixel created or reused for this account on open. Matches destinations[0].destinationId when connected; also returned with needs_tag while CAPI forwarding waits for an active, tag-confirmed site. | [optional] 
**MissedEvents** | [**List&lt;OpenedManagedAdAccountConversionsMissedEventsInner&gt;**](OpenedManagedAdAccountConversionsMissedEventsInner.md) | With &#x60;connected&#x60;: events the network refused while the others connected. Set them up from Conversions. | [optional] 
**Reason** | **string** | With &#x60;not_connected&#x60;: why. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

