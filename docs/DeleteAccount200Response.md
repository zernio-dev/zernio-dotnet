# Zernio.Model.DeleteAccount200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Message** | **string** |  | [optional] 
**Purged** | **bool** | Present with purge&#x3D;true. True if this request deleted the connection. Retained records and files can remain. | [optional] 
**GracePeriodEndsAt** | **DateTime** | When the grace period ends. Cleanup can delete the connection after this time unless you reconnect. Absent with purge&#x3D;true. | [optional] 
**Warning** | [**DeleteAccount200ResponseWarning**](DeleteAccount200ResponseWarning.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

