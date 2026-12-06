# Zernio.Model.DeleteAccount200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Message** | **string** |  | [optional] 
**Purged** | **bool** | Present with purge&#x3D;true: whether the account and its data were deleted. False only when the account was reconnected before the delete. | [optional] 
**GracePeriodEndsAt** | **DateTime** | When the account is deleted for good unless reconnected. Absent with purge&#x3D;true. | [optional] 
**Warning** | [**DeleteAccount200ResponseWarning**](DeleteAccount200ResponseWarning.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

