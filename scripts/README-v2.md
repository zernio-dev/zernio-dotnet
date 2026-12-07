<a id="v2"></a>
## v2 client

The `Zernio` package also ships a client for the v2 API (`https://api.zernio.com/v2`) under the `Zernio.V2` namespace. The v1 client above is unchanged. The legacy `Late` package carries v1 only.

```bash
dotnet add package Zernio
```

Create the client with your API key. It sets the base URL, the Bearer key, a 60 second timeout and the user agent `zernio-dotnet/<version> (v2)`. Every API group is a property (`Accounts`, `Posts`, `Profiles`, ...).

```csharp
using Zernio.V2;
using Zernio.V2.Model;

using var zernio = new ZernioV2Client(Environment.GetEnvironmentVariable("ZERNIO_API_KEY"));
```

List calls take `limit` and `cursor`. Follow `pagination.nextCursor` by hand, or let `ZernioV2Pages.EachAsync` walk every page:

```csharp
var page = await zernio.Accounts.ListAccountsAsync(limit: 50);
if (page.Pagination.HasMore)
{
    page = await zernio.Accounts.ListAccountsAsync(limit: 50, cursor: page.Pagination.NextCursor);
}

await foreach (var account in ZernioV2Pages.EachAsync<Account>(async (cursor, token) =>
{
    var next = await zernio.Accounts.ListAccountsAsync(limit: 50, cursor: cursor, cancellationToken: token);
    return new ZernioV2CursorPage<Account> { Items = next.Data, NextCursor = next.Pagination.NextCursor, HasMore = next.Pagination.HasMore };
}))
{
    Console.WriteLine(account.Id);
}
```

Writes that the API deduplicates (`POST /posts` and the other operations marked `x-idempotency: required`) get an `Idempotency-Key` header automatically. Pass `idempotencyKey` to use your own:

```csharp
var post = await zernio.Posts.CreatePostAsync(new CreatePostRequest(content: "Hello from v2", isDraft: true));
var retried = await zernio.Posts.CreatePostAsync(new CreatePostRequest(content: "Hello again", isDraft: true), idempotencyKey: "order-1234");
```

Every non-2xx answer throws `ZernioV2Exception` (a subclass of `Zernio.V2.Client.ApiException`) with the fields of the v2 error envelope:

```csharp
try
{
    await zernio.Posts.GetPostAsync("post_missing");
}
catch (ZernioV2Exception error)
{
    Console.WriteLine($"{error.Status} {error.Code} {error.Type}: {error.Message}");
    Console.WriteLine($"requestId={error.RequestId} retryable={error.Retryable} docs={error.DocUrl}");
}
```

Do not set `Zernio.V2.Client.RetryConfiguration` with the v2 client: the generated retry policy resends the same request message, which `HttpClient` refuses, and retries with backoff will come from the SDK in a later release.

If you build a generated `Zernio.V2.Api.*Api` class yourself instead of using `ZernioV2Client`, catch `ApiException` and call `ZernioV2Exception.FromApiException(exception)` to read the same fields.

