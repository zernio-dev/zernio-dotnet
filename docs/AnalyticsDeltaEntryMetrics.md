# Zernio.Model.AnalyticsDeltaEntryMetrics
Metrics a platform does not report are 0, not absent.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Impressions** | **int** |  | 
**Reach** | **int** |  | 
**Likes** | **int** |  | 
**Comments** | **int** |  | 
**Shares** | **int** |  | 
**Saves** | **int** |  | 
**Sends** | **int** |  | 
**Clicks** | **int** |  | 
**Views** | **int** |  | 
**Follows** | **int** | Follows attributed to this post (Instagram feed and stories, Facebook Reels, TikTok business lane, LinkedIn personal posts; 0 on LinkedIn organization posts) | 
**IgReelsAvgWatchTime** | **int** | Average watch time per play, in milliseconds (Instagram Reels, Facebook Reels, TikTok business videos) | 
**IgReelsVideoViewTotalTime** | **int** | Total watch time including replays, in milliseconds (Instagram Reels, Facebook Reels, TikTok business videos) | 
**Reposts** | **int** |  | 
**ReelsSkipRate** | **decimal** | Instagram Reels skip rate, 0 to 1 | 
**CompletionRate** | **decimal** | TikTok business lane: share of viewers who watched to the end, 0 to 1 | 
**ProfileViews** | **int** | Instagram feed posts (images and carousels; 0 on Reels and Stories), TikTok business lane and LinkedIn personal posts: profile views attributed to the post | 
**WebsiteClicks** | **int** | TikTok business lane: website-link clicks attributed to the post (also inside clicks) | 
**ImpressionSources** | **Dictionary&lt;string, decimal&gt;** | TikTok business lane: share of views by surface (forYou, follow, search, personalProfile, sound, directMessage, other), fractions 0 to 1. Empty object elsewhere. | 
**AudienceTypes** | **Dictionary&lt;string, decimal&gt;** | TikTok business lane: follower / nonFollower and newViewer / returnViewer shares, fractions 0 to 1. Empty object elsewhere. | 
**AudienceCountries** | **Dictionary&lt;string, decimal&gt;** | TikTok business lane: viewer-country shares keyed by ISO-3166 alpha-2, fractions 0 to 1, top 20 with the tail in &#x60;other&#x60;. Empty object elsewhere. | 
**Replays** | **int** | Facebook Reels only: plays that were replays. 0 elsewhere. | [optional] 
**RetentionCurve** | **Dictionary&lt;string, decimal&gt;** | Share of viewers still watching at each second of playback, as fractions 0 to 1. Filled for Facebook Reels and the TikTok business lane; an empty object for other media and platforms.  **Facebook Reels** (Meta post_video_retention_graph):  - The base is a subset of plays that Meta selects and does not expose. On small Reels it can be far below views (6 of 51 measured), so a value is a share of that subset, not of all plays. - Keys are whole seconds from the start of a play (\&quot;3\&quot; is the share still watching at 3 s). - Loops count as continued playback, so a short Reel&#39;s curve runs past its length (an 8 s Reel has keys \&quot;0\&quot; to \&quot;12\&quot;). - Meta returns at most 41 points, so a long Reel covers only its first 40 s.  **TikTok** (accounts connected through the TikTok for Business app, from TikTok video_view_retention): share still watching at each whole second, fractions 0 to 1, at most 61 points, thinned evenly on videos longer than 60 s. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

