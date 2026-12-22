# Zernio.Model.WebhookPayloadBalanceAutoRechargeFailedAutoRecharge

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Attempt** | **int** | Zero-based attempt counter for this auto top-up charge. | 
**FailureKind** | **string** | Category of card failure: declined, no_card, or card_verification. | 
**DeclineCode** | **string** | Stripe decline code when available (null for missing card or fraud blocks). | 
**Reason** | **string** | Human-readable summary of why the charge failed. | 
**RetryCount** | **int** | Consecutive failed card attempts in this streak. | 
**NextRetryAt** | **DateTime?** | UTC time of the next scheduled backoff retry, or null when auto top-up was turned off. | 
**Disabled** | **bool** | True when this failure turned auto top-up off (&#x60;payment_failed&#x60;), false while backoff retries remain. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

