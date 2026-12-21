# Zernio.Model.TikTokPlatformData
TikTok settings for photo carousels and videos, including draft delivery. Draft destinations, upload methods, scopes, and minimum app version depend on the TikTok API and account type.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Draft** | **bool** | Sends media as a draft (not publish_type). Business app drafts land in mobile Inbox &gt; System notifications (not Profile &gt; Drafts or desktop Studio; do not resend). Content Posting API drafts land in Creator Inbox. Creator finishes in TikTok 31.8+ (requires video.upload); video drafts ignore post settings. | [optional] 
**PrivacyLevel** | **string** | One of the values returned by the TikTok creator info API for the account. Accounts connected through the TikTok for Business app publish videos as public only: a non-public value on a video post is rejected at creation unless draft is true (photo posts keep every level). | [optional] 
**AllowComment** | **bool** | Allow comments on the post | [optional] 
**AllowDuet** | **bool** | Allow duets (required for video posts) | [optional] 
**AllowStitch** | **bool** | Allow stitches (required for video posts) | [optional] 
**CommercialContentType** | **string** | Type of commercial content disclosure. Sufficient on its own: \&quot;brand_organic\&quot; (\&quot;Your Brand\&quot;) implies isBrandOrganicPost and \&quot;brand_content\&quot; (\&quot;Branded Content\&quot;, paid partnership) implies brandPartnerPromote, so you don&#39;t need to send the boolean flags separately. Branded content cannot be posted with privacyLevel SELF_ONLY.  | [optional] 
**BrandPartnerPromote** | **bool** | Whether the post promotes a brand partner (branded content / paid partnership). Only needed to disclose BOTH types at once (set it alongside commercialContentType \&quot;brand_organic\&quot;), or to override the value implied by commercialContentType.  | [optional] 
**IsBrandOrganicPost** | **bool** | Whether the post promotes the creator&#39;s own brand (brand organic). Only needed to disclose BOTH types at once (set it alongside commercialContentType \&quot;brand_content\&quot;), or to override the value implied by commercialContentType.  | [optional] 
**ContentPreviewConfirmed** | **bool** | User has confirmed they previewed the content | [optional] 
**ExpressConsentGiven** | **bool** | User has given express consent for posting | [optional] 
**MediaType** | **string** | Optional override. Defaults based on provided media items. | [optional] 
**VideoCoverTimestampMs** | **int** | Optional for video posts. Timestamp in milliseconds to select which frame to use as thumbnail (defaults to 1000ms/1 second). Ignored when the videoCoverImageUrl image becomes the cover, and used when Zernio skips that image (see videoCoverImageUrl). | [optional] 
**VideoCoverImageUrl** | **string** | Optional for video posts. URL of a custom thumbnail image (JPG, PNG, or WebP, max 20MB). Any downloadable URL works: we rehost it ourselves. Overrides videoCoverTimestampMs when provided.  The image is stitched as a single frame at the start of the video to serve as the cover.  When the image shape is far from the video shape (it would fill less than half of the frame, for example a landscape cover on a vertical video), or the stitch fails, Zernio skips the image and TikTok uses videoCoverTimestampMs.  Accounts connected through the TikTok for Business app instead hand it to TikTok as the cover, with no stitching, falling back to videoCoverTimestampMs without it.  | [optional] 
**PhotoCoverIndex** | **int** | Optional for photo carousels. Index of image to use as cover, 0-based (defaults to 0/first image). | [optional] 
**AutoAddMusic** | **bool** | Lets TikTok add recommended music to photo posts. Defaults to true when omitted without musicSoundInfo; explicit false is respected (photo posts then need music). On missing-music rejections without musicSoundInfo, Zernio retries with a trending Commercial Music Library clip. With commercial disclosures, use musicSoundInfo instead. | [optional] 
**MusicSoundInfo** | [**TikTokPlatformDataMusicSoundInfo**](TikTokPlatformDataMusicSoundInfo.md) |  | [optional] 
**VideoOriginalSoundVolume** | **int** | Volume of the video&#39;s own sound when a commercial track is attached (0 to 100). Requires musicSoundInfo. Video posts only. Omitted, TikTok keeps its API default of 0 and the video&#39;s own audio is muted under the track (the TikTok app uses 50). | [optional] 
**VideoMadeWithAi** | **bool** | Set true to disclose AI-generated content.  Accounts connected through the TikTok for Business app carry the disclosure on video posts only. The business photo endpoint has no AI disclosure field, so true on a direct photo post is rejected at creation rather than published undisclosed.  To publish such a photo post, send draft true and set the disclosure in the TikTok app.  | [optional] 
**LocationId** | **string** | Location tag to attach, as the id of a result from GET /v1/accounts/{accountId}/tiktok/locations. Requires locationName. Ignored on drafts, where TikTok ignores every post_info field.  Accounts connected through the TikTok for Business app and video posts only:  - A developer-app account rejects the post at publish time with a message that says so. - A direct photo post is rejected at creation, since the business photo endpoint has no location field.  | [optional] 
**LocationName** | **string** | Display name of the location tag, as returned next to its id. Required with locationId; a locationId without it is rejected at creation. | [optional] 
**IsAdsOnly** | **bool** | Set true to publish the video as an \&quot;Only show in ads\&quot; post: it is kept off the profile and exists to be used as a Spark Ad. Accounts connected through the TikTok for Business app and video posts only, with the same rejections as locationId. Ignored on drafts. | [optional] 
**Description** | **string** | Optional long-form caption for photo posts (max 4000 chars). Recommended when content exceeds 90 chars, as photo titles are auto-truncated. Falls back to the post content when omitted. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

