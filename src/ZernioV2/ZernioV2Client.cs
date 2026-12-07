using System;
using System.Net.Http;
using Zernio.V2.Client;

namespace Zernio.V2
{
    public sealed partial class ZernioV2Client : IDisposable
    {
        public const string DefaultBaseUrl = "https://api.zernio.com/v2";

        public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);

        public static string UserAgent { get; } = "zernio-dotnet/" + ZernioV2SdkVersion.Value + " (v2)";

        public ZernioV2Client(string apiKey) : this(new ZernioV2ClientOptions { ApiKey = apiKey })
        {
        }

        public ZernioV2Client(ZernioV2ClientOptions options)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(options.ApiKey)) throw new ArgumentException("ApiKey is required", nameof(options));
            var baseUrl = (string.IsNullOrWhiteSpace(options.BaseUrl) ? DefaultBaseUrl : options.BaseUrl).TrimEnd('/');
            var handler = new ZernioV2Handler(new Uri(baseUrl).AbsolutePath)
            {
                InnerHandler = options.InnerHandler ?? new HttpClientHandler(),
            };
            HttpClient = new HttpClient(handler) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
            Configuration = new Configuration
            {
                BasePath = baseUrl,
                AccessToken = options.ApiKey,
                Timeout = options.Timeout,
                UserAgent = UserAgent,
            };
        }

        public HttpClient HttpClient { get; }

        public Configuration Configuration { get; }

        public void Dispose()
        {
            HttpClient.Dispose();
        }
    }
}
