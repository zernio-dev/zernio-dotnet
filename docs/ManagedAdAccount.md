# Zernio.Model.ManagedAdAccount
One of your ad accounts by Zernio.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**State** | **string** | &#x60;requested&#x60; while it opens (see &#x60;waitingFor&#x60;), &#x60;open&#x60; once ads can run, &#x60;failed&#x60; when it could not be opened, &#x60;paused&#x60; while you paused it, &#x60;suspended&#x60; while the network disabled it, &#x60;settling&#x60; from a close until its final charge, &#x60;closed&#x60; after. | 
**WaitingFor** | **string** | While &#x60;requested&#x60;: &#x60;enrollment&#x60; (the workspace&#39;s application is not approved yet), &#x60;funding&#x60; (add the amount in &#x60;message&#x60; to open the saved request), &#x60;capacity&#x60; (queued, nothing needed now) or &#x60;provisioning&#x60; (being created, usually minutes). Null otherwise.  Without enough balance, &#x60;capacity&#x60; can change to &#x60;funding&#x60; when its turn comes. | 
**Reason** | **string** | The sentence to show. Null while open with nothing to say. | 
**Message** | **string** | Same as &#x60;reason&#x60;. | 
**TakingLonger** | **bool** | True when opening takes longer than usual; &#x60;message&#x60; says so. | 
**PlatformStatus** | **string** | The network&#39;s own status of the account (for example &#x60;active&#x60;, &#x60;disabled&#x60;, &#x60;unsettled&#x60;). Null before the first check. | 
**SettlesAt** | **DateTime** | When the final charge of a settling account runs. | 
**ClosesUnusedAt** | **DateTime** | When Zernio closes the account for having no campaigns and no spend. Null unless you were warned. | 
**CanKeep** | **bool** | Whether &#x60;POST /v1/ads/accounts/{accountId}/keep&#x60; works now: only while warned, once per account. | 
**CanPause** | **bool** | Whether &#x60;POST /v1/ads/accounts/{accountId}/pause&#x60; works now. | 
**CanResume** | **bool** | Whether &#x60;POST /v1/ads/accounts/{accountId}/resume&#x60; works now. | 
**Id** | **string** | The ad account by Zernio&#39;s id (&#x60;managedAdAccountId&#x60;). | 
**AccountId** | **string** | The ads account id to use with the other ads endpoints. Null until the account is open. | 
**Platform** | **string** |  | 
**PlatformAdAccountId** | **string** | The ad account id on the network. Null until it is created. | 
**Status** | **ManagedAdAccountStatus** |  | 
**MonthlyCapCents** | **int?** | Your own monthly spend cap on the account, in USD cents. Null when none. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

