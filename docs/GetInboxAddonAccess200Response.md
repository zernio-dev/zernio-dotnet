# Zernio.Model.GetInboxAddonAccess200Response

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**HasAccess** | **bool** |  | 
**Required** | **bool** | The opposite of &#x60;hasAccess&#x60;: the add-on is needed. | 
**Reason** | **string** | Why there is no access. Absent when &#x60;hasAccess&#x60; is true. | [optional] 
**CanAddToSubscription** | **bool** | The caller has a paid subscription the add-on can be added to. | 
**IsAppSumoUser** | **bool** |  | 
**AppSumoTier** | [**GetAnalyticsAddonAccess200ResponseAppSumoTier**](GetAnalyticsAddonAccess200ResponseAppSumoTier.md) |  | 
**TrialAvailable** | **bool** | A free trial of the add-on can still be started. | 
**Subscription** | [**GetInboxAddonAccess200ResponseSubscription**](GetInboxAddonAccess200ResponseSubscription.md) |  | [optional] 
**Plan** | [**GetAnalyticsAddonAccess200ResponsePlan**](GetAnalyticsAddonAccess200ResponsePlan.md) |  | 
**Inbox** | [**GetAnalyticsAddonAccess200ResponseAnalytics**](GetAnalyticsAddonAccess200ResponseAnalytics.md) |  | 
**InheritedFromRootUser** | **bool** | Access comes from the team or workspace owner. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

