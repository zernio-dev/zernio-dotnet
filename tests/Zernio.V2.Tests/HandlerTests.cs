using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Zernio.V2.Tests
{
    public class HandlerTests
    {
        private static HttpMessageInvoker InvokerOver(RecordingHandler recorder)
        {
            return new HttpMessageInvoker(new ZernioV2Handler("/v2") { InnerHandler = recorder });
        }

        private static string IdempotencyKeyOf(HttpRequestMessage request)
        {
            return request.Headers.TryGetValues(ZernioV2Handler.IdempotencyKeyHeader, out var values) ? values.Single() : null;
        }

        [Fact]
        public async Task AddsAUuidIdempotencyKeyToOperationsThatRequireOne()
        {
            var recorder = new RecordingHandler { Status = HttpStatusCode.Created };
            using var invoker = InvokerOver(recorder);

            await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Post, "https://api.zernio.com/v2/posts"), CancellationToken.None);

            var key = IdempotencyKeyOf(recorder.Requests.Single());
            Assert.True(Guid.TryParse(key, out _));
        }

        [Fact]
        public async Task KeepsTheKeyItAddedWhenTheSameRequestMessagePassesAgain()
        {
            var recorder = new RecordingHandler { Status = HttpStatusCode.Created };
            using var invoker = InvokerOver(recorder);
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.zernio.com/v2/posts");

            await invoker.SendAsync(request, CancellationToken.None);
            var firstKey = IdempotencyKeyOf(request);
            await invoker.SendAsync(request, CancellationToken.None);

            Assert.NotNull(firstKey);
            Assert.Equal(firstKey, IdempotencyKeyOf(request));
        }

        [Fact]
        public async Task KeepsTheCallersIdempotencyKey()
        {
            var recorder = new RecordingHandler { Status = HttpStatusCode.Created };
            using var invoker = InvokerOver(recorder);
            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.zernio.com/v2/posts");
            request.Headers.Add("idempotency-key", "caller-key");

            await invoker.SendAsync(request, CancellationToken.None);

            Assert.Equal("caller-key", IdempotencyKeyOf(recorder.Requests.Single()));
        }

        [Fact]
        public async Task SendsNoKeyOnOperationsThatDoNotRequireOne()
        {
            var recorder = new RecordingHandler { Status = HttpStatusCode.OK };
            using var invoker = InvokerOver(recorder);

            await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "https://api.zernio.com/v2/accounts?limit=2"), CancellationToken.None);

            Assert.Null(IdempotencyKeyOf(recorder.Requests.Single()));
        }

        [Fact]
        public async Task SetsTheV2UserAgent()
        {
            var recorder = new RecordingHandler { Status = HttpStatusCode.OK };
            using var invoker = InvokerOver(recorder);
            var request = new HttpRequestMessage(HttpMethod.Get, "https://api.zernio.com/v2/accounts");
            request.Headers.TryAddWithoutValidation("User-Agent", "OpenAPI-Generator");

            await invoker.SendAsync(request, CancellationToken.None);

            var userAgent = string.Join(" ", recorder.Requests.Single().Headers.GetValues("User-Agent"));
            Assert.Equal(ZernioV2Client.UserAgent, userAgent);
            Assert.Matches(@"^zernio-dotnet/\d+\.\d+\.\d+ \(v2\)$", userAgent);
        }

        [Fact]
        public async Task ThrowsZernioV2ExceptionOnANon2xxAnswer()
        {
            var recorder = new RecordingHandler
            {
                Status = HttpStatusCode.TooManyRequests,
                Body = "{\"error\":{\"code\":\"rate_limited\",\"type\":\"rate_limit_error\",\"message\":\"Slow down\",\"retryable\":true}}",
                RequestId = "req_header",
            };
            using var invoker = InvokerOver(recorder);

            var failure = await Assert.ThrowsAsync<ZernioV2Exception>(() =>
                invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "https://api.zernio.com/v2/accounts"), CancellationToken.None));

            Assert.Equal(429, failure.Status);
            Assert.Equal("rate_limited", failure.Code);
            Assert.True(failure.Retryable);
            Assert.Equal("req_header", failure.RequestId);
        }
    }
}
