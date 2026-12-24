# Zernio.Model.GetGoogleBusinessLocationDetails200ResponseRegularHours
Google sends `openTime` and `closeTime` as objects, not strings: `{ \"hours\": 9, \"minutes\": 30 }` is 09:30. A zero part is omitted, so midnight is `{}`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Periods** | [**List&lt;GetGoogleBusinessLocationDetails200ResponseRegularHoursPeriodsInner&gt;**](GetGoogleBusinessLocationDetails200ResponseRegularHoursPeriodsInner.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

