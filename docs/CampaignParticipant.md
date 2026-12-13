# Zernio.Model.CampaignParticipant

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | 
**CampaignId** | **string** |  | 
**Creator** | [**CampaignParticipantCreator**](CampaignParticipantCreator.md) |  | 
**Status** | **string** |  | 
**PaidOutside** | **bool** | True when the brand pays this creator directly outside Zernio on a treasury campaign. | 
**JoinedAt** | **DateTime?** |  | 
**Accounts** | [**List&lt;CampaignParticipantAccountsInner&gt;**](CampaignParticipantAccountsInner.md) | Social accounts the creator connected, verified once Zernio confirmed the creator owns them. | 
**Balances** | [**CampaignParticipantBalances**](CampaignParticipantBalances.md) |  | 
**Flags** | [**List&lt;CampaignParticipantFlagsInner&gt;**](CampaignParticipantFlagsInner.md) |  | 
**SubmissionCounts** | [**CampaignSubmissionCounts**](CampaignSubmissionCounts.md) |  | 
**Payout** | [**CampaignParticipantPayout**](CampaignParticipantPayout.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

