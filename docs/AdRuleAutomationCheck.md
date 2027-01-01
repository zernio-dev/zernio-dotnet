# Zernio.Model.AdRuleAutomationCheck
One check of an ad rule.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | 
**AutomationId** | **string** |  | 
**CheckedAt** | **DateTime** |  | 
**Outcome** | **string** |  | 
**Evaluated** | **int** | Objects judged. | 
**OldNumbersFrom** | **DateTime** | When the numbers were last read from the ad network. Present only when that was over 24 hours before the check: such numbers count as unknown, except for a pause on spend, impressions or clicks already past their limit. | [optional] 
**Subjects** | [**List&lt;AdRuleAutomationCheckSubjectsInner&gt;**](AdRuleAutomationCheckSubjectsInner.md) |  | 
**Actions** | [**List&lt;AdRuleAutomationCheckActionsInner&gt;**](AdRuleAutomationCheckActionsInner.md) |  | 
**Notification** | [**AdRuleAutomationCheckNotification**](AdRuleAutomationCheckNotification.md) |  | 
**Error** | **string** |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

