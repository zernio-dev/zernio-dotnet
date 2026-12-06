# Zernio.Model.LinkedInLeadForm
A LinkedIn lead form as LinkedIn's leadForms API returns it, in LinkedIn's own shape. Read through GET /v1/ads/lead-forms/{formId}.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | [**LinkedInLeadFormId**](LinkedInLeadFormId.md) |  | 
**Owner** | [**LinkedInLeadFormOwner**](LinkedInLeadFormOwner.md) |  | 
**Name** | **string** |  | 
**State** | **string** | One of DRAFT, PUBLISHED or ARCHIVED. | 
**VersionTag** | **string** |  | [optional] 
**CreationLocale** | [**LinkedInLeadFormPlatformDataLocale**](LinkedInLeadFormPlatformDataLocale.md) |  | [optional] 
**Content** | **Object** | The form&#39;s questions, legal disclaimer and post-submission page, in LinkedIn&#39;s shape. | [optional] 
**HiddenFields** | **List&lt;Object&gt;** |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

