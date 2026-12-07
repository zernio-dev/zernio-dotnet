using System.Linq;
using Newtonsoft.Json.Linq;
using Xunit;
using Zernio.V2.Client;

namespace Zernio.V2.Tests
{
    public class ExceptionTests
    {
        [Fact]
        public void ParsesTheWholeErrorEnvelope()
        {
            var failure = ZernioV2Exception.FromResponse(new ZernioV2ErrorResponse
            {
                Status = 400,
                HeaderRequestId = "req_header",
                Body = "{\"error\":{\"code\":\"invalid_request\",\"type\":\"invalid_request_error\",\"message\":\"Unknown field\","
                    + "\"param\":\"notARealField\",\"issues\":[{\"path\":\"notARealField\",\"code\":\"unrecognized_keys\",\"message\":\"Unknown\"}],"
                    + "\"accepted\":[\"limit\",\"cursor\"],\"details\":{\"retryAfterSeconds\":3},\"requestId\":\"req_body\","
                    + "\"retryable\":false,\"docUrl\":\"https://docs.zernio.com/errors#invalid_request\"}}",
            });

            Assert.Equal(400, failure.Status);
            Assert.Equal(400, failure.ErrorCode);
            Assert.Equal("invalid_request", failure.Code);
            Assert.Equal("invalid_request_error", failure.Type);
            Assert.Equal("Unknown field", failure.Message);
            Assert.Equal("notARealField", failure.Param);
            Assert.Equal("unrecognized_keys", failure.Issues.Single().Code);
            Assert.Equal(new[] { "limit", "cursor" }, failure.Accepted);
            Assert.Equal(3, failure.Details["retryAfterSeconds"].Value<int>());
            Assert.Equal("req_body", failure.RequestId);
            Assert.False(failure.Retryable);
            Assert.Equal("https://docs.zernio.com/errors#invalid_request", failure.DocUrl);
        }

        [Fact]
        public void FallsBackToTheHeaderRequestIdAndHttpCodeForANonEnvelopeBody()
        {
            var failure = ZernioV2Exception.FromResponse(new ZernioV2ErrorResponse
            {
                Status = 502,
                ReasonPhrase = "Bad Gateway",
                Body = "<html>upstream</html>",
                HeaderRequestId = "req_header",
            });

            Assert.Equal("http_502", failure.Code);
            Assert.Equal("api_error", failure.Type);
            Assert.Equal("HTTP 502 Bad Gateway", failure.Message);
            Assert.Equal("req_header", failure.RequestId);
            Assert.False(failure.Retryable);
            Assert.Empty(failure.Issues);
        }

        [Fact]
        public void ConvertsAGeneratedApiException()
        {
            var headers = new Multimap<string, string>();
            headers.Add("X-Request-Id", "req_header");
            var generated = new ApiException(404, "Error calling GetPost", "{\"error\":{\"code\":\"not_found\",\"message\":\"No post\"}}", headers);

            var failure = ZernioV2Exception.FromApiException(generated);

            Assert.Equal(404, failure.Status);
            Assert.Equal("not_found", failure.Code);
            Assert.Equal("api_error", failure.Type);
            Assert.Equal("req_header", failure.RequestId);
        }
    }
}
