# Zernio.Model.ForwardingRuleAgentPolicy
What the rule does with conversions an AI agent made itself (`agent.involvement` executed, such as an agentic checkout). Conversions an assistant only referred always go as normal.  - `send` (the default): as any other conversion. - `rename`: under `agentEventName`. Refused for Google Ads, Campaign Manager 360, Microsoft Ads, LinkedIn and X, whose conversion action is the event: add a second rule with `only` that points at a secondary conversion action instead. - `only`: only agent conversions, for a destination that counts them apart. - `exclude`: never, so they stay out of the platform's bidding. Left out events are not failures.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

