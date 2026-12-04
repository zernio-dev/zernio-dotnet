# Zernio.Model.CreateHostedTopupRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**FundingKey** | **string** | One per payment attempt. Resend the same body with the same key to read where it stands. | 
**AmountCents** | **int** | Amount to credit to your balance, in cents: $5 to $100,000. Tax is charged on top. | 
**ExpectedTotalCents** | **int** | The &#x60;totalCents&#x60; from &#x60;POST /v1/balance/top-ups/preview&#x60;. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

