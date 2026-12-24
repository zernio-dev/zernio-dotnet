# Zernio.Model.ManagedAdsEnrollmentDnsProof
Active or verified DNS TXT domain-ownership check for this application. Add the TXT record and trigger an immediate check with `POST /v2/ads/managed-businesses/{enrollmentId}/verify-dns`. Null when none is active.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Domain** | **string** | The business domain to add the TXT record to. | 
**Token** | **string** | The exact DNS TXT record value to add. | 
**ExpiresAt** | **DateTime** | When the 72-hour verification window ends. | 
**VerifiedAt** | **DateTime?** | When the TXT record was verified, or null while waiting. | 
**CheckedAt** | **DateTime?** | When Zernio last checked DNS for this record, or null before the first check. | 
**LookupFailed** | **bool** | True when the last DNS lookup hit a temporary resolver error instead of a missing record. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

