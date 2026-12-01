# Zernio.Model.AutomationOneOf

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** |  | 
**Status** | **string** | Only a sequence or a flow can be a draft. | 
**Trigger** | [**AutomationScheduleTrigger**](AutomationScheduleTrigger.md) |  | 
**Subjects** | [**AutomationSubjects**](AutomationSubjects.md) |  | 
**Conditions** | [**AdRuleConditions**](AdRuleConditions.md) |  | 
**Alert** | [**AutomationAlert**](AutomationAlert.md) |  | [optional] 
**Steps** | [**List&lt;AutomationStep&gt;**](AutomationStep.md) |  | 
**Limits** | [**AutomationLimits**](AutomationLimits.md) |  | [optional] 
**Id** | **string** |  | 
**Kind** | **string** |  | 
**VarVersion** | **string** | Send it back as &#x60;If-Match&#x60; when editing, so an edit made after someone else saved is refused. | 
**LastCheckAt** | **DateTime** | Null until an ad rule first checks. Always null for every other kind; the checks of event and scheduled automations list when they ran. | 
**NextCheckAt** | **DateTime** | Null while paused. Always null for every kind but ad rules. | 
**CreatedAt** | **DateTime** |  | 
**UpdatedAt** | **DateTime** |  | 
**Template** | [**AutomationRecordTemplate**](AutomationRecordTemplate.md) |  | [optional] 
**Graph** | [**AutomationGraph**](AutomationGraph.md) |  | [optional] 
**Timezone** | **string** | The IANA timezone &#x60;trigger.times&#x60; and &#x60;trigger.quietHours&#x60; run in. &#x60;UTC&#x60; when the ad account has no stored timezone. Null when the trigger has neither (an interval alone). | 
**TimezoneSource** | **string** | &#x60;ad_account&#x60; when &#x60;timezone&#x60; is the ad account&#39;s own timezone, &#x60;default_utc&#x60; when the ad account has none stored so the schedule runs in UTC. Null with a null &#x60;timezone&#x60;. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

