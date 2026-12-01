# Zernio.Model.ListPartnershipAdContent200ResponseMediaInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | [optional] 
**Permalink** | **string** |  | [optional] 
**OwnerId** | **string** |  | [optional] 
**HasPermissionForPartnershipAd** | **bool** | True when Meta reports the post as AD_READY or NEEDS_ATTENTION, false for INELIGIBLE or EXCLUDED. Absent when Meta reports no eligibility for the post. | [optional] 
**AdEligibility** | **string** | Meta&#39;s eligibility for the post: AD_READY, NEEDS_ATTENTION, INELIGIBLE or EXCLUDED. | [optional] 
**EligibilityErrors** | **List&lt;string&gt;** | Why Meta will not run the post, or what needs attention. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

