# Zernio.Model.GetGoogleBusinessLocationDetails200ResponseSpecialHours
Google sends `openTime` and `closeTime` as objects, not strings: `{ \"hours\": 9, \"minutes\": 30 }` is 09:30. A zero part is omitted, so midnight is `{}`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**SpecialHourPeriods** | [**List&lt;GetGoogleBusinessLocationDetails200ResponseSpecialHoursSpecialHourPeriodsInner&gt;**](GetGoogleBusinessLocationDetails200ResponseSpecialHoursSpecialHourPeriodsInner.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

