# Zernio.Model.AdLead

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Zernio lead id. | [optional] 
**Platform** | **string** | The ad network the lead came from. &#x60;web&#x60; is a lead from your own form: a tracked website with lead capture on, or &#x60;POST /v1/leads&#x60;. | [optional] 
**LeadgenId** | **string** | Meta lead id. On Google, the lead form submission id; on LinkedIn, the leadFormResponse id. | [optional] 
**FormId** | **string** |  | [optional] 
**FormName** | **string** |  | [optional] 
**AccountId** | **string** |  | [optional] 
**AdId** | **string** |  | [optional] 
**AdsetId** | **string** |  | [optional] 
**CampaignId** | **string** | On LinkedIn, this is the LinkedIn Campaign id, which corresponds to platformAdSetId on GET /v1/ads (LinkedIn&#39;s Campaign Group is Zernio&#39;s campaign). | [optional] 
**PublisherPlatform** | **string** | Meta leads only: where the lead was submitted, read from the platform field of Meta&#39;s lead (&#x60;fb&#x60; or &#x60;ig&#x60;). Null for other networks, for leads stored before 2026-12-03, and when Meta does not return it. | [optional] 
**IsOrganic** | **bool** |  | [optional] 
**CreatedTime** | **string** | ISO 8601. | [optional] 
**Fields** | **Dictionary&lt;string, string&gt;** | Question key → answer. On LinkedIn, the key is the lowercased predefinedField, else the question name, else the numeric questionId; multiple-choice values are option labels (unlike Meta, which returns the option key). | [optional] 
**FieldData** | **List&lt;Object&gt;** | Raw Meta field_data. | [optional] 
**Consents** | [**List&lt;AdLeadConsent&gt;**](AdLeadConsent.md) | Meta lead forms only: the answer to every custom disclaimer checkbox, required or optional. Empty when the form has none, and may be empty on leads stored before 2026-10-22. LinkedIn leads do not carry the field. | [optional] 
**ContentNotRetained** | **bool** | True when this team does not retain content, so the content fields of this row are null. Identifiers and metadata stay. | [optional] 
**Status** | **string** | Meta leads only. &#x60;contacted&#x60; is set when the first WhatsApp message of a lead_received workflow is delivered, &#x60;unreachable&#x60; when it fails or the phone number is not valid. | [optional] 
**StatusChangedAt** | **DateTime?** |  | [optional] 
**Value** | **decimal?** |  | [optional] 
**Currency** | **string** |  | [optional] 
**ContactId** | **string** | The contact a lead_received workflow created or matched for this lead. | [optional] 
**FirstContactedAt** | **DateTime?** | When the first WhatsApp message to the lead was delivered. | [optional] 
**ConversationId** | **string** | The Inbox conversation a lead_received workflow opened with the lead. | [optional] 
**WebhookDeliveredAt** | **DateTime?** | Meta leads only. When the &#x60;lead.received&#x60; webhook was delivered; null while it has not been. | [optional] 
**Attribution** | [**AdLeadAttribution**](AdLeadAttribution.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

