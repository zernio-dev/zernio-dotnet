using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Zernio.V2.Tests
{
    public class PagesTests
    {
        [Fact]
        public async Task FollowsNextCursorWhileHasMore()
        {
            var sentCursors = new List<string>();
            var pages = new Dictionary<string, ZernioV2CursorPage<int>>
            {
                [""] = new ZernioV2CursorPage<int> { Items = new[] { 1, 2 }, NextCursor = "c1", HasMore = true },
                ["c1"] = new ZernioV2CursorPage<int> { Items = new[] { 3 }, NextCursor = "c2", HasMore = false },
            };

            var items = new List<int>();
            await foreach (var item in ZernioV2Pages.EachAsync<int>((cursor, _) =>
            {
                sentCursors.Add(cursor);
                return Task.FromResult(pages[cursor ?? ""]);
            }))
            {
                items.Add(item);
            }

            Assert.Equal(new[] { 1, 2, 3 }, items);
            Assert.Equal(new string[] { null, "c1" }, sentCursors);
        }

        [Fact]
        public async Task StopsWhenTheApiRepeatsACursor()
        {
            var walk = ZernioV2Pages.EachAsync<int>((cursor, _) =>
                Task.FromResult(new ZernioV2CursorPage<int> { Items = new[] { 1 }, NextCursor = "same", HasMore = true }));

            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await foreach (var _ in walk)
                {
                }
            });
        }
    }
}
