# Zernio.Model.OpenedManagedAdAccountAccount

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The ad account by Zernio&#39;s id (&#x60;managedAdAccountId&#x60;). | 
**EnrollmentId** | **string** | The business (application) the account was opened for. | [optional] 
**AccountId** | **string** | The ads account id to use with the other ads endpoints. Null until the account is open. | 
**Platform** | **string** |  | 
**AdAccountId** | **string** | The ad account id on the network. Null until it is created. | 
**Name** | **string** |  | 
**Status** | **ManagedAdAccountStatus** |  | 
**Currency** | **string** |  | 
**VarTimeZone** | **string** |  | 
**FeeBps** | **int** | The Zernio fee on media spend, in basis points. Current managed ad spend has no platform fee. | 
**CreatedAt** | **DateTime** |  | 
**PageConnection** | [**ManagedPageConnection**](ManagedPageConnection.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

