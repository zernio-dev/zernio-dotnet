# Zernio.Model.GetEventsOverviewDaily200ResponseDuplicatesRemoved
Copies of the period's events that would have counted twice, narrowed by the same filters. Null when they could not be read.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**RepeatsNotSent** | **int** | Repeats of an event a destination had already accepted, which Zernio did not send again (once per event and destination). | [optional] 
**PixelCopiesMerged** | **int** | Website conversions Zernio sent to a platform whose browser pixel also fired with the same event id, so the platform kept one (once per event and platform). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

