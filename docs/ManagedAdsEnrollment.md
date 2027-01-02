# Zernio.Model.ManagedAdsEnrollment
One business's application for ad accounts by Zernio (Zernio-managed ad accounts), as the applicant sees it. A workspace (an agency, or a platform for its customers) holds one per business.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | 
**Status** | **string** | &#x60;approved&#x60; when the checks passed, &#x60;pending&#x60; while Zernio reviews it, or &#x60;rejected&#x60; with &#x60;decisionReason&#x60;. &#x60;awaiting_email_verification&#x60; is a legacy status only. | 
**Review** | **string** | While pending: &#x60;automatic&#x60; (the automatic check, usually a few minutes) or &#x60;person&#x60; (a person at Zernio, usually within a business day: for example a contact email at a public provider). Null once decided. | [optional] 
**EntityType** | **string** | Who applied: a business, or a person (a sole trader, for example). | 
**VerifiesWithGoogle** | **bool** | True when the applicant verifies their own identity at Google through a client link Zernio shares: an individual, or a sole trader who applied as a business. False otherwise: Zernio sets up the payments profile. | [optional] 
**LegalName** | **string** |  | 
**Website** | **string** |  | 
**Industry** | **string** | One of the industry ids &#x60;POST /v1/ads/managed/enrollment&#x60; accepts. | 
**VatId** | **string** | The tax id applied with: an EU VAT number, or the business&#39;s tax id elsewhere. An empty string when an individual applied without one. | 
**Country** | **string** | Two-letter country code. | 
**Currency** | **string** | Always &#x60;USD&#x60; for now. | 
**ContactName** | **string** |  | 
**ContactEmail** | **string** | Contact email for the application, defaulting to the workspace email when omitted; null when neither is available. | 
**ContactEmailVerified** | **bool** |  | 
**ContactEmailVerificationSentAt** | **string** | Legacy field; always null for new enrollments (no email verification code is sent). | 
**ContactEmailVerificationExpiresAt** | **string** | Legacy field; always null for new enrollments (no email verification code is sent). | 
**ContactPhone** | **string** |  | 
**RegisteredAddress** | **string** | The registered address. Null when none was sent; the workspace&#39;s billing address stands in. | 
**RegistrationDocumentUploaded** | **bool** | Whether the company registration document is on file. | 
**RepresentativeIdUploaded** | **bool** | Whether the photo ID of the business&#39;s authorized representative is on file. | 
**BrandName** | **string** | The brand or trading name the ads show, when it differs from the legal name. Null when not given. | [optional] 
**ApplyingFor** | **string** | &#x60;own&#x60;: the applicant&#39;s own business; &#x60;client&#x60;: an agency or freelancer applying for a client&#39;s business. Null on applications made before it was asked. | [optional] 
**ReplaceOnSuspension** | **bool** | Whether a Google account closed for inactivity should be replaced automatically. Meta is not available yet. | 
**ClientNote** | **string** | With &#x60;applyingFor: client&#x60;: how the applicant works with that client. | [optional] 
**InfoRequest** | [**ManagedAdsEnrollmentInfoRequest**](ManagedAdsEnrollmentInfoRequest.md) |  | [optional] 
**DnsProof** | [**ManagedAdsEnrollmentDnsProof**](ManagedAdsEnrollmentDnsProof.md) |  | [optional] 
**FeeBps** | **int** | The Zernio fee on media spend the applicant accepted, in basis points. Current managed ad spend has no platform fee. | 
**FeeAcceptedAt** | **DateTime** |  | 
**DecisionReason** | **string** | Why the application was rejected. Null otherwise. | 
**DecidedAt** | **DateTime?** |  | 
**CreatedAt** | **DateTime** |  | 
**ProfileId** | **string** | The profile the business is linked to, if any. Set when the business applies (&#x60;profileId&#x60;). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

