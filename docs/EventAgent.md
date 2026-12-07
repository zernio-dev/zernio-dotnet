# Zernio.Model.EventAgent
The AI agent behind a conversion: one that converted itself (`involvement: executed`, such as an agentic checkout or an agent browsing for its user) or an assistant that sent the buyer (`referred`, a human conversion with an assistant touch).  What each destination receives, for an executed agent only:  - Meta: `custom_data.agent_name`, `agent_protocol` and `agent_verified`. With no `actionSource`, `action_source` is `chat` for the acp, ucp, shopify_agentic, copilot_checkout and perplexity_buy protocols and `website` for browser. - Custom endpoint: an `agent` object with `agent_name`, `agent_protocol` and `agent_verified`. Klaviyo, Attentive and Mailchimp: the same three event properties. HubSpot and Salesforce: an `Agent` line on the logged activity. - Google, Microsoft, LinkedIn, TikTok, OpenAI Ads and the other ad platforms: nothing, since their APIs have no agent field. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | The assistant or agent product. &#x60;other&#x60; for anything else, named in &#x60;vendor&#x60;. | 
**Vendor** | **string** | The company or product as you know it, e.g. openai, anthropic, Comet. | [optional] 
**Protocol** | **string** | How the agent reached you: Agentic Commerce Protocol (acp), Universal Commerce Protocol (ucp), a Shopify AI channel order (shopify_agentic), Copilot Checkout, Perplexity buying, an MCP tool call, a business messaging agent, or an agent driving a browser on your site. | [optional] 
**Involvement** | **string** | Defaults to executed when &#x60;protocol&#x60; is given, else referred. | [optional] 
**Verified** | **bool** | Set only by Zernio, after checking a Web Bot Auth or Visa Trusted Agent Protocol signature. A value sent through the API is stored as false. | [optional] 
**VerificationMethod** | **string** |  | [optional] 
**SessionId** | **string** | The agent&#39;s session, checkout or conversation id. | [optional] 
**RunId** | **string** | The agent&#39;s run id, when it has one apart from the session. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

