# Zernio.Model.UpdateAdAudienceRequest
At least one field is required.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Stage** | **bool** | Send true to store this write as a staged change instead of applying it. The response is &#x60;202&#x60; with the change, and POST /v1/ads/changes/{changeId}/confirm applies it later. Cannot be combined with &#x60;validateOnly&#x60;. | [optional] 
**Name** | **string** |  | [optional] 
**Description** | **string** |  | [optional] 
**Spec** | [**TargetingSpec**](TargetingSpec.md) | Full replacement for the stored targeting spec. | [optional] 
**UrlContains** | [**UpdateAdAudienceRequestUrlContains**](UpdateAdAudienceRequestUrlContains.md) |  | [optional] 
**RetentionDays** | **int?** | Google Ads website (rule-based) lists only, 1 to 540. How many days a visitor stays in the list. Omit it or send null to keep the window.  An audience read with GET can be sent back as the body: its stored value, sent with name or description, is ignored as before unless it is a new window of a Google website list. | [optional] 
**CombinedListRules** | [**List&lt;UpdateAdAudienceRequestCombinedListRulesInner&gt;**](UpdateAdAudienceRequestCombinedListRulesInner.md) | Google Ads combined (logical) lists only. The full new set of rules; a person who matches every rule is a member. To take a list out, send the rules without it. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

