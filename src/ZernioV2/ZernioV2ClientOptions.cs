using System;
using System.Net.Http;

namespace Zernio.V2
{
    public sealed class ZernioV2ClientOptions
    {
        public string ApiKey { get; set; }

        public string BaseUrl { get; set; } = ZernioV2Client.DefaultBaseUrl;

        public TimeSpan Timeout { get; set; } = ZernioV2Client.DefaultTimeout;

        public HttpMessageHandler InnerHandler { get; set; }
    }
}
