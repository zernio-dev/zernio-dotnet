using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Zernio.V2
{
    public sealed class ZernioV2Handler : DelegatingHandler
    {
        public const string IdempotencyKeyHeader = "Idempotency-Key";

        private readonly string _basePath;

        public ZernioV2Handler(string basePath)
        {
            _basePath = (basePath ?? string.Empty).TrimEnd('/');
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.Remove("User-Agent");
            request.Headers.TryAddWithoutValidation("User-Agent", ZernioV2Client.UserAgent);
            AddIdempotencyKeyWhenRequired(request);
            var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
            {
                return response;
            }
            using (response)
            {
                throw await ZernioV2Exception.FromResponseAsync(response, cancellationToken).ConfigureAwait(false);
            }
        }

        private void AddIdempotencyKeyWhenRequired(HttpRequestMessage request)
        {
            if (request.Headers.Contains(IdempotencyKeyHeader))
            {
                return;
            }
            var operation = ZernioV2Operations.Find(request.Method.Method, PathBelowBase(request.RequestUri));
            if (operation == null || !operation.IdempotencyRequired)
            {
                return;
            }
            request.Headers.TryAddWithoutValidation(IdempotencyKeyHeader, Guid.NewGuid().ToString());
        }

        private string PathBelowBase(Uri requestUri)
        {
            var path = requestUri.AbsolutePath;
            if (_basePath.Length > 0 && path.StartsWith(_basePath + "/", StringComparison.Ordinal))
            {
                return path.Substring(_basePath.Length);
            }
            return path;
        }
    }
}
