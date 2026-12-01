# Zernio.Model.CreateLeadFormRequestPlatformSpecificData
Form content; the shape is selected by the accountId's platform. Unknown fields are a 400 (strict-parsed).

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Questions** | [**List&lt;LinkedInLeadFormPlatformDataQuestionsInner&gt;**](LinkedInLeadFormPlatformDataQuestionsInner.md) |  | 
**PrivacyPolicyLinkText** | **string** |  | [optional] 
**FollowUpActionUrl** | **string** |  | [optional] 
**Locale** | [**LinkedInLeadFormPlatformDataLocale**](LinkedInLeadFormPlatformDataLocale.md) |  | [optional] 
**ThankYouTitle** | **string** |  | [optional] 
**ThankYouBody** | **string** |  | [optional] 
**ThankYouButtonText** | **string** |  | [optional] 
**ThankYouButtonType** | **string** | Meta thank_you_page.button_type. Defaults to VIEW_WEBSITE. Case-insensitive, sent to Meta in uppercase. CALL_BUSINESS requires businessPhoneNumber and countryCode (a 400 otherwise). Meta rejects MESSAGE_BUSINESS on thank-you pages with (#100) This button type is not yet supported for Thank You Page. | [optional] 
**BusinessPhoneNumber** | **string** | International E.164 number the CALL_BUSINESS thank-you button dials (Meta thank_you_page.business_phone_number).  - Must start with + and the country calling code matching countryCode. Spaces, dashes, dots and parentheses are stripped; a local number such as 2025550123 is a 400. - Required when thankYouButtonType is CALL_BUSINESS; a 400 with any other button type. - Accepted only inside platformSpecificData; a top-level businessPhoneNumber is a 400. | [optional] 
**CountryCode** | **string** | ISO 3166-1 alpha-2 country of businessPhoneNumber (Meta thank_you_page.country_code), sent in uppercase. Required when thankYouButtonType is CALL_BUSINESS and a 400 with any other button type. Accepted only inside platformSpecificData: a top-level countryCode is a 400. | [optional] 
**ThankYouWebsiteUrl** | **string** |  | [optional] 
**ThankYouEnableMessenger** | **bool** | Sent as Meta thank_you_page.enable_messenger (boolean). Accepted only inside platformSpecificData: a top-level thankYouEnableMessenger is a 400. | [optional] [default to false]
**IsOptimizedForQuality** | **bool** | Set true for a higher-intent form (adds a review step before submit). | [optional] 
**IsPhoneSmsVerifyEnabled** | **bool** | Requires the lead to verify their phone number over SMS before the form submits (Meta is_phone_sms_verify_enabled). Only meaningful on a form with a PHONE question.  Meta can restrict this parameter to apps holding a capability. When it does, the create fails with a 422 naming platformSpecificData.isPhoneSmsVerifyEnabled, and the toggle must then be set in Meta&#39;s form builder. | [optional] [default to false]
**ShouldEnforceWorkEmail** | **bool** | Requires a business-domain address on the form&#39;s email answer, so Meta rejects personal addresses such as Gmail before submit (Meta should_enforce_work_email). Pair it with a WORK_EMAIL question. Accepted only inside platformSpecificData: a top-level shouldEnforceWorkEmail is a 400.  Meta exposes no API setting to turn off autofill of email answers, so there is no field for it here. | [optional] [default to false]
**BlockDisplayForNonTargetedViewer** | **bool** |  | [optional] 
**QuestionPageCustomHeadline** | **string** |  | [optional] 
**ContextCard** | [**MetaLeadFormPlatformDataContextCard**](MetaLeadFormPlatformDataContextCard.md) |  | [optional] 
**CustomDisclaimer** | [**MetaLeadFormPlatformDataCustomDisclaimer**](MetaLeadFormPlatformDataCustomDisclaimer.md) |  | [optional] 
**AdAccountId** | **string** | LinkedIn ad account id (resolves the owning organization). | 
**Headline** | **string** |  | 
**Description** | **string** |  | 
**State** | **string** | Defaults to DRAFT. | [optional] 
**Consents** | [**List&lt;LinkedInLeadFormPlatformDataConsentsInner&gt;**](LinkedInLeadFormPlatformDataConsentsInner.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

