# Zernio.Model.WebhookBlogArticle
The article a blog.article.* event is about. `GET /v2/blogs/{blogId}/articles/{id}` returns all of it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The platform&#39;s article id. | 
**BlogId** | **string** | The blog id of &#x60;GET /v2/blogs&#x60;: &#x60;{accountId}.{platformBlogId}&#x60;. | 
**Platform** | **string** |  | 
**Title** | **string** |  | 
**Handle** | **string** |  | 
**Url** | **string** | The live address, when the platform gives one (WordPress, Wix, Webflow). | 
**PublishDate** | **DateTime** | The time the article was scheduled for. | 
**PublishedAt** | **DateTime?** | When the platform published it. Null on &#x60;blog.article.failed&#x60;. | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

