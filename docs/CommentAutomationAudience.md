# Zernio.Model.CommentAutomationAudience
Who a comment automation answers. Instagram only - Meta exposes the follow relationship on no other platform, and only for people who have MESSAGED the account (a comment grants no consent). `whenUnknown` is therefore the important setting: it decides what happens for a first-time commenter. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**FollowerStatus** | **string** |  | [optional] [default to FollowerStatusEnum.Any]
**MinFollowerCount** | **int** | Skip commenters with fewer followers than this. Omit for no size rule. | [optional] 
**WhenUnknown** | **string** | What to do when Instagram will not reveal the follow relationship.  - &#x60;send&#x60; (default): deliver the DM anyway (fails open). - &#x60;skip&#x60;: stay silent. - &#x60;verify&#x60;: send &#x60;followGate.message&#x60; with a confirm button. Tapping it is a message, which grants consent, so the re-check on the tap resolves and the real DM (or &#x60;followGate.notFollowingMessage&#x60;) follows automatically.  With &#x60;verify&#x60;, the tap re-checks the follow relationship live, with no cached answer. A known non-follower gets &#x60;followGate.notFollowingMessage&#x60;, never the DM. If Instagram still will not reveal the relationship on the tap, or the lookup fails, the DM is delivered (fails open).  | [optional] [default to WhenUnknownEnum.Send]
**TapToUnlock** | **bool** | Instagram only. Send &#x60;followGate.message&#x60; with its button to EVERY commenter and deliver the real DM when they tap it, with no follow check at any point.  Cannot be combined with a &#x60;followerStatus&#x60; other than &#x60;any&#x60; or with &#x60;minFollowerCount&#x60; (400); &#x60;whenUnknown&#x60; is ignored. A PATCH that sends &#x60;audience&#x60; without this field clears it.  | [optional] [default to false]
**GateEveryone** | **bool** | Instagram only. Send the follow gate DM (&#x60;followGate.message&#x60; with its confirm button) to commenters already known to follow too, instead of the real DM.  The tap re-checks the follow relationship live, as it does for unknown commenters, and delivers the real DM to a follower. A known non-follower still gets &#x60;followGate.notFollowingMessage&#x60; when set, and nothing otherwise.  Needs &#x60;followerStatus: follower&#x60; and &#x60;whenUnknown: verify&#x60;, and cannot be combined with &#x60;tapToUnlock&#x60; (400). A PATCH that sends &#x60;audience&#x60; without this field clears it.  | [optional] [default to false]

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

