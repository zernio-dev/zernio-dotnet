# Zernio.Model.YouTubePlatformData
YouTube video settings.  - YouTube publishes a vertical or square video of 3 minutes or less as a Short; there is no flag. - Custom thumbnails work on regular videos and Shorts (verified on a Short on 2026-11-01). - Scheduled videos are uploaded immediately with the specified visibility. - There is no description field here: the description comes from the post content, or from customContent on this platform target when set, truncated to 5000 characters. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Title** | **string** | Video title. Defaults to first line of content or \&quot;Untitled Video\&quot;. Must be ≤ 100 characters. | [optional] 
**Visibility** | **string** | Video visibility: public (default, anyone can watch), unlisted (link only), private (invite only) | [optional] [default to VisibilityEnum.Public]
**MadeForKids** | **bool** | COPPA compliance flag. Set true for child-directed content (restricts comments, notifications, ad targeting). Defaults to false. YouTube may block views if not explicitly set. | [optional] [default to false]
**FirstComment** | **string** | Optional first comment to post immediately after video upload. Up to 10,000 characters (YouTube&#39;s comment limit). | [optional] 
**ContainsSyntheticMedia** | **bool** | AI-generated content disclosure. Set true if the video contains synthetic content that could be mistaken for real. YouTube may add a label. | [optional] [default to false]
**NotifySubscribers** | **bool** | Set false to skip notifying subscribers about this upload (YouTube&#39;s notifySubscribers). Defaults to true. | [optional] [default to true]
**CategoryId** | **string** | YouTube video category ID. Defaults to 22 (People &amp; Blogs). Common: 1 (Film), 2 (Autos), 10 (Music), 15 (Pets), 17 (Sports), 20 (Gaming), 23 (Comedy), 24 (Entertainment), 25 (News), 26 (Howto), 27 (Education), 28 (Science &amp; Tech). | [optional] [default to "22"]
**PlaylistId** | **string** | Optional YouTube playlist ID to add the video to after upload (e.g. &#39;PLxxxxxxxxxxxxx&#39;). Use GET /v1/accounts/{id}/youtube-playlists to list available playlists. Works for both immediate and scheduled uploads. Quota cost: 50 YouTube API units per call. | [optional] 
**PlaylistWarning** | **string** | Set when the video published but the playlist add failed: while Zernio retries, then with the final reason if it gives up. Cleared once the video is added. | [optional] [readonly] 
**DefaultLanguage** | **string** | Language of the title and description (BCP-47, e.g. ko). | [optional] 
**DefaultAudioLanguage** | **string** | Spoken language of the video (BCP-47, e.g. ko). When a video has no audio language, YouTube may set en-US once its metadata is updated. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

