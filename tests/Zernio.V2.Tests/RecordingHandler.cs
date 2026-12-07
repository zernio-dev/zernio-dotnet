using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Zernio.V2.Tests
{
    public sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _status;
        private readonly string _body;
        private readonly string _requestId;

        public RecordingHandler(HttpStatusCode status, string body, string requestId = null)
        {
            _status = status;
            _body = body;
            _requestId = requestId;
        }

        public List<HttpRequestMessage> Requests { get; } = new List<HttpRequestMessage>();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            var response = new HttpResponseMessage(_status)
            {
                RequestMessage = request,
                Content = new StringContent(_body, Encoding.UTF8, "application/json"),
            };
            if (_requestId != null)
            {
                response.Headers.Add("x-request-id", _requestId);
            }
            return Task.FromResult(response);
        }
    }
}
