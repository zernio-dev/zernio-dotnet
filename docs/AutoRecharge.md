# Zernio.Model.AutoRecharge

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Enabled** | **bool** | Whether auto top-up is on. Charges happen only when this is true and disabledReason is null. | 
**BelowCents** | **int** | The below amount, in cents: when the balance drops below this, auto top-up brings it back to toCents. | 
**ToCents** | **int** | The back-to amount, in cents. The charge is toCents minus the balance (at least $5, at most toCents unless the balance is below $0 or a monthly fee is due), plus tax. | 
**MonthlyLimitCents** | **int?** | Most auto top-up may add per calendar month (UTC), before tax; null for no limit. | 
**AlertBelowCents** | **int?** | Low-balance email threshold, sent once per drop below it; null for none. | 
**DisabledReason** | **string** | &#x60;payment_failed&#x60; once a declined charge is not retried, or its one retry fails; updating the card clears it. &#x60;charge_error&#x60; after 24 charges in a row failed for a reason other than a decline; turning auto top-up back on (&#x60;enabled: true&#x60;) clears it. | 
**DisabledCause** | **string** | With &#x60;charge_error&#x60;: &#x60;billing_address&#x60; when the last failure was a billing address that tax cannot be worked out from (fix it, then turn auto top-up back on). Null otherwise. | 
**RetryCount** | **int** | Failed charges in a row; 0 once one goes through. | 
**NextRetryAt** | **DateTime?** | When a declined auto top-up is tried again; null when none is waiting. | 
**MonthRechargedCents** | **int** | Auto top-ups this calendar month (UTC), paid or being paid, before tax. | 
**AwaitsFirstPayment** | **bool** | True while auto top-up is on but will not charge the saved card until the billing owner adds funds once (paying from the dashboard funding step, which shows the auto top-up line, also counts). Until then a balance at $0 answers 402 &#x60;insufficient_balance&#x60;. | 
**UntouchedDefault** | **bool** | True while the rule is the default every account starts with, on but never turned on or agreed to by the billing owner (&#x60;awaitsFirstPayment&#x60; is true too). It charges nothing until a funding step asks, so the dashboard shows auto top-up as off. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

