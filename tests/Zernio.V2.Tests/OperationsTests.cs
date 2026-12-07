using Xunit;

namespace Zernio.V2.Tests
{
    public class OperationsTests
    {
        [Fact]
        public void MatchesPathTemplatesAndPrefersLiteralSegments()
        {
            Assert.Equal("/accounts/groups", ZernioV2Operations.Find("GET", "/accounts/groups").PathTemplate);
            Assert.Equal("/accounts/{accountId}", ZernioV2Operations.Find("GET", "/accounts/acc_123").PathTemplate);
        }

        [Fact]
        public void ReadsIdempotencyAndCursorFromTheSpec()
        {
            Assert.True(ZernioV2Operations.Find("POST", "/posts").IdempotencyRequired);
            Assert.False(ZernioV2Operations.Find("GET", "/accounts").IdempotencyRequired);
            Assert.Equal(ZernioV2CursorLocation.Query, ZernioV2Operations.Find("GET", "/accounts").Cursor);
            Assert.Null(ZernioV2Operations.Find("GET", "/no-such-path"));
        }
    }
}
