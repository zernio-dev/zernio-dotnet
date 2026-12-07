using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace Zernio.V2.Tests
{
    public class ConformanceTests
    {
        private readonly ITestOutputHelper _output;

        public ConformanceTests(ITestOutputHelper output)
        {
            _output = output;
        }

        private static ZernioV2Client ProductionClient()
        {
            var apiKey = Environment.GetEnvironmentVariable("ZERNIO_V2_API_KEY");
            Skip.If(string.IsNullOrEmpty(apiKey), "ZERNIO_V2_API_KEY is not set");
            var baseUrl = Environment.GetEnvironmentVariable("ZERNIO_V2_BASE_URL");
            return new ZernioV2Client(new ZernioV2ClientOptions
            {
                ApiKey = apiKey,
                BaseUrl = string.IsNullOrEmpty(baseUrl) ? ZernioV2Client.DefaultBaseUrl : baseUrl,
            });
        }

        [SkippableFact]
        public async Task ListsAccountsWithLimitTwo()
        {
            using var client = ProductionClient();

            var page = await client.Accounts.ListAccountsAsync(limit: 2);

            Assert.True(page.Data.Count <= 2);
            _output.WriteLine($"listed {page.Data.Count} accounts, hasMore={page.Pagination.HasMore}");
        }

        [SkippableFact]
        public async Task WalksTwoCursorPagesWithoutOverlap()
        {
            using var client = ProductionClient();

            var first = await client.Accounts.ListAccountsAsync(limit: 2);
            Skip.IfNot(first.Pagination.HasMore, "the key sees too few accounts for two pages");
            var second = await client.Accounts.ListAccountsAsync(limit: 2, cursor: first.Pagination.NextCursor);

            var firstIds = first.Data.Select(account => account.Id).ToList();
            var secondIds = second.Data.Select(account => account.Id).ToList();
            Assert.NotEmpty(secondIds);
            Assert.Empty(firstIds.Intersect(secondIds));
            _output.WriteLine($"page 1 {string.Join(",", firstIds)}; page 2 {string.Join(",", secondIds)}");
        }

        [SkippableFact]
        public async Task AnUnknownQueryFieldIsATyped400WithARequestId()
        {
            using var client = ProductionClient();
            var request = new HttpRequestMessage(HttpMethod.Get, client.Configuration.BasePath + "/accounts?limit=2&notARealField=1");
            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + client.Configuration.AccessToken);

            var failure = await Assert.ThrowsAsync<ZernioV2Exception>(() => client.HttpClient.SendAsync(request));

            Assert.Equal(400, failure.Status);
            Assert.False(string.IsNullOrEmpty(failure.Code));
            Assert.False(string.IsNullOrEmpty(failure.RequestId));
            _output.WriteLine($"400 {failure.Code} {failure.Message} requestId={failure.RequestId}");
        }
    }
}
