# Zernio.Model.WebhookPayloadLeadAccount

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | Zernio id of what received the lead: the connected account (the Facebook account owning the Page, or the Google Ads, LinkedIn Ads or TikTok Ads connection), or for a web lead the tracking site, or the profile for POST /v1/leads. | 
**AccountId** | **string** | Account ID (same as id); canonical field for account filtering. | [optional] 
**Platform** | **string** | The connection platform behind &#x60;account.id&#x60;: &#x60;facebook&#x60; (Meta), &#x60;googleads&#x60;, &#x60;linkedinads&#x60;, &#x60;tiktokads&#x60;, or &#x60;web&#x60; for a tracked website form or POST /v1/leads. | 
**ProfileId** | **string** | Profile ID of the account that received the lead. Null when the lead has no profile on record. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

