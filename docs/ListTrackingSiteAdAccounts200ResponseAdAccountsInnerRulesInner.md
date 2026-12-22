# Zernio.Model.ListTrackingSiteAdAccounts200ResponseAdAccountsInnerRulesInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The forwarding rule id. | 
**DestinationId** | **string** |  | 
**EventNames** | **List&lt;string&gt;** | Null forwards every event. | 
**Sources** | **List&lt;string&gt;** | Null forwards events from every source. | 
**SiteIds** | **List&lt;string&gt;** | Null forwards events from every website of the profile. | 
**EventValues** | [**Dictionary&lt;string, ForwardingRuleEventValue&gt;**](ForwardingRuleEventValue.md) | The value this destination gets for each event name, keyed by the name as received (before &#x60;eventNameMap&#x60; renames it), such as a &#x60;Lead&#x60; worth 20 EUR and a &#x60;QualifiedLead&#x60; worth 150 EUR. An event listed here ignores &#x60;valueOverride&#x60;; events not listed keep it.  The dashboard&#39;s Value sent section (Ads, Conversions, a destination) sets this map. | 
**ExcludedUserFields** | **List&lt;ListTrackingSiteAdAccounts200ResponseAdAccountsInnerRulesInner.ExcludedUserFieldsEnum&gt;** | The event&#39;s &#x60;user&#x60; fields this destination never gets, such as &#x60;email&#x60;. The event is stored, and sent to other rules, with them.  Fewer fields mean fewer matches, and a platform refuses an event left with nothing it can match. Click ids, the page URL, and fields you put in &#x60;platformData&#x60; are sent as they are. | [optional] 
**EventNameMap** | **Dictionary&lt;string, string&gt;** | Renames: the event name as received, mapped to the name the destination gets. Null renames nothing. | [optional] 
**ValueCondition** | [**ForwardingRuleValueCondition**](ForwardingRuleValueCondition.md) |  | [optional] 
**ValueOverride** | [**ForwardingRuleValueOverride**](ForwardingRuleValueOverride.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

