# Zernio.Model.OpenedManagedAdAccount
The answer to opening an ad account by Zernio. `conversions` only with `state: open`; `waitingFor`, `takingLonger`, `message` and `enrollment` only with `state: requested`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**State** | **string** |  | 
**Account** | [**OpenedManagedAdAccountAccount**](OpenedManagedAdAccountAccount.md) |  | 
**ManagedByZernio** | **bool** | Always true. | 
**Conversions** | [**OpenedManagedAdAccountConversions**](OpenedManagedAdAccountConversions.md) |  | [optional] 
**WaitingFor** | **string** | &#x60;enrollment&#x60;: the workspace&#39;s application is not approved yet. &#x60;funding&#x60;: the request is saved. Add the amount in &#x60;message&#x60; to open the account automatically. &#x60;capacity&#x60;: queued, nothing needed now. &#x60;provisioning&#x60;: being created, usually minutes.  Without enough balance, &#x60;capacity&#x60; can change to &#x60;funding&#x60; when its turn comes. | [optional] 
**TakingLonger** | **bool** | True when opening takes longer than usual; &#x60;message&#x60; says so. | [optional] 
**Message** | **string** | The sentence to show. | [optional] 
**Enrollment** | [**OpenedManagedAdAccountEnrollment**](OpenedManagedAdAccountEnrollment.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

