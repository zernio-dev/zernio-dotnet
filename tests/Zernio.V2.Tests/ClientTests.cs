using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using Zernio.V2.Model;

namespace Zernio.V2.Tests
{
    public class ClientTests
    {
        private static ZernioV2Client ClientOver(RecordingHandler recorder)
        {
            return new ZernioV2Client(new ZernioV2ClientOptions { ApiKey = "sk_test", InnerHandler = recorder });
        }

        [Fact]
        public void DefaultsToTheProductionV2BaseUrlAndSixtySeconds()
        {
            using var client = ClientOver(new RecordingHandler { Status = HttpStatusCode.OK });

            Assert.Equal("https://api.zernio.com/v2", client.Configuration.BasePath);
            Assert.Equal(TimeSpan.FromSeconds(60), client.Configuration.Timeout);
        }

        [Fact]
        public async Task ListCallsSendTheBearerKeyAndUserAgentToTheV2BaseUrl()
        {
            var recorder = new RecordingHandler { Body = "{\"data\":[],\"pagination\":{\"nextCursor\":null,\"hasMore\":false}}" };
            using var client = ClientOver(recorder);

            var page = await client.Accounts.ListAccountsAsync(limit: 2);

            var request = recorder.Requests.Single();
            Assert.Empty(page.Data);
            Assert.Equal("https://api.zernio.com/v2/accounts?limit=2", request.RequestUri.ToString());
            Assert.Equal("Bearer sk_test", request.Headers.Authorization.ToString());
            Assert.Equal(ZernioV2Client.UserAgent, string.Join(" ", request.Headers.GetValues("User-Agent")));
            Assert.False(request.Headers.Contains(ZernioV2Handler.IdempotencyKeyHeader));
        }

        [Fact]
        public async Task GeneratedWriteCallsGetAnIdempotencyKeyAndTypedErrors()
        {
            var recorder = new RecordingHandler
            {
                Status = HttpStatusCode.Conflict,
                Body = "{\"error\":{\"code\":\"duplicate_content\",\"type\":\"conflict_error\",\"message\":\"Same content\",\"requestId\":\"req_body\"}}",
            };
            using var client = ClientOver(recorder);

            var failure = await Assert.ThrowsAsync<ZernioV2Exception>(() =>
                client.Posts.CreatePostAsync(new CreatePostRequest(content: "hello")));

            Assert.Equal(409, failure.Status);
            Assert.Equal("duplicate_content", failure.Code);
            Assert.Equal("req_body", failure.RequestId);
            var key = recorder.Requests.Single().Headers.GetValues(ZernioV2Handler.IdempotencyKeyHeader).Single();
            Assert.True(Guid.TryParse(key, out _));
        }

        [Fact]
        public void RefusesAMissingApiKey()
        {
            Assert.Throws<ArgumentException>(() => new ZernioV2Client(new ZernioV2ClientOptions()));
        }
    }
}
