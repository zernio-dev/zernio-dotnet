# Zernio.Model.GoogleCallAssetScheduleWindow
A window when the call asset can show, in the ad account's time zone. It must end after it starts. Google accepts at most 6 non-overlapping windows per day.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**DayOfWeek** | **string** |  | 
**StartHour** | **int** |  | 
**StartMinute** | **int** |  | [optional] [default to StartMinuteEnum.NUMBER_0]
**EndHour** | **int** | 24 means midnight at the end of the day, and then endMinute must be 0. | 
**EndMinute** | **int** |  | [optional] [default to EndMinuteEnum.NUMBER_0]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

