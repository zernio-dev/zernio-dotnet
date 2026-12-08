using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Zernio.Api;
using Zernio.Client;

namespace Zernio.V2.Tests
{
    public class V1UserAgentTests
    {
        private static async Task<string> SentUserAgent(Configuration configuration)
        {
            var recorder = new RecordingHandler();
            var api = new AccountsApi(new HttpClient(recorder), configuration);

            // Only the outgoing request matters; the stub body need not match the generated model.
            await Record.ExceptionAsync(() => api.ListAccountsAsync());

            return string.Join(" ", recorder.Requests.Single().Headers.GetValues("User-Agent"));
        }

        [Fact]
        public async Task V1SendsTheSdkUserAgentWithTheV2PackageVersion()
        {
            var userAgent = new Configuration().UserAgent;

            Assert.StartsWith("zernio-dotnet/", userAgent);
            Assert.DoesNotContain("%2F", userAgent, System.StringComparison.OrdinalIgnoreCase);
            Assert.Equal(ZernioV2Client.UserAgent, userAgent + " (v2)");
            Assert.Equal(userAgent, await SentUserAgent(new Configuration()));
        }

        [Fact]
        public async Task V1KeepsAnExplicitUserAgent()
        {
            Assert.Equal("my-app/1.0", await SentUserAgent(new Configuration { UserAgent = "my-app/1.0" }));
        }
    }
}
