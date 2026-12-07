using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Zernio.V2.Client;

namespace Zernio.V2
{
    public sealed class ZernioV2ErrorIssue
    {
        public ZernioV2ErrorIssue(string path, string code, string message)
        {
            Path = path;
            Code = code;
            Message = message;
        }

        public string Path { get; }

        public string Code { get; }

        public string Message { get; }
    }

    public sealed class ZernioV2Exception : ApiException
    {
        private ZernioV2Exception(ZernioV2ErrorFields fields, string responseBody, Multimap<string, string> headers)
            : base(fields.Status, fields.Message, responseBody, headers)
        {
            Code = fields.Code;
            Type = fields.Type;
            Param = fields.Param;
            Issues = fields.Issues;
            Accepted = fields.Accepted;
            Details = fields.Details;
            RequestId = fields.RequestId;
            Retryable = fields.Retryable;
            DocUrl = fields.DocUrl;
        }

        public int Status => ErrorCode;

        public string Code { get; }

        public string Type { get; }

        public string Param { get; }

        public IReadOnlyList<ZernioV2ErrorIssue> Issues { get; }

        public IReadOnlyList<string> Accepted { get; }

        public JToken Details { get; }

        public string RequestId { get; }

        public bool Retryable { get; }

        public string DocUrl { get; }

        public override string ToString()
        {
            var requestPart = string.IsNullOrEmpty(RequestId) ? string.Empty : " [request " + RequestId + "]";
            return "ZernioV2Exception: HTTP " + Status + " " + Code + ": " + Message + requestPart;
        }

        public static ZernioV2Exception FromResponse(ZernioV2ErrorResponse response)
        {
            if (response == null) throw new ArgumentNullException(nameof(response));
            var fields = ZernioV2ErrorFields.Parse(response);
            return new ZernioV2Exception(fields, response.Body, response.Headers ?? new Multimap<string, string>());
        }

        public static ZernioV2Exception FromApiException(ApiException exception)
        {
            if (exception == null) throw new ArgumentNullException(nameof(exception));
            if (exception is ZernioV2Exception typed) return typed;
            var headers = exception.Headers ?? new Multimap<string, string>();
            return FromResponse(new ZernioV2ErrorResponse
            {
                Status = exception.ErrorCode,
                Body = exception.ErrorContent as string ?? exception.ErrorContent?.ToString(),
                Headers = headers,
                HeaderRequestId = FirstHeader(headers, "x-request-id"),
            });
        }

        internal static async Task<ZernioV2Exception> FromResponseAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            var body = response.Content == null
                ? string.Empty
                : await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            var headers = new Multimap<string, string>();
            foreach (var header in response.Headers.Concat(response.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>()))
            {
                foreach (var value in header.Value)
                {
                    headers.Add(header.Key, value);
                }
            }
            return FromResponse(new ZernioV2ErrorResponse
            {
                Status = (int)response.StatusCode,
                ReasonPhrase = response.ReasonPhrase,
                Body = body,
                Headers = headers,
                HeaderRequestId = FirstHeader(headers, "x-request-id"),
            });
        }

        private static string FirstHeader(Multimap<string, string> headers, string name)
        {
            foreach (var header in headers)
            {
                if (string.Equals(header.Key, name, StringComparison.OrdinalIgnoreCase))
                {
                    return header.Value.FirstOrDefault();
                }
            }
            return null;
        }
    }

    public sealed class ZernioV2ErrorResponse
    {
        public int Status { get; set; }

        public string ReasonPhrase { get; set; }

        public string Body { get; set; }

        public string HeaderRequestId { get; set; }

        public Multimap<string, string> Headers { get; set; }
    }

    internal sealed class ZernioV2ErrorFields
    {
        internal int Status { get; private set; }

        internal string Code { get; private set; }

        internal string Type { get; private set; }

        internal string Message { get; private set; }

        internal string Param { get; private set; }

        internal IReadOnlyList<ZernioV2ErrorIssue> Issues { get; private set; } = Array.Empty<ZernioV2ErrorIssue>();

        internal IReadOnlyList<string> Accepted { get; private set; } = Array.Empty<string>();

        internal JToken Details { get; private set; }

        internal string RequestId { get; private set; }

        internal bool Retryable { get; private set; }

        internal string DocUrl { get; private set; }

        internal static ZernioV2ErrorFields Parse(ZernioV2ErrorResponse response)
        {
            var root = ParseObject(response.Body);
            var error = root?["error"] as JObject;
            var code = StringOf(error?["code"]);
            if (string.IsNullOrEmpty(code))
            {
                return Fallback(response, root);
            }
            return new ZernioV2ErrorFields
            {
                Status = response.Status,
                Code = code,
                Type = StringOf(error["type"]) ?? "api_error",
                Message = StringOf(error["message"]) ?? "HTTP " + response.Status,
                Param = StringOf(error["param"]),
                Issues = IssuesOf(error["issues"]),
                Accepted = StringsOf(error["accepted"]),
                Details = NullIfJsonNull(error["details"]),
                RequestId = StringOf(error["requestId"]) ?? response.HeaderRequestId,
                Retryable = error["retryable"]?.Type == JTokenType.Boolean && error["retryable"].Value<bool>(),
                DocUrl = StringOf(error["docUrl"]),
            };
        }

        private static ZernioV2ErrorFields Fallback(ZernioV2ErrorResponse response, JObject root)
        {
            var reason = string.IsNullOrEmpty(response.ReasonPhrase) ? string.Empty : " " + response.ReasonPhrase;
            return new ZernioV2ErrorFields
            {
                Status = response.Status,
                Code = "http_" + response.Status,
                Type = "api_error",
                Message = StringOf(root?["error"]) ?? ("HTTP " + response.Status + reason),
                RequestId = response.HeaderRequestId,
            };
        }

        private static JObject ParseObject(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            try
            {
                return JToken.Parse(body) as JObject;
            }
            catch (JsonReaderException)
            {
                return null;
            }
        }

        private static string StringOf(JToken token)
        {
            return token != null && token.Type == JTokenType.String ? token.Value<string>() : null;
        }

        private static JToken NullIfJsonNull(JToken token)
        {
            return token == null || token.Type == JTokenType.Null ? null : token;
        }

        private static IReadOnlyList<string> StringsOf(JToken token)
        {
            if (!(token is JArray array)) return Array.Empty<string>();
            return array.Select(StringOf).Where(value => value != null).ToList();
        }

        private static IReadOnlyList<ZernioV2ErrorIssue> IssuesOf(JToken token)
        {
            if (!(token is JArray array)) return Array.Empty<ZernioV2ErrorIssue>();
            return array.OfType<JObject>()
                .Select(issue => new ZernioV2ErrorIssue(StringOf(issue["path"]), StringOf(issue["code"]), StringOf(issue["message"])))
                .ToList();
        }
    }
}
