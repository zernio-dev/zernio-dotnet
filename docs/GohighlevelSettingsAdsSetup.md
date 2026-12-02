# Zernio.Model.GohighlevelSettingsAdsSetup
What stands between this connection's conversions and the profile's ad accounts. The ad platforms are read only while no forwarding rule takes LeadConnector events.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**RuleTakesGohighlevel** | **bool** | A forwarding rule of the profile takes LeadConnector events (its sources include gohighlevel, or it has no sources filter). | 
**HasAdAccount** | **bool** | The profile has an ad account that can receive conversions. Always true while ruleTakesGohighlevel is true. | 
**AdAccountsToChoose** | [**List&lt;GohighlevelSettingsAdsSetupAdAccountsToChooseInner&gt;**](GohighlevelSettingsAdsSetupAdAccountsToChooseInner.md) | The ad accounts of each platform where the profile has several and no forwarding rule yet: pick one with a forwarding rule (createForwardingRule). Empty while ruleTakesGohighlevel is true. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

