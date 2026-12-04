# Zernio.Model.CreateManagedAdsEnrollment201ResponseBillingSwitch
Only with `switchBilling: true` on a per-seat workspace: the switch to usage-based billing that ran (`status: active`).

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **string** |  | [optional] 
**Mode** | **string** |  | [optional] 
**MigratesAt** | **string** |  | [optional] 
**SwitchUrl** | **string** |  | [optional] 
**Pricing** | **Dictionary&lt;string, Object&gt;** | The plan paid today compared with usage-based billing. Null when it cannot be read. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

