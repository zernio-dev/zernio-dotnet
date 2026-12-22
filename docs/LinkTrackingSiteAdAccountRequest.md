# Zernio.Model.LinkTrackingSiteAdAccountRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**ProfileId** | **string** |  | 
**AccountId** | **string** | The connected ad platform account (&#x60;accountId&#x60; from the ad accounts list). | 
**AdAccountId** | **string** | &#x60;adAccountId&#x60; from the ad accounts list (null where it is null there). | 
**DestinationId** | **string** | One of the ad account&#39;s &#x60;destinations&#x60;. | [optional] 
**NewDestination** | **bool** | Create a new purchase destination on the ad account instead of using one. | [optional] 
**ReplaceRuleId** | **string** | A rule of this account to replace once the new one is written. | [optional] 
**EventNames** | **List&lt;string&gt;** | Event names to forward; null or left out forwards every event. | [optional] 
**Sources** | **List&lt;LinkTrackingSiteAdAccountRequest.SourcesEnum&gt;** | Event sources to forward; null or left out forwards every source. | [optional] 
**SiteIds** | **List&lt;string&gt;** | Tracking sites of the profile whose events to forward; null or left out forwards every website. | [optional] 
**WebEventNames** | **List&lt;string&gt;** | Page events from the website forwarded besides conversions, such as &#x60;PageView&#x60;. Left out keeps the rule&#39;s current ones (or the replaced rule&#39;s); null forwards none. | [optional] 
**EventValues** | [**Dictionary&lt;string, ForwardingRuleEventValue&gt;**](ForwardingRuleEventValue.md) | The value this destination gets for each event name, keyed by the name as received (before &#x60;eventNameMap&#x60; renames it), such as a &#x60;Lead&#x60; worth 20 EUR and a &#x60;QualifiedLead&#x60; worth 150 EUR. An event listed here ignores &#x60;valueOverride&#x60;; events not listed keep it.  The dashboard&#39;s Value sent section (Ads, Conversions, a destination) sets this map. | [optional] 
**ExcludedUserFields** | **List&lt;LinkTrackingSiteAdAccountRequest.ExcludedUserFieldsEnum&gt;** | The event&#39;s &#x60;user&#x60; fields this destination never gets, such as &#x60;email&#x60;. The event is stored, and sent to other rules, with them.  Fewer fields mean fewer matches, and a platform refuses an event left with nothing it can match. Click ids, the page URL, and fields you put in &#x60;platformData&#x60; are sent as they are. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

