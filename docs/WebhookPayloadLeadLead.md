# Zernio.Model.WebhookPayloadLeadLead

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Zernio lead ID (AdLead document ID) | 
**Platform** | **string** | The ad network the lead came from, or &#x60;web&#x60; for a tracked website form or a lead sent to POST /v1/leads. | [optional] 
**LeadgenId** | **string** | The source&#39;s lead id: Meta&#39;s leadgen_id, the Google, LinkedIn or TikTok form submission id, or for a web lead the tracking hit id or the leadId sent to POST /v1/leads | 
**FormId** | **string** | ID of the form the lead was submitted against: the network&#39;s lead form ID, or for a web lead the website form&#39;s id (&#x60;form&#x60; when it has none) or the formId sent to POST /v1/leads (&#x60;api&#x60; when omitted) | 
**FormName** | **string** | Human-readable form name (best-effort; may be null) | [optional] 
**AdId** | **string** | The network&#39;s ad ID that drove the lead (null for organic, test and web leads) | [optional] 
**AdsetId** | **string** |  | [optional] 
**CampaignId** | **string** |  | [optional] 
**Fields** | **Dictionary&lt;string, string&gt;** | Flattened question key -&gt; answer map. For multiple-choice questions the value is the option key (e.g. \&quot;k1\&quot;), not the display label.  | 
**Consents** | [**List&lt;AdLeadConsent&gt;**](AdLeadConsent.md) | Sent on every delivery since 2026-10-25. Absent when an older event is redelivered, since redeliveries replay the stored payload. | [optional] 
**PublisherPlatform** | **string** | Meta leads only: where the lead was submitted, read from the platform field of Meta&#39;s lead (&#x60;fb&#x60; or &#x60;ig&#x60;). Null for other networks and when Meta does not return it. Absent on redeliveries of events sent before 2026-12-03. | [optional] 
**IsOrganic** | **bool** | True when the lead came from an organic post rather than a paid ad | 
**CreatedAt** | **DateTime** | When the lead was submitted, as the source reports it (ISO 8601). For POST /v1/leads, the submittedAt sent, or when Zernio received the lead. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

