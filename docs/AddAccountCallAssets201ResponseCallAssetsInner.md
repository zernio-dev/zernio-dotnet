# Zernio.Model.AddAccountCallAssets201ResponseCallAssetsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CountryCode** | **string** | Two-letter ISO 3166-1 alpha-2 country code of the phone number, such as US. Sent to Google in upper case. | 
**PhoneNumber** | **string** | The phone number people call, as you would dial it. Digits, spaces, +, -, . and parentheses. | 
**ConversionReportingState** | **string** | How calls from this asset count as conversions: the account&#39;s call conversion setting, the conversion action in conversionAction, or not at all. Google uses the account setting when omitted. | [optional] 
**ConversionAction** | **string** | Conversion action resource name that counts calls from this asset. Required when conversionReportingState is USE_RESOURCE_LEVEL_CALL_CONVERSION_ACTION, and only allowed then. | [optional] 
**AdSchedule** | [**List&lt;GoogleCallAssetScheduleWindow&gt;**](GoogleCallAssetScheduleWindow.md) | When the call asset can show. It shows at all times when omitted. | [optional] 
**AssetId** | **string** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

